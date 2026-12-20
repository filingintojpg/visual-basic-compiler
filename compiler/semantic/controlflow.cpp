#include "compiler/semantic/analyzer.hpp"

/* If, While, Do */

void SemanticAnalyzer::analyzeIf(Context& c, StmtNode* s) {
    requireBoolean(c, s->condition, "If condition");
    analyzeBlock(c, s->body);
    for (ElseifClause& clause : s->elseifs) {
        requireBoolean(c, clause.condition, "ElseIf condition");
        analyzeBlock(c, clause.body);
    }
    analyzeBlock(c, s->else_block);
}

void SemanticAnalyzer::analyzeWhile(Context& c, StmtNode* s) {
    requireBoolean(c, s->condition, "While condition");
    c.loops.push_back(LoopKind::While);
    analyzeBlock(c, s->body);
    c.loops.pop_back();
}

void SemanticAnalyzer::analyzeDo(Context& c, StmtNode* s) {
    if (s->condition) {
        requireBoolean(c, s->condition, s->isUntil ? "Until condition" : "While condition");
    }
    c.loops.push_back(LoopKind::Do);
    analyzeBlock(c, s->body);
    c.loops.pop_back();
}

/* For */

void SemanticAnalyzer::analyzeFor(Context& c, StmtNode* s) {
    Type* from = valueExpr(c, s->from_expr);
    Type* to = valueExpr(c, s->to_expr);
    Type* step = s->step_expr ? valueExpr(c, s->step_expr) : nullptr;

    bool ok = true;
    for (Type* t : {from, to, step}) {
        if (!t) {
            continue;
        }
        if (t->isError()) {
            ok = false;
        } else if (!t->isNumeric()) {
            typeError(s->line, "For bounds and step must be numeric, got '%s'", t->name().c_str());
            ok = false;
        }
    }

    pushScope(c);
    Type* loopType = Types::Error();
    LocalVarRecord* var = nullptr;

    if (s->id_type) {
        Type* declared = resolveType(s->id_type);
        if (declared && !declared->isError() && !declared->isNumeric()) {
            typeError(s->line, "Loop variable '%s' must be numeric, got '%s'", s->id.c_str(), declared->name().c_str());
        } else if (declared) {
            loopType = declared;
        }
        var = declareLocal(c, s->id, loopType, false, s->line);
    } else if (LocalVarRecord* existing = lookupLocal(c, s->id)) {
        var = existing;
        loopType = existing->type;
        if (!loopType->isError() && !loopType->isNumeric()) {
            typeError(s->line, "Loop variable '%s' must be numeric, got '%s'", s->id.c_str(), loopType->name().c_str());
        }
    } else if (c.cls->findField(s->id)) {
        ExprNode* name = new ExprNode(ExprType::Id);
        name->text = s->id;
        name->line = s->line;
        s->loopVar = name;
        Type* fieldType = analyzeExpr(c, name);
        if (!fieldType->isError()) {
            const VarRecord* field = static_cast<const VarRecord*>(name->ref);
            if (field->isConst) {
                valueError(s->line, "Constant '%s' cannot be the target of an assignment", field->name.c_str());
            } else if (!fieldType->isNumeric()) {
                typeError(s->line, "Loop variable '%s' must be numeric, got '%s'", s->id.c_str(), fieldType->name().c_str());
            } else {
                loopType = fieldType;
            }
        }
    } else if (ok) {
        bool anySingle = from->kind == TypeKind::Single || to->kind == TypeKind::Single || (step && step->kind == TypeKind::Single);
        loopType = anySingle ? Types::Single() : Types::Integer();
        var = declareLocal(c, s->id, loopType, false, s->line);
    }

    if (ok && !loopType->isError()) {
        checkAssignable(loopType, s->from_expr, s->line, "For start value");
        checkAssignable(loopType, s->to_expr, s->line, "For end value");
        if (s->step_expr) {
            checkAssignable(loopType, s->step_expr, s->line, "For step");
        }
    }
    s->dtype = loopType;
    s->localIndex = var ? var->index : -1;

    c.loops.push_back(LoopKind::For);
    analyzeBlock(c, s->body);
    c.loops.pop_back();
    c.scopes.pop_back();
}

/* For Each*/

void SemanticAnalyzer::analyzeForEach(Context& c, StmtNode* s) {
    Type* container = valueExpr(c, s->container_expr);
    Type* elem = Types::Error();
    if (!container->isError()) {
        if (container->kind == TypeKind::String) {
            elem = Types::Char();
        } else if (!container->isArray()) {
            typeError(s->line, "For Each can be applied only to arrays and strings, got '%s'", container->name().c_str());
        } else {
            elem = container->elem;
        }
    }

    pushScope(c);
    Type* varType = elem;
    if (s->id_type) {
        Type* declared = resolveType(s->id_type);
        if (declared && !declared->isAssignableFrom(elem)) {
            typeError(s->line, "Cannot convert the element type '%s' to the type '%s' of the loop variable",
                      elem->name().c_str(), declared->name().c_str());
        }
        if (declared) {
            varType = declared;
        }
    }
    LocalVarRecord* var = declareLocal(c, s->id, varType, false, s->line);
    s->dtype = varType;
    s->localIndex = var ? var->index : -1;
    s->tempIndex = c.method->localCount;
    c.method->localCount += container->isArray() ? 2 * container->rank : 2;

    c.loops.push_back(LoopKind::For);
    analyzeBlock(c, s->body);
    c.loops.pop_back();
    c.scopes.pop_back();
}

/* Select Case */

void SemanticAnalyzer::analyzeSelect(Context& c, StmtNode* s) {
    Type* subject = valueExpr(c, s->expr);
    bool usable = !subject->isError();
    if (usable && !subject->isPrimitive() && subject->kind != TypeKind::String) {
        typeError(s->line, "Select Case supports only Integer, Single, Boolean, Char and String, got '%s'", subject->name().c_str());
        usable = false;
    }
    s->dtype = subject;

    c.loops.push_back(LoopKind::Select);
    for (CaseClause& clause : s->cases) {
        for (CaseItem& item : clause.items) {
            Type* value = valueExpr(c, item.value);
            Type* upper = item.to ? valueExpr(c, item.to) : nullptr;
            if (!usable || value->isError() || (upper && upper->isError())) {
                continue;
            }

            bool typesOk = true;
            for (Type* t : {value, upper}) {
                if (t && !(t->isNumeric() && subject->isNumeric()) && Types::conversionRank(t, subject) == 0) {
                    typeError(s->line, "Case value of type '%s' is not comparable with '%s'", t->name().c_str(), subject->name().c_str());
                    typesOk = false;
                }
            }
            if (!typesOk) {
                continue;
            }

            bool needsOrder = item.kind == CaseKind::Range || (item.kind == CaseKind::Compare && item.op != ExprType::EqOp && item.op != ExprType::NeqOp);
            if (needsOrder && subject->kind == TypeKind::Boolean) {
                typeError(s->line, "Boolean values cannot be compared with this operator");
            }

            bool allNumeric = subject->isNumeric() && value->isNumeric() && (!upper || upper->isNumeric());
            if (allNumeric) {
                bool anySingle = subject->kind == TypeKind::Single || value->kind == TypeKind::Single || (upper && upper->kind == TypeKind::Single);
                Type* common = anySingle ? Types::Single() : Types::Integer();
                coerce(item.value, common);
                if (item.to) {
                    coerce(item.to, common);
                }
            } else {
                coerce(item.value, subject);
                if (item.to) {
                    coerce(item.to, subject);
                }
            }
        }
        analyzeBlock(c, clause.body);
    }
    analyzeBlock(c, s->else_block);
    c.loops.pop_back();
}

/* Exit and Continue */

void SemanticAnalyzer::analyzeJump(Context& c, StmtNode* s) {
    auto inside = [&](LoopKind kind) {
        for (LoopKind k : c.loops) {
            if (k == kind) {
                return true;
            }
        }
        return false;
    };

    switch (s->type) {
        case StmtType::ContinueDo:
        case StmtType::ExitDo:
            if (!inside(LoopKind::Do)) {
                flowError(s->line, "This statement is not inside a Do loop");
            }
            break;
        case StmtType::ContinueFor:
        case StmtType::ExitFor:
            if (!inside(LoopKind::For)) {
                flowError(s->line, "This statement is not inside a For loop");
            }
            break;
        case StmtType::ContinueWhile:
        case StmtType::ExitWhile:
            if (!inside(LoopKind::While)) {
                flowError(s->line, "This statement is not inside a While loop");
            }
            break;
        case StmtType::ExitSelect:
            if (!inside(LoopKind::Select)) {
                flowError(s->line, "'Exit Select' is not inside a Select Case");
            }
            break;
        case StmtType::ExitFunction:
            if (c.method->returnType->kind == TypeKind::Void) {
                flowError(s->line, "'Exit Function' can be used only in a Function");
            } else {
                c.returnCount++;
            }
            break;
        case StmtType::ExitSub:
            if (c.method->returnType->kind != TypeKind::Void && !c.method->isConstructor) {
                flowError(s->line, "'Exit Sub' can be used only in a Sub");
            }
            break;
        default:
            break;
    }
}

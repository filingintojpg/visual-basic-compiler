#include "compiler/semantic/analyzer.hpp"

/* Local variables */

LocalVarRecord* SemanticAnalyzer::declareLocal(Context& c, const std::string& name, Type* type, bool isConst, int line) {
    if (!c.method) {
        return nullptr;
    }
    if (lookupLocal(c, name)) {
        nameError(line, "Variable '%s' is already declared in this method", name.c_str());
        return nullptr;
    }
    LocalVarRecord* rec = new LocalVarRecord();
    rec->name = name;
    rec->type = type;
    rec->isConst = isConst;
    rec->line = line;
    rec->index = c.method->localCount++;

    c.scopes.back()[name] = rec;
    c.method->locals.push_back(rec);
    return rec;
}

ExprNode* SemanticAnalyzer::cloneExpr(const ExprNode* e) const {
    if (!e) {
        return nullptr;
    }
    ExprNode* copy = new ExprNode(*e);
    copy->left = cloneExpr(e->left);
    copy->right = cloneExpr(e->right);
    copy->operand = cloneExpr(e->operand);
    copy->condition = cloneExpr(e->condition);
    copy->then_expr = cloneExpr(e->then_expr);
    copy->else_expr = cloneExpr(e->else_expr);
    for (ExprNode*& arg : copy->args) {
        arg = cloneExpr(arg);
    }
    for (ExprNode*& element : copy->elements) {
        element = cloneExpr(element);
    }
    return copy;
}

/* Blocks and statements */

void SemanticAnalyzer::analyzeBlock(Context& c, Block& block, bool newScope) {
    if (newScope) {
        c.scopes.emplace_back();
    }
    for (StmtNode* s : block) {
        analyzeStmt(c, s);
    }
    if (newScope) {
        c.scopes.pop_back();
    }
}

void SemanticAnalyzer::analyzeStmt(Context& c, StmtNode* s) {
    c.currentStmt = s;
    switch (s->type) {
        case StmtType::Call: {
            Type* t = analyzeExpr(c, s->expr);
            if (t->isError()) {
                break;
            }
            Resolved r = s->expr->resolved;
            if (r != Resolved::Call && r != Resolved::StaticCall && r != Resolved::CtorCall) {
                valueError(s->line, "Expression is not a method call and cannot be used as a statement");
            }
            break;
        }
        case StmtType::Assignment: analyzeAssignment(c, s); break;
        case StmtType::VarDecl:    analyzeVarDecl(c, s);    break;
        case StmtType::Return:     analyzeReturn(c, s);     break;
        case StmtType::If:         analyzeIf(c, s);         break;
        case StmtType::While:      analyzeWhile(c, s);      break;
        case StmtType::Do:         analyzeDo(c, s);         break;
        case StmtType::For:        analyzeFor(c, s);        break;
        case StmtType::ForEach:    analyzeForEach(c, s);    break;
        case StmtType::Select:     analyzeSelect(c, s);     break;
        case StmtType::ContinueDo:
        case StmtType::ContinueFor:
        case StmtType::ContinueWhile:
        case StmtType::ExitDo:
        case StmtType::ExitFor:
        case StmtType::ExitWhile:
        case StmtType::ExitSelect:
        case StmtType::ExitFunction:
        case StmtType::ExitSub:    analyzeJump(c, s);       break;
    }
}

void SemanticAnalyzer::analyzeVarDecl(Context& c, StmtNode* s) {
    bool isConst = s->var_type == VarKind::Const;
    for (VariableNode* v : s->declarators) {
        Type* declared = v->type ? resolveType(v->type) : nullptr;
        for (ExprNode* dim : v->dimensions) {
            requireInteger(c, dim, "array bound");
        }

        Type* type = declared;
        if (v->value) {
            Type* valueType = valueExpr(c, v->value, declared);
            if (!declared) {
                if (valueType->kind == TypeKind::Null) {
                    typeError(v->line, "Cannot infer the type of variable '%s' from Nothing", v->name.c_str());
                    valueType = Types::Error();
                }
                type = valueType;
            } else {
                checkAssignable(declared, v->value, v->line, "variable initializer");
            }
        }
        if (!type) {
            type = Types::Error();
        }

        if (isConst) {
            if (!v->value) {
                valueError(v->line, "Constant '%s' requires an initializer", v->name.c_str());
            } else if (!type->isError() && !type->isConstType()) {
                typeError(v->line, "Constant '%s' must have a primitive or String type", v->name.c_str());
            } else if (!isConstantExpr(v->value)) {
                valueError(v->line, "Initializer of constant '%s' must be a constant expression", v->name.c_str());
            }
        }

        LocalVarRecord* rec = declareLocal(c, v->name, type, isConst, v->line);
        v->dtype = type;
        v->ref = rec;
        v->localIndex = rec ? rec->index : -1;
    }
}

void SemanticAnalyzer::analyzeAssignment(Context& c, StmtNode* s) {
    ExprNode* target = s->lvalue;
    ExprNode* rhs = s->rvalue;
    if (rhs && rhs->type >= ExprType::AddOp && rhs->type <= ExprType::IsNotOp && rhs->left == target) {
        rhs->left = cloneExpr(target);
    }

    Type* targetType = analyzeExpr(c, target);
    Type* valueType = valueExpr(c, s->rvalue, targetType->isError() ? nullptr : targetType);
    if (targetType->isError() || valueType->isError()) {
        return;
    }

    switch (target->resolved) {
        case Resolved::Local:
        case Resolved::Field:
        case Resolved::StaticField: {
            const VarRecord* var = static_cast<const VarRecord*>(target->ref);
            if (var->isConst) {
                valueError(s->line, "Constant '%s' cannot be the target of an assignment", var->name.c_str());
                return;
            }
            break;
        }
        case Resolved::Index:
            break;
        case Resolved::StringIndex:
            valueError(s->line, "Characters of a String are read-only");
            return;
        case Resolved::ArrayLength:
            valueError(s->line, "'Length' is read-only");
            return;
        default:
            valueError(s->line, "This expression is a value and cannot be the target of an assignment");
            return;
    }
    checkAssignable(targetType, s->rvalue, s->line, "assignment");
}

void SemanticAnalyzer::analyzeReturn(Context& c, StmtNode* s) {
    MethodRecord* m = c.method;
    if (m->name == "<clinit>" || m->isConstructor || m->returnType->kind == TypeKind::Void) {
        if (s->expr) {
            valueError(s->line, "A Sub or a constructor cannot return a value");
        }
        return;
    }
    if (!s->expr) {
        valueError(s->line, "Function '%s' must return a value", m->name.c_str());
        return;
    }
    valueExpr(c, s->expr, m->returnType);
    checkAssignable(m->returnType, s->expr, s->line, "Return");
    c.returnCount++;
}

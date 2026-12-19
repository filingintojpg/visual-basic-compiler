#include <climits>
#include <cmath>
#include <functional>
#include <map>
#include "compiler/semantic/analyzer.hpp"

/* Implicit conversions */

void SemanticAnalyzer::wrapConvert(ExprNode* e, Type* target) {
    ExprNode* inner = new ExprNode(*e);
    int line = e->line;

    *e = ExprNode(ExprType::Convert);
    e->line = line;
    e->operand = inner;
    e->dtype = target;
    checkConstantArithmetic(e);
}

void SemanticAnalyzer::makeDefaultLiteral(ExprNode* e, Type* type) {
    switch (type->kind) {
        case TypeKind::Integer: e->type = ExprType::Int;   break;
        case TypeKind::Single:  e->type = ExprType::Float; break;
        case TypeKind::Boolean: e->type = ExprType::Bool;  break;
        default:                e->type = ExprType::Char;  break;
    }
    e->intValue = 0;
    e->wideValue = 0;
    e->floatValue = 0.0f;
    e->charValue = 0;
    e->boolValue = false;
    e->dtype = type;
}

void SemanticAnalyzer::coerce(ExprNode* e, Type* target) {
    if (!target || !e->dtype || e->dtype->isError() || target->isError()) {
        return;
    }
    Type* from = e->dtype;
    if (Types::same(from, target)) {
        return;
    }
    if (from->isReference() && target->isAssignableFrom(from)) {
        return;
    }
    if (from->kind == TypeKind::Null && target->isPrimitive()) {
        makeDefaultLiteral(e, target);
        return;
    }
    if (Types::conversionRank(from, target) > 0) {
        wrapConvert(e, target);
    }
}

bool SemanticAnalyzer::checkAssignable(Type* target, ExprNode* value, int line, const char* context) {
    Type* from = value->dtype ? value->dtype : Types::Error();
    if (Types::conversionRank(from, target) == 0) {
        typeError(line, "Cannot implicitly convert '%s' to '%s' in %s", from->name().c_str(), target->name().c_str(), context);
        return false;
    }
    coerce(value, target);
    return true;
}

void SemanticAnalyzer::requireConvertible(Context& c, ExprNode* e, Type* target, const char* what) {
    Type* t = valueExpr(c, e);
    if (t->isError()) {
        return;
    }
    if (Types::conversionRank(t, target) == 0) {
        typeError(e->line, "%s must be %s, got '%s'", what, target->name().c_str(), t->name().c_str());
    } else {
        coerce(e, target);
    }
}

/* Expressions */

Type* SemanticAnalyzer::analyzeExpr(Context& c, ExprNode* e, Type* expected) {
    if (!e) {
        return Types::Error();
    }
    if (e->dtype) {
        return e->dtype;
    }

    Type* t = Types::Error();
    switch (e->type) {
        case ExprType::Int:
            if (e->wideValue > 2147483647LL && !(e->wideValue == 2147483648LL && e->intNegated)) {
                if (e->wideValue == LLONG_MAX) {
                    valueError(e->line, "Integer literal is out of range for type 'Integer'");
                } else {
                    valueError(e->line, "Integer literal %lld is out of range for type 'Integer'", e->wideValue);
                }
            } else {
                t = Types::Integer();
            } break;
        case ExprType::Float:
            if (std::isinf(e->floatValue)) {
                valueError(e->line, "Single literal is out of range for type 'Single'");
            } else {
                t = Types::Single();
            } break;
        case ExprType::String:  t = Types::String();  break;
        case ExprType::Char:    t = Types::Char();    break;
        case ExprType::Bool:    t = Types::Boolean(); break;
        case ExprType::Nothing: t = Types::Null();    break;
        case ExprType::Me:
        case ExprType::MyClass:
            if (c.isStatic) {
                valueError(e->line, "'%s' cannot be used in a Shared context", e->type == ExprType::Me ? "Me" : "MyClass");
            } else {
                t = c.cls->type;
            } break;
        case ExprType::MyBase:
            if (c.isStatic) {
                valueError(e->line, "'MyBase' cannot be used in a Shared context");
            } else if (!c.cls->parent) {
                nameError(e->line, "Class '%s' has no base class", c.cls->name.c_str());
            } else {
                t = c.cls->parent->type;
            } break;
        case ExprType::Id:           t = analyzeId(c, e);                   break;
        case ExprType::MemberAccess: t = analyzeMember(c, e);               break;
        case ExprType::CallOrIndex:  t = analyzeCallOrIndex(c, e);          break;
        case ExprType::New:          t = analyzeNew(c, e);                  break;
        case ExprType::Cast:         t = analyzeCast(c, e);                 break;
        case ExprType::If:           t = analyzeIfExpr(c, e, expected);     break;
        case ExprType::Coalesce:     t = analyzeCoalesce(c, e, expected);   break;
        case ExprType::Collection:   t = analyzeCollection(c, e, expected); break;
        case ExprType::UnaryMinusOp:
        case ExprType::UnaryPlusOp:
        case ExprType::NotOp:        t = analyzeUnary(c, e);                break;
        default:
            if (e->type >= ExprType::AddOp && e->type <= ExprType::IsNotOp) {
                t = analyzeBinary(c, e);
            } else {
                diagnostics.error(ErrorKind::Internal, e->line, "Expression kind %d is not supported", static_cast<int>(e->type));
            }
            break;
    }
    touchLiteral(c, e);
    e->dtype = t;
    checkConstantArithmetic(e);
    return t;
}

Type* SemanticAnalyzer::valueExpr(Context& c, ExprNode* e, Type* expected) {
    Type* t = analyzeExpr(c, e, expected);
    if (t->isError()) {
        return t;
    }
    if (e->resolved == Resolved::ClassRef) {
        typeError(e->line, "'%s' is a type and cannot be used as an expression", t->name().c_str());
        e->dtype = Types::Error();
        return e->dtype;
    }
    if (t->kind == TypeKind::Void) {
        typeError(e->line, "This expression does not produce a value");
        e->dtype = Types::Error();
        return e->dtype;
    }
    return t;
}

/* Names */

LocalVarRecord* SemanticAnalyzer::lookupLocal(Context& c, const std::string& name) const {
    for (auto scope = c.scopes.rbegin(); scope != c.scopes.rend(); scope++) {
        auto it = scope->find(name);
        if (it != scope->end()) {
            return it->second;
        }
    }
    return nullptr;
}

SemanticAnalyzer::NameLookup SemanticAnalyzer::lookupName(Context& c, ExprNode* e) {
    NameLookup r;
    const std::string& name = e->text;

    if (LocalVarRecord* local = lookupLocal(c, name)) {
        r.kind = NameLookup::Local;
        r.local = local;
    } else if (FieldRecord* field = c.cls->findField(name)) {
        r.kind = NameLookup::Field;
        r.field = field;
    } else if (!(r.methods = c.cls->findMethods(name)).empty()) {
        r.kind = NameLookup::Methods;
    } else if (ClassRecord* cls = findClass(name)) {
        r.kind = NameLookup::Class;
        r.cls = cls;
    } else if (ClassRecord* builtin = Rtl::instance().find(name)) {
        r.kind = NameLookup::Class;
        r.cls = builtin;
    } else if (FieldRecord* global = Rtl::instance().findGlobal(name)) {
        r.kind = NameLookup::Global;
        r.field = global;
    } else {
        nameError(e->line, "Name '%s' is not declared", name.c_str());
    }
    return r;
}

Type* SemanticAnalyzer::analyzeId(Context& c, ExprNode* e) {
    NameLookup n = lookupName(c, e);
    switch (n.kind) {
        case NameLookup::Local:
            e->resolved = Resolved::Local;
            e->ref = n.local;
            e->localIndex = n.local->index;
            return n.local->type;

        case NameLookup::Field:
            if (!n.field->isStatic && c.isStatic) {
                valueError(e->line, "Cannot refer to instance field '%s' from a Shared context", e->text.c_str());
                return Types::Error();
            }
            return annotateField(c, e, n.field, false);

        case NameLookup::Global:
            e->resolved = Resolved::StaticField;
            e->ref = n.field;
            touchField(c, n.field);
            return n.field->type;

        case NameLookup::Class:
            e->resolved = Resolved::ClassRef;
            e->ref = n.cls;
            return n.cls->type;

        case NameLookup::Methods: {
            std::vector<ExprNode*> noArgs;
            return finishCall(c, e, n.methods, noArgs, e->text, false, true);
        }

        case NameLookup::None:
            break;
    }
    return Types::Error();
}

/* Members: a.b */

ClassRecord* SemanticAnalyzer::ownerClassOf(const Type* type) const {
    if (type->kind == TypeKind::Class) {
        return type->cls;
    }
    return Rtl::instance().classFor(type);
}

SemanticAnalyzer::MemberLookup SemanticAnalyzer::lookupMember(Context& c, ExprNode* e) {
    MemberLookup r;
    ExprNode* left = e->left;

    Type* leftType = analyzeExpr(c, left);
    if (leftType->isError()) {
        return r;
    }
    r.viaClass = left->resolved == Resolved::ClassRef;
    r.isMyBase = left->type == ExprType::MyBase;

    if (leftType->kind == TypeKind::Void || leftType->kind == TypeKind::Null) {
        typeError(e->line, "Cannot access member '%s' of an expression of type '%s'", e->text.c_str(), leftType->name().c_str());
        return r;
    }
    if (leftType->isArray()) {
        if (e->text == "length") {
            r.kind = MemberLookup::ArrayLength;
        } else {
            nameError(e->line, "'%s' is not a member of '%s'", e->text.c_str(), leftType->name().c_str());
        }
        return r;
    }

    ClassRecord* owner = r.viaClass ? static_cast<ClassRecord*>(left->ref) : ownerClassOf(leftType);
    if (!owner) {
        nameError(e->line, "'%s' is not a member of '%s'", e->text.c_str(), leftType->name().c_str());
        return r;
    }
    r.owner = owner;

    if (e->text == "new" && (left->type == ExprType::Me || left->type == ExprType::MyBase)) {
        r.kind = MemberLookup::CtorGroup;
        r.methods = owner->constructors();
        return r;
    }
    if (FieldRecord* field = owner->findField(e->text)) {
        r.kind = MemberLookup::Field;
        r.field = field;
        return r;
    }
    r.methods = owner->findMethods(e->text);
    if (!r.methods.empty()) {
        r.kind = MemberLookup::Methods;
        return r;
    }
    nameError(e->line, "'%s' is not a member of '%s'", e->text.c_str(), owner->name.c_str());
    return r;
}

Type* SemanticAnalyzer::analyzeMember(Context& c, ExprNode* e) {
    MemberLookup r = lookupMember(c, e);
    switch (r.kind) {
        case MemberLookup::Field:
            return annotateField(c, e, r.field, r.viaClass);

        case MemberLookup::ArrayLength:
            e->resolved = Resolved::ArrayLength;
            return Types::Integer();

        case MemberLookup::Methods: {
            std::vector<ExprNode*> noArgs;
            return finishCall(c, e, r.methods, noArgs, e->text, r.viaClass, false);
        }

        case MemberLookup::CtorGroup: {
            std::vector<ExprNode*> noArgs;
            return finishCtorCall(c, e, r, noArgs);
        }

        case MemberLookup::Failed:
            break;
    }
    return Types::Error();
}

Type* SemanticAnalyzer::annotateField(Context& c, ExprNode* e, FieldRecord* field, bool viaClass) {
    checkAccess(c, field->access, field->owner, "Field", field->name, e->line);
    if (viaClass && !field->isStatic) {
        valueError(e->line, "Field '%s' is not Shared; an object reference is required", field->name.c_str());
        return Types::Error();
    }
    e->resolved = field->isStatic ? Resolved::StaticField : Resolved::Field;
    e->ref = field;
    Type* t = fieldType(field, e->line);
    touchField(c, field);
    return t;
}

bool SemanticAnalyzer::checkAccess(Context& c, AccessModifier access, ClassRecord* owner, const char* what, const std::string& name, int line) {
    if (access == AccessModifier::Public || !owner || owner->isBuiltin) {
        return true;
    }
    bool ok = (access == AccessModifier::Private) ? (c.cls == owner) : c.cls->isSubclassOf(owner);
    if (!ok) {
        nameError(line, "%s '%s' is %s and not accessible in this context", what, name.c_str(), access == AccessModifier::Private ? "Private" : "Protected");
    }
    return ok;
}

/* Fields */

// Commit 2: Циклические зависимости констант с объявленным типом (`Const A As Integer = B` и `Const B As Integer = A` проходили без ошибки)
// Константы, на которые ссылается константное выражение (анализ выражения уже выполнен, ссылки разрешены)
static void collectConstantRefs(const ExprNode* e, std::vector<FieldRecord*>& out) {
    if (!e) {
        return;
    }
    switch (e->type) {
        case ExprType::Id:
        case ExprType::MemberAccess:
            if (e->resolved == Resolved::StaticField && e->ref) {
                FieldRecord* field = static_cast<FieldRecord*>(e->ref);
                if (field->isConst) {
                    out.push_back(field);
                }
            }
            return;
        case ExprType::UnaryMinusOp:
        case ExprType::UnaryPlusOp:
        case ExprType::NotOp:
        case ExprType::Cast:
        case ExprType::Convert:
            collectConstantRefs(e->operand, out);
            return;
        case ExprType::If:
            collectConstantRefs(e->condition, out);
            collectConstantRefs(e->then_expr, out);
            collectConstantRefs(e->else_expr, out);
            return;
        default:
            if (e->type >= ExprType::AddOp && e->type <= ExprType::IsNotOp) {
                collectConstantRefs(e->left, out);
                collectConstantRefs(e->right, out);
            }
            return;
    }
}

// Commit 2: Циклические зависимости констант с объявленным типом (`Const A As Integer = B` и `Const B As Integer = A` проходили без ошибки)
// Константа не может зависеть от собственного значения: `Const A As Integer = B` и `Const B As Integer = A`.
// Константы без типа, зависящие друг от друга, уже получают ошибку при выводе типа ("depends on itself"):
// их тип становится ошибочным, и здесь они пропускаются, чтобы не сообщать об одном цикле дважды.
void SemanticAnalyzer::checkConstantCycles() {
    std::map<FieldRecord*, int> state;   // 1 - обрабатывается, 2 - обработана
    std::vector<FieldRecord*> stack;

    std::function<void(FieldRecord*)> visit = [&](FieldRecord* field) {
        state[field] = 1;
        stack.push_back(field);

        std::vector<FieldRecord*> refs;
        if (field->node) {
            collectConstantRefs(field->node->value, refs);
        }
        for (FieldRecord* ref : refs) {
            if (state[ref] == 0) {
                visit(ref);
            } else if (state[ref] == 1) {
                // цикл: от ref до конца стека
                bool broken = false;
                for (size_t i = stack.size(); i-- > 0;) {
                    broken = broken || (stack[i]->type && stack[i]->type->isError());
                    if (stack[i] == ref) break;
                }
                if (!broken) {
                    valueError(ref->line, "Constant '%s' cannot depend on its own value", ref->name.c_str());
                }
            }
        }

        stack.pop_back();
        state[field] = 2;
    };

    for (ClassRecord* cls : classes) {
        for (FieldRecord* field : cls->fieldList) {
            if (field->isConst && state[field] == 0) {
                visit(field);
            }
        }
    }
}

Type* SemanticAnalyzer::fieldType(FieldRecord* field, int line) {
    if (!field->type) {
        if (field->initState == FieldRecord::InProgress) {
            typeError(line, "Type of field '%s' depends on itself", field->name.c_str());
            field->type = Types::Error();
        } else {
            analyzeFieldInit(field);
        }
    }
    return field->type ? field->type : Types::Error();
}

void SemanticAnalyzer::analyzeFieldInit(FieldRecord* field) {
    if (field->initState != FieldRecord::NotStarted) {
        return;
    }
    field->initState = FieldRecord::InProgress;

    Context c;
    c.cls = field->owner;
    c.isStatic = field->isStatic;
    pushScope(c);

    field->type = analyzeInitializer(c, field->node, field->type, field->isConst, "field");
    touchField(c, field);
    field->initState = FieldRecord::Done;
}

Type* SemanticAnalyzer::analyzeInitializer(Context& c, VariableNode* v, Type* declared, bool isConst, const char* kind) {
    for (ExprNode* dim : v->dimensions) {
        requireInteger(c, dim, "array bound");
    }
    if (!v->dimensions.empty() && v->value) {
        valueError(v->line, "Array '%s' with explicit bounds cannot have an initializer", v->name.c_str());
    }

    Type* type = declared;
    if (v->value) {
        Type* valueType = valueExpr(c, v->value, declared);
        if (!declared) {
            if (valueType->kind == TypeKind::Null) {
                typeError(v->line, "Cannot infer the type of %s '%s' from Nothing", kind, v->name.c_str());
                valueType = Types::Error();
            }
            type = valueType;
        } else {
            checkAssignable(declared, v->value, v->line, (std::string(kind) + " initializer").c_str());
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
    return type;
}

bool SemanticAnalyzer::isConstantExpr(const ExprNode* e) const {
    if (!e) {
        return false;
    }
    switch (e->type) {
        case ExprType::Int:
        case ExprType::Float:
        case ExprType::String:
        case ExprType::Char:
        case ExprType::Bool:
        case ExprType::Nothing:
            return true;
        case ExprType::Id:
        case ExprType::MemberAccess:
            return (e->resolved == Resolved::StaticField || e->resolved == Resolved::Local) && e->ref && static_cast<const VarRecord*>(e->ref)->isConst;
        case ExprType::UnaryMinusOp:
        case ExprType::UnaryPlusOp:
        case ExprType::NotOp:
        case ExprType::Cast:
        case ExprType::Convert:
            return isConstantExpr(e->operand);
        case ExprType::If:
            return isConstantExpr(e->condition) && isConstantExpr(e->then_expr) && isConstantExpr(e->else_expr);
        default:
            if (e->type >= ExprType::AddOp && e->type <= ExprType::IsNotOp) {
                return isConstantExpr(e->left) && isConstantExpr(e->right);
            }
            return false;
    }
}

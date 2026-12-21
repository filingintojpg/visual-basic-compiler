#include <cmath>
#include <cstdint>
#include "compiler/semantic/analyzer.hpp"

static const char* opName(ExprType t) {
    switch (t) {
        case ExprType::AddOp:        return "+";
        case ExprType::SubOp:        return "-";
        case ExprType::MulOp:        return "*";
        case ExprType::DivOp:        return "/";
        case ExprType::FloorDivOp:   return "\\";
        case ExprType::ExpOp:        return "^";
        case ExprType::StrConcatOp:  return "&";
        case ExprType::ModOp:        return "Mod";
        case ExprType::LtOp:         return "<";
        case ExprType::GtOp:         return ">";
        case ExprType::LteOp:        return "<=";
        case ExprType::GteOp:        return ">=";
        case ExprType::EqOp:         return "=";
        case ExprType::NeqOp:        return "<>";
        case ExprType::AndOp:        return "And";
        case ExprType::AndAlsoOp:    return "AndAlso";
        case ExprType::OrOp:         return "Or";
        case ExprType::OrElseOp:     return "OrElse";
        case ExprType::IsOp:         return "Is";
        case ExprType::IsNotOp:      return "IsNot";
        case ExprType::UnaryMinusOp: return "-";
        case ExprType::UnaryPlusOp:  return "+";
        case ExprType::NotOp:        return "Not";
        default:                     return "?";
    }
}

ConstResult SemanticAnalyzer::evalIntConst(const ExprNode* e, long long& out) const {
    if (!e || !e->dtype || e->dtype->kind != TypeKind::Integer) {
        return ConstResult::NotConstant;
    }

    auto fits = [](long long value) { return value >= -2147483648LL && value <= 2147483647LL; };
    auto operand = [&](const ExprNode* child, long long& value) {
        return evalIntConst(child, value) == ConstResult::Value;
    };

    long long l = 0;
    long long r = 0;
    switch (e->type) {
        case ExprType::Int:
            out = e->wideValue;
            return ConstResult::Value;

        case ExprType::Convert:
            if (e->operand && e->operand->type == ExprType::Float) {
                double rounded = std::nearbyint(static_cast<double>(e->operand->floatValue));
                if (rounded < -2147483648.0 || rounded > 2147483647.0) {
                    return ConstResult::Overflow;
                }
                out = static_cast<long long>(rounded);
                return ConstResult::Value;
            }
            if (e->operand && operand(e->operand, l)) {
                out = l;
                return ConstResult::Value;
            }
            return ConstResult::NotConstant;

        case ExprType::UnaryPlusOp:
            if (!operand(e->operand, l)) return ConstResult::NotConstant;
            out = l;
            return ConstResult::Value;

        case ExprType::UnaryMinusOp:
            if (!operand(e->operand, l)) return ConstResult::NotConstant;
            out = -l;
            return fits(out) ? ConstResult::Value : ConstResult::Overflow;

        case ExprType::AddOp:
        case ExprType::SubOp:
        case ExprType::MulOp:
        case ExprType::FloorDivOp:
        case ExprType::ModOp:
            if (!operand(e->left, l) || !operand(e->right, r)) return ConstResult::NotConstant;
            switch (e->type) {
                case ExprType::AddOp: out = l + r; break;
                case ExprType::SubOp: out = l - r; break;
                case ExprType::MulOp: out = l * r; break;
                case ExprType::FloorDivOp:
                    if (r == 0) return ConstResult::DivisionByZero;
                    out = l / r;
                    break;
                default:
                    if (r == 0) return ConstResult::DivisionByZero;
                    out = l % r;
                    break;
            }
            return fits(out) ? ConstResult::Value : ConstResult::Overflow;

        default:
            return ConstResult::NotConstant;
    }
}

void SemanticAnalyzer::checkConstantArithmetic(const ExprNode* e) {
    switch (e->type) {
        case ExprType::UnaryMinusOp:
        case ExprType::AddOp:
        case ExprType::SubOp:
        case ExprType::MulOp:
        case ExprType::FloorDivOp:
        case ExprType::ModOp:
        case ExprType::Convert:
            break;
        default:
            return;
    }
    long long value = 0;
    switch (evalIntConst(e, value)) {
        case ConstResult::DivisionByZero:
            valueError(e->line, "Division by zero occurred while evaluating this expression");
            break;
        case ConstResult::Overflow:
            valueError(e->line, "Constant expression is not representable in type 'Integer'");
            break;
        default:
            break;
    }
}

/* Operators */

Type* SemanticAnalyzer::analyzeUnary(Context& c, ExprNode* e) {
    if (e->type == ExprType::UnaryMinusOp && e->operand && e->operand->type == ExprType::Int) {
        e->operand->intNegated = true;
    }
    Type* a = valueExpr(c, e->operand);
    if (a->isError()) {
        return a;
    }
    if (a->kind == TypeKind::Null) {
        coerce(e->operand, Types::Integer());
        return Types::Integer();
    }
    if (e->type == ExprType::NotOp) {
        if (a->kind == TypeKind::Boolean || a->kind == TypeKind::Integer) {
            return a;
        }
        if (a->kind == TypeKind::Single || a->kind == TypeKind::String) {
            coerce(e->operand, Types::Integer());
            return Types::Integer();
        }
    } else if (a->isNumeric()) {
        return a;
    } else if (a->kind == TypeKind::Boolean) {
        coerce(e->operand, Types::Integer());
        return Types::Integer();
    } else if (a->kind == TypeKind::String) {
        coerce(e->operand, Types::Single());
        return Types::Single();
    }
    typeError(e->line, "Operator '%s' is not defined for type '%s'", opName(e->type), a->name().c_str());
    return Types::Error();
}

Type* SemanticAnalyzer::analyzeBinary(Context& c, ExprNode* e) {
    Type* a = valueExpr(c, e->left);
    Type* b = valueExpr(c, e->right);
    if (a->isError() || b->isError()) {
        return Types::Error();
    }

    auto bad = [&]() -> Type* {
        typeError(e->line, "Operator '%s' is not defined for types '%s' and '%s'", opName(e->type), a->name().c_str(), b->name().c_str());
        return Types::Error();
    };

    auto numericCommon = [&]() -> Type* {
        Type* common = (a->kind == TypeKind::Single || b->kind == TypeKind::Single) ? Types::Single() : Types::Integer();
        coerce(e->left, common);
        coerce(e->right, common);
        return common;
    };

    if ((a->kind == TypeKind::Null || b->kind == TypeKind::Null)
        && e->type != ExprType::IsOp && e->type != ExprType::IsNotOp
        && e->type != ExprType::AndAlsoOp && e->type != ExprType::OrElseOp) {
        auto nothingAs = [&](Type* partner) -> Type* {
            if (e->type == ExprType::StrConcatOp) {
                return Types::String();
            }
            if (partner->kind == TypeKind::Null) {
                return Types::Integer();
            }
            if (partner->isPrimitive() || partner->kind == TypeKind::String) {
                return partner;
            }
            return nullptr;
        };
        if (a->kind == TypeKind::Null) {
            if (Type* t = nothingAs(b)) {
                coerce(e->left, t);
                a = t;
            }
        }
        if (b->kind == TypeKind::Null) {
            if (Type* t = nothingAs(a)) {
                coerce(e->right, t);
                b = t;
            }
        }
    }

    auto numberLike = [](Type* t) { return t->isNumeric() || t->kind == TypeKind::Boolean || t->kind == TypeKind::String; };
    auto arithmeticLike = [](Type* t) { return t->isNumeric() || t->kind == TypeKind::Boolean; };

    auto stringWithNumber = [&]() {
        return (a->kind == TypeKind::String && b->isNumeric()) || (a->isNumeric() && b->kind == TypeKind::String);
    };
    auto booleanWithNumber = [&]() {
        return (a->kind == TypeKind::Boolean && b->isNumeric()) || (a->isNumeric() && b->kind == TypeKind::Boolean);
    };
    auto booleanWithString = [&]() {
        return (a->kind == TypeKind::Boolean && b->kind == TypeKind::String) || (a->kind == TypeKind::String && b->kind == TypeKind::Boolean);
    };

    switch (e->type) {
        case ExprType::AddOp:
            if (a->kind == TypeKind::String && b->kind == TypeKind::String) {
                return Types::String();
            }
            if ((a->kind == TypeKind::String || a->kind == TypeKind::Char) && (b->kind == TypeKind::String || b->kind == TypeKind::Char)) {
                coerce(e->left, Types::String());
                coerce(e->right, Types::String());
                return Types::String();
            }
            [[fallthrough]];
        case ExprType::SubOp:
        case ExprType::MulOp:
        case ExprType::ModOp:
            if (a->kind == TypeKind::String || b->kind == TypeKind::String) {
                if (!numberLike(a) || !numberLike(b)) {
                    return bad();
                }
                coerce(e->left, Types::Single());
                coerce(e->right, Types::Single());
                return Types::Single();
            }
            return (arithmeticLike(a) && arithmeticLike(b)) ? numericCommon() : bad();

        case ExprType::DivOp:
        case ExprType::ExpOp:
            if (!numberLike(a) || !numberLike(b)) {
                return bad();
            }
            coerce(e->left, Types::Single());
            coerce(e->right, Types::Single());
            return Types::Single();

        case ExprType::FloorDivOp:
            if (!numberLike(a) || !numberLike(b)) {
                return bad();
            }
            coerce(e->left, Types::Integer());
            coerce(e->right, Types::Integer());
            return Types::Integer();

        case ExprType::StrConcatOp: {
            auto joinable = [](Type* t) { return t->isPrimitive() || t->kind == TypeKind::String; };
            if (!joinable(a) || !joinable(b)) {
                return bad();
            }
            coerce(e->left, Types::String());
            coerce(e->right, Types::String());
            return Types::String();
        }

        case ExprType::LtOp:
        case ExprType::GtOp:
        case ExprType::LteOp:
        case ExprType::GteOp: {
            if (stringWithNumber()) {
                coerce(e->left, Types::Single());
                coerce(e->right, Types::Single());
                return Types::Boolean();
            }
            if (booleanWithNumber()) {
                numericCommon();
                return Types::Boolean();
            }
            if (booleanWithString()) {
                coerce(e->left, Types::Boolean());
                coerce(e->right, Types::Boolean());
                return Types::Boolean();
            }
            Type* common = Types::common(a, b);
            if (!common || !(common->isNumeric() || common->kind == TypeKind::Boolean || common->kind == TypeKind::String || common->kind == TypeKind::Char)) {
                return bad();
            }
            coerce(e->left, common);
            coerce(e->right, common);
            return Types::Boolean();
        }

        case ExprType::EqOp:
        case ExprType::NeqOp: {
            if (stringWithNumber()) {
                coerce(e->left, Types::Single());
                coerce(e->right, Types::Single());
                return Types::Boolean();
            }
            if (booleanWithNumber()) {
                numericCommon();
                return Types::Boolean();
            }
            if (booleanWithString()) {
                coerce(e->left, Types::Boolean());
                coerce(e->right, Types::Boolean());
                return Types::Boolean();
            }
            Type* common = Types::common(a, b);
            if (common && (common->isPrimitive() || common->kind == TypeKind::String)) {
                coerce(e->left, common);
                coerce(e->right, common);
                return Types::Boolean();
            }
            typeError(e->line, "Operator '%s' is not defined for types '%s' and '%s'", opName(e->type), a->name().c_str(), b->name().c_str());
            return Types::Error();
        }

        case ExprType::IsOp:
        case ExprType::IsNotOp:
            if (!a->isReference() || !b->isReference()) {
                typeError(e->line, "Operator '%s' requires reference types, got '%s' and '%s'", opName(e->type), a->name().c_str(), b->name().c_str());
                return Types::Error();
            }
            return Types::Boolean();

        case ExprType::AndOp:
        case ExprType::OrOp:
            if (a->kind == TypeKind::Boolean && b->kind == TypeKind::Boolean) {
                return Types::Boolean();
            }
            if ((a->kind == TypeKind::Boolean && b->kind == TypeKind::String) || (a->kind == TypeKind::String && b->kind == TypeKind::Boolean)) {
                coerce(e->left, Types::Boolean());
                coerce(e->right, Types::Boolean());
                return Types::Boolean();
            }
            if (numberLike(a) && numberLike(b)) {
                coerce(e->left, Types::Integer());
                coerce(e->right, Types::Integer());
                return Types::Integer();
            }
            return bad();

        case ExprType::AndAlsoOp:
        case ExprType::OrElseOp:
            if (Types::conversionRank(a, Types::Boolean()) == 0 || Types::conversionRank(b, Types::Boolean()) == 0) {
                return bad();
            }
            coerce(e->left, Types::Boolean());
            coerce(e->right, Types::Boolean());
            return Types::Boolean();

        default:
            diagnostics.error(ErrorKind::Internal, e->line, "Unhandled operator kind %d", static_cast<int>(e->type));
            return Types::Error();
    }
}

/* Casts */

static bool castable(Type* from, Type* to) {
    if (from->isError() || to->isError() || Types::conversionRank(from, to) > 0) {
        return true;
    }
    return from->isArray() && to->isArray() && (to->isAssignableFrom(from) || from->isAssignableFrom(to));
}

Type* SemanticAnalyzer::analyzeCast(Context& c, ExprNode* e) {
    Type* target = resolveType(e->datatype);
    Type* from = valueExpr(c, e->operand);
    if (!target || target->isError() || from->isError()) {
        return Types::Error();
    }
    if (!castable(from, target)) {
        typeError(e->line, "Cannot convert '%s' to '%s'", from->name().c_str(), target->name().c_str());
        return Types::Error();
    }
    touchType(c, target);
    e->type = ExprType::Convert;
    return target;
}

/* If(cond, a, b) and If(a, b) */

Type* SemanticAnalyzer::analyzeIfExpr(Context& c, ExprNode* e, Type* expected) {
    requireBoolean(c, e->condition, "If condition");
    Type* a = valueExpr(c, e->then_expr, expected);
    Type* b = valueExpr(c, e->else_expr, expected);
    if (a->isError() || b->isError()) {
        return Types::Error();
    }
    Type* common = Types::common(a, b);
    if (!common) {
        typeError(e->line, "If: operands of types '%s' and '%s' have no common type", a->name().c_str(), b->name().c_str());
        return Types::Error();
    }
    coerce(e->then_expr, common);
    coerce(e->else_expr, common);
    return common;
}

Type* SemanticAnalyzer::analyzeCoalesce(Context& c, ExprNode* e, Type* expected) {
    Type* a = valueExpr(c, e->left, expected);
    Type* b = valueExpr(c, e->right, expected);
    if (a->isError() || b->isError()) {
        return Types::Error();
    }
    if (!a->isReference()) {
        typeError(e->line, "First operand of If(a, b) must be a reference type, not '%s'", a->name().c_str());
        return Types::Error();
    }
    Type* common = Types::common(a, b);
    if (!common) {
        typeError(e->line, "If: operands of types '%s' and '%s' have no common type", a->name().c_str(), b->name().c_str());
        return Types::Error();
    }
    coerce(e->right, common);
    return common;
}

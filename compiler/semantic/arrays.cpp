#include <cstddef>
#include "compiler/semantic/analyzer.hpp"

bool SemanticAnalyzer::checkInitLevel(Context& c, const std::vector<ExprNode*>& elements, Type* elemType, int rank, int level, std::vector<size_t>& sizes, int line) {
    if (sizes[level] == static_cast<size_t>(-1)) {
        sizes[level] = elements.size();
    } else if (sizes[level] != elements.size()) {
        typeError(line, "Array initializer is not rectangular: lists of %d and %d element(s) at the same level", static_cast<int>(sizes[level]), static_cast<int>(elements.size()));
        return false;
    }

    bool ok = true;
    for (ExprNode* el : elements) {
        if (level == rank - 1) {
            valueExpr(c, el, elemType);
            if (!checkAssignable(elemType, el, line, "array initializer")) {
                ok = false;
            }
        } else if (el->type == ExprType::Collection) {
            el->resolved = Resolved::ArrayLiteral;
            el->dtype = Types::arrayOf(elemType, rank - level - 1);
            if (!checkInitLevel(c, el->elements, elemType, rank, level + 1, sizes, line)) {
                ok = false;
            }
        } else {
            typeError(line, "An initializer of an array with %d dimensions needs nested {...} lists", rank);
            ok = false;
        }
    }
    return ok;
}

bool SemanticAnalyzer::checkArrayInitializer(Context& c, const std::vector<ExprNode*>& elements, Type* arrayType, int line) {
    std::vector<size_t> sizes(arrayType->rank, static_cast<size_t>(-1));
    return checkInitLevel(c, elements, arrayType->elem, arrayType->rank, 0, sizes, line);
}

Type* SemanticAnalyzer::inferLiteral(Context& c, ExprNode* literal, int& rank) {
    if (literal->elements.empty()) {
        typeError(literal->line, "Cannot infer the element type of an empty array literal");
        return nullptr;
    }
    bool nested = literal->elements[0]->type == ExprType::Collection;
    Type* common = nullptr;
    int innerRank = 0;

    for (ExprNode* el : literal->elements) {
        Type* t = nullptr;
        if ((el->type == ExprType::Collection) != nested) {
            typeError(literal->line, "Array literal mixes values and nested {...} lists");
            return nullptr;
        }
        if (nested) {
            int r = 0;
            t = inferLiteral(c, el, r);
            if (!t) {
                return nullptr;
            }
            if (innerRank != 0 && innerRank != r) {
                typeError(literal->line, "Nested array literals have different numbers of dimensions");
                return nullptr;
            }
            innerRank = r;
        } else {
            t = valueExpr(c, el);
            if (t->isError()) {
                return nullptr;
            }
        }
        common = common ? Types::common(common, t) : t;
        if (!common) {
            typeError(literal->line, "Cannot infer the element type of the array literal");
            return nullptr;
        }
    }
    if (common->kind == TypeKind::Null) {
        typeError(literal->line, "Cannot infer the element type of the array literal from Nothing");
        return nullptr;
    }
    rank = innerRank + 1;
    return common;
}

Type* SemanticAnalyzer::analyzeCollection(Context& c, ExprNode* e, Type* expected) {
    e->resolved = Resolved::ArrayLiteral;

    if (expected && expected->isArray()) {
        return checkArrayInitializer(c, e->elements, expected, e->line) ? expected : Types::Error();
    }

    int rank = 0;
    Type* elemType = inferLiteral(c, e, rank);
    if (!elemType) {
        return Types::Error();
    }
    Type* arrayType = Types::arrayOf(elemType, rank);
    return checkArrayInitializer(c, e->elements, arrayType, e->line) ? arrayType : Types::Error();
}

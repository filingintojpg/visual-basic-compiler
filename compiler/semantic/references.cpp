#include "compiler/semantic/analyzer.hpp"

void SemanticAnalyzer::registerClassHeader(ClassRecord* cls) {
    cls->pool.classRef(cls->jvmName);
    cls->pool.classRef(cls->parent ? cls->parent->jvmName : "java/lang/Object");
}

void SemanticAnalyzer::touchType(Context& c, Type* type) {
    if (!type) {
        return;
    }
    if (type->kind == TypeKind::Class) {
        c.cls->pool.classRef(type->cls->jvmName);
    } else if (type->kind == TypeKind::Array) {
        c.cls->pool.classRef(type->descriptor());
    } else if (type->kind == TypeKind::String) {
        c.cls->pool.classRef("java/lang/String");
    }
}

void SemanticAnalyzer::touchField(Context& c, FieldRecord* field) {
    if (!field->type) {
        return;
    }
    c.cls->pool.fieldRef(field->owner->jvmName, field->name, field->type->descriptor());
}

void SemanticAnalyzer::touchMethod(Context& c, MethodRecord* method) {
    c.cls->pool.methodRef(method->owner->jvmName, method->name, method->descriptor());
}

void SemanticAnalyzer::touchLiteral(Context& c, ExprNode* e) {
    switch (e->type) {
        case ExprType::Int:
            if (e->intValue < -32768 || e->intValue > 32767) {
                c.cls->pool.integerConst(e->intValue);
            }
            break;
        case ExprType::Float:
            if (e->floatValue != 0.0f && e->floatValue != 1.0f && e->floatValue != 2.0f) {
                c.cls->pool.floatConst(e->floatValue);
            }
            break;
        case ExprType::String:
            c.cls->pool.stringConst(e->text);
            break;
        default:
            break;
    }
}

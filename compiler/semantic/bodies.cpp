#include "compiler/semantic/analyzer.hpp"

void SemanticAnalyzer::analyzeClass(ClassRecord* cls) {
    registerClassHeader(cls);
    for (FieldRecord* field : cls->fieldList) {
        analyzeFieldInit(field);
    }
    for (MethodRecord* method : cls->methodList) {
        analyzeMethod(method);
    }
}

static bool isCtorCallStmt(const StmtNode* s) {
    if (!s || s->type != StmtType::Call || !s->expr) {
        return false;
    }
    const ExprNode* e = s->expr;
    if (e->type == ExprType::CallOrIndex) {
        e = e->left;
    }
    if (!e || e->type != ExprType::MemberAccess || e->text != "new" || !e->left) {
        return false;
    }
    return e->left->type == ExprType::Me || e->left->type == ExprType::MyBase;
}

void SemanticAnalyzer::analyzeMethod(MethodRecord* method) {
    ClassRecord* cls = method->owner;

    if (!method->node) {
        resolveImplicitBaseCtor(method, cls->node->line);
        return;
    }
    MethodNode* node = method->node;

    Context c;
    c.cls = cls;
    c.method = method;
    c.isStatic = method->isStatic;
    c.scopes.emplace_back();

    if (!method->isStatic) {
        method->localCount = 1;
    }
    if (method == entryPoint && method->params.empty()) {
        method->localCount = 1;
    }
    for (size_t i = 0; i < method->params.size(); ++i) {
        LocalVarRecord* p = method->params[i];
        p->index = method->localCount++;
        c.scopes[0][p->name] = p;
        method->locals.push_back(p);

        node->params[i]->localIndex = p->index;
        node->params[i]->dtype = p->type;
    }

    Context defaults = c;
    defaults.isStatic = true;
    for (LocalVarRecord* p : method->params) {
        if (!p->isOptional || !p->defaultValue) {
            continue;
        }
        valueExpr(defaults, p->defaultValue, p->type);
        checkAssignable(p->type, p->defaultValue, p->line, "default value of an optional parameter");
        if (!isConstantExpr(p->defaultValue)) {
            valueError(p->line, "Default value of parameter '%s' must be a constant expression", p->name.c_str());
        }
    }

    c.firstStmt = node->body.empty() ? nullptr : node->body.front();
    bool explicitCtorCall = method->isConstructor && isCtorCallStmt(c.firstStmt);

    analyzeBlock(c, node->body, false);

    if (method->isConstructor && !explicitCtorCall) {
        resolveImplicitBaseCtor(method, node->line);
    }

    if (method->returnType->kind != TypeKind::Void && !method->returnType->isError() && c.returnCount == 0) {
        flowError(node->line, "Function '%s' must return a value of type '%s'", node->name.c_str(), method->returnType->name().c_str());
    }
    if (method->localCount >= 65535) {
        diagnostics.error(ErrorKind::Codegen, node->line, "Too many local variables in method '%s'", node->name.c_str());
    }
}

void SemanticAnalyzer::resolveImplicitBaseCtor(MethodRecord* ctor, int line) {
    ClassRecord* parent = ctor->owner->parent;
    if (!parent) {
        return;
    }
    MethodRecord* chosen = nullptr;
    for (MethodRecord* candidate : parent->constructors()) {
        if (candidate->minArgs() == 0) {
            chosen = candidate;
        }
    }
    if (!chosen) {
        nameError(line, "Class '%s' has no constructor that can be called without arguments; call MyBase.New explicitly", parent->name.c_str());
        return;
    }
    if (chosen->access == AccessModifier::Private) {
        nameError(line, "Constructor of the base class '%s' is Private and not accessible", parent->name.c_str());
        return;
    }
    ctor->baseCtor = chosen;
    ctor->owner->pool.methodRef(parent->jvmName, chosen->name, chosen->descriptor());
}

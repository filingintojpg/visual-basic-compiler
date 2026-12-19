#include "compiler/semantic/analyzer.hpp"

/* Choosing an overload */

MethodRecord* SemanticAnalyzer::pickOverload(const std::vector<MethodRecord*>& candidates, const std::vector<ExprNode*>& args, int line, const std::string& name) {
    std::vector<MethodRecord*> best;
    int bestScore = -1000000;
    const size_t n = args.size();

    for (MethodRecord* m : candidates) {
        if (n < m->minArgs() || (n > m->maxArgs() && !m->isVariadic)) {
            continue;
        }
        int score = 0;
        bool fits = true;
        for (size_t i = 0; i < n && i < m->params.size(); ++i) {
            int rank = Types::conversionRank(args[i]->dtype, m->params[i]->type);
            if (rank == 0) {
                fits = false;
                break;
            }
            score += rank;
        }
        if (!fits) {
            continue;
        }
        if (n < m->params.size()) {
            score -= static_cast<int>(m->params.size() - n);
        }
        if (m->isVariadic) {
            score -= 1;
        }
        if (score > bestScore) {
            bestScore = score;
            best.assign(1, m);
        } else if (score == bestScore) {
            best.push_back(m);
        }
    }

    if (best.empty()) {
        std::string types;
        for (size_t i = 0; i < n; ++i) {
            if (i > 0) {
                types += ", ";
            }
            types += args[i]->dtype->name();
        }
        typeError(line, "No overload of '%s' accepts the arguments (%s)", name.c_str(), types.c_str());
        return nullptr;
    }
    if (best.size() > 1) {
        typeError(line, "Call to '%s' is ambiguous between '%s' and '%s'", name.c_str(),
                  best[0]->displayName().c_str(), best[1]->displayName().c_str());
        return nullptr;
    }
    return best[0];
}

void SemanticAnalyzer::applyArgs(MethodRecord* method, std::vector<ExprNode*>& args) {
    for (size_t i = 0; i < args.size() && i < method->params.size(); ++i) {
        coerce(args[i], method->params[i]->type);
    }
}

/* Calls */

void SemanticAnalyzer::markCall(ExprNode* e, const std::string& name) {
    if (e->type == ExprType::CallOrIndex) {
        ExprNode* callee = e->left;
        e->left = (callee->type == ExprType::MemberAccess) ? callee->left : nullptr;
    }
    e->text = name;
    e->type = ExprType::Call;
}

bool SemanticAnalyzer::analyzeArgs(Context& c, std::vector<ExprNode*>& args) {
    bool ok = true;
    for (ExprNode* a : args) {
        if (valueExpr(c, a)->isError()) {
            ok = false;
        }
    }
    return ok;
}

Type* SemanticAnalyzer::finishCall(Context& c, ExprNode* e, const std::vector<MethodRecord*>& candidates, std::vector<ExprNode*>& args, const std::string& name, bool viaClass, bool implicitReceiver) {
    if (!analyzeArgs(c, args)) {
        return Types::Error();
    }

    MethodRecord* m = pickOverload(candidates, args, e->line, name);
    if (!m) {
        return Types::Error();
    }

    checkAccess(c, m->access, m->owner, "Method", name, e->line);
    if (!m->isStatic && (viaClass || (implicitReceiver && c.isStatic))) {
        valueError(e->line, "Method '%s' is not Shared; an object reference is required", name.c_str());
        return Types::Error();
    }

    applyArgs(m, args);
    e->resolved = m->isStatic ? Resolved::StaticCall : Resolved::Call;
    e->ref = m;
    touchMethod(c, m);
    markCall(e, name);
    return m->returnType;
}

Type* SemanticAnalyzer::finishCtorCall(Context& c, ExprNode* e, const MemberLookup& lookup, std::vector<ExprNode*>& args) {
    if (!c.method || !c.method->isConstructor) {
        flowError(e->line, "Me.New and MyBase.New can be used only inside an instance constructor");
        return Types::Error();
    }
    if (c.currentStmt != c.firstStmt) {
        flowError(e->line, "A constructor call must be the first statement of a constructor");
        return Types::Error();
    }
    if (lookup.isMyBase && !c.cls->parent) {
        nameError(e->line, "Class '%s' has no base class", c.cls->name.c_str());
        return Types::Error();
    }

    if (!analyzeArgs(c, args)) {
        return Types::Error();
    }

    MethodRecord* ctor = pickOverload(lookup.methods, args, e->line, lookup.owner->name + ".New");
    if (!ctor) {
        return Types::Error();
    }
    if (!lookup.isMyBase && ctor == c.method) {
        flowError(e->line, "A constructor cannot call itself");
        return Types::Error();
    }
    checkAccess(c, ctor->access, ctor->owner, "Constructor", lookup.owner->name, e->line);
    applyArgs(ctor, args);

    if (lookup.isMyBase) {
        c.method->baseCtor = ctor;
    } else {
        c.method->callsOwnCtor = true;
        c.method->ownCtor = ctor;
        c.method->ownCtorLine = e->line;
    }
    e->resolved = Resolved::CtorCall;
    e->ref = ctor;
    touchMethod(c, ctor);
    markCall(e, "new");
    return Types::Void();
}

/* Indexing */

Type* SemanticAnalyzer::finishIndex(Context& c, ExprNode* e, Type* calleeType) {
    bool argsOk = analyzeArgs(c, e->args);
    if (calleeType->isError() || !argsOk) {
        return Types::Error();
    }

    if (calleeType->isArray()) {
        if (static_cast<int>(e->args.size()) != calleeType->rank) {
            typeError(e->line, "Array of type '%s' has %d dimension(s), but %d index(es) given", calleeType->name().c_str(), calleeType->rank, static_cast<int>(e->args.size()));
            return Types::Error();
        }
        for (ExprNode* a : e->args) {
            if (Types::conversionRank(a->dtype, Types::Integer()) == 0) {
                typeError(e->line, "Array index must be Integer, got '%s'", a->dtype->name().c_str());
                return Types::Error();
            }
            coerce(a, Types::Integer());
        }
        e->resolved = Resolved::Index;
        e->type = ExprType::Index;
        return calleeType->elem;
    }

    if (calleeType->kind == TypeKind::String) {
        if (e->args.size() != 1 || Types::conversionRank(e->args[0]->dtype, Types::Integer()) == 0) {
            typeError(e->line, "String index must be a single Integer");
            return Types::Error();
        }
        coerce(e->args[0], Types::Integer());
        e->resolved = Resolved::StringIndex;
        e->type = ExprType::Index;
        return Types::Char();
    }

    typeError(e->line, "Expression of type '%s' is not an array, a string or a method and cannot be indexed or called", calleeType->name().c_str());
    return Types::Error();
}

/* Call or indexing */

Type* SemanticAnalyzer::analyzeCallOrIndex(Context& c, ExprNode* e) {
    ExprNode* callee = e->left;

    if (callee->type == ExprType::Id && !callee->parenthesized) {
        NameLookup n = lookupName(c, callee);
        switch (n.kind) {
            case NameLookup::Local:
            case NameLookup::Field:
            case NameLookup::Global:
                return finishIndex(c, e, analyzeExpr(c, callee));

            case NameLookup::Methods:
                return finishCall(c, e, n.methods, e->args, callee->text, false, true);

            case NameLookup::Class:
                typeError(e->line, "'%s' is a type and cannot be called; use New to create an object", callee->text.c_str());
                break;

            case NameLookup::None:
                break;
        }
        return Types::Error();
    }

    if (callee->type == ExprType::MemberAccess && !callee->parenthesized) {
        MemberLookup r = lookupMember(c, callee);
        switch (r.kind) {
            case MemberLookup::Field: {
                Type* fieldType = annotateField(c, callee, r.field, r.viaClass);
                callee->dtype = fieldType;
                return finishIndex(c, e, fieldType);
            }
            case MemberLookup::Methods:
                return finishCall(c, e, r.methods, e->args, callee->text, r.viaClass, false);

            case MemberLookup::CtorGroup:
                return finishCtorCall(c, e, r, e->args);

            case MemberLookup::ArrayLength:
                typeError(e->line, "'Length' is an Integer and cannot be indexed or called");
                break;

            case MemberLookup::Failed:
                break;
        }
        return Types::Error();
    }

    return finishIndex(c, e, valueExpr(c, callee));
}

/* New */

Type* SemanticAnalyzer::analyzeNew(Context& c, ExprNode* e) {
    Type* t = resolveType(e->datatype);
    if (!t || t->isError()) {
        return Types::Error();
    }
    touchType(c, t);

    if (e->hasInitializer) {
        e->resolved = Resolved::NewArray;
        for (ExprNode* a : e->args) {
            requireInteger(c, a, "array bound");
        }
        if (!t->isArray()) {
            typeError(e->line, "'New' with an initializer must create an array");
            return Types::Error();
        }
        if (!checkArrayInitializer(c, e->elements, t, e->line)) {
            return Types::Error();
        }

        if (!e->elements.empty()) {
            const std::vector<ExprNode*>* level = &e->elements;
            for (size_t d = 0; d < e->args.size() && d < static_cast<size_t>(t->rank) && level; ++d) {
                long long bound = 0;
                if (evalIntConst(e->args[d], bound) == ConstResult::Value && bound + 1 != static_cast<long long>(level->size())) {
                    if (t->rank == 1) {
                        typeError(e->line, "Array initializer has %d element(s), but the bound %lld requires %lld", static_cast<int>(level->size()), bound, bound + 1);
                    } else {
                        typeError(e->line, "Array initializer has %d element(s) in dimension %d, but the bound %lld requires %lld", static_cast<int>(level->size()), static_cast<int>(d + 1), bound, bound + 1);
                    }
                    return Types::Error();
                }
                level = (!level->empty() && (*level)[0]->type == ExprType::Collection) ? &(*level)[0]->elements : nullptr;
            }
        }
        return t;
    }

    if (t->isPrimitive() && e->args.empty()) {
        makeDefaultLiteral(e, t);
        return t;
    }

    ClassRecord* cls = nullptr;
    if (t->kind == TypeKind::Class) {
        cls = t->cls;
    } else if (t->kind == TypeKind::String) {
        cls = Rtl::instance().find("string");
    }
    if (!cls) {
        typeError(e->line, "'New' cannot be used with type '%s'", t->name().c_str());
        return Types::Error();
    }
    if (!analyzeArgs(c, e->args)) {
        return Types::Error();
    }

    MethodRecord* ctor = pickOverload(cls->constructors(), e->args, e->line, "New " + cls->name);
    if (!ctor) {
        return Types::Error();
    }
    checkAccess(c, ctor->access, cls, "Constructor", cls->name, e->line);
    applyArgs(ctor, e->args);
    e->resolved = Resolved::NewObject;
    e->ref = ctor;
    touchMethod(c, ctor);
    return t;
}

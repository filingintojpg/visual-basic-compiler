#pragma once
#include <cstdarg>
#include <map>
#include <string>
#include <vector>
#include <unordered_map>
#include "compiler/nodes.hpp"
#include "compiler/semantic/diagnostics.hpp"
#include "compiler/semantic/records.hpp"
#include "compiler/semantic/rtl.hpp"

#if defined(__GNUC__)
#define PRINTF_FORMAT(format_index, args_index) __attribute__((format(printf, format_index, args_index)))
#else
#define PRINTF_FORMAT(format_index, args_index)
#endif

enum class ConstResult { NotConstant, Value, DivisionByZero, Overflow };

// Several passes:
//   1. Class records
//   2. Class members records and searching Main()
//   3. Method bodies
class SemanticAnalyzer {
public:
    int analyze(ProgramNode* program);

    Diagnostics diagnostics;
    std::vector<ClassRecord*> classes;
    MethodRecord* entryPoint = nullptr;

private:
    /* First pass */
    ClassRecord* findClass(const std::string& name) const;
    void declareClasses(ProgramNode* program);

    /* Second pass */
    void resolveParents();
    Type* resolveType(TypeNode* node);
    void declareMembers(ClassRecord* cls);
    void declareField(ClassRecord* cls, FieldNode* decl, VariableNode* node);
    void declareMethod(ClassRecord* cls, MethodNode* node);
    void findEntryPoint();

    /* Third pass */
    enum class LoopKind { Do, For, While, Select };

    /* Context of analysis of method */
    struct Context {
        ClassRecord* cls = nullptr;
        MethodRecord* method = nullptr;
        bool isStatic = false;
        struct Scope : std::unordered_map<std::string, LocalVarRecord*> { size_t firstLocal = 0; };
        std::vector<Scope> scopes;
        const StmtNode* firstStmt = nullptr;
        const StmtNode* currentStmt = nullptr;
        size_t returnCount = 0;
        std::vector<LoopKind> loops;
    };

    /* What a lone name refers to */
    struct NameLookup {
        enum Kind { None, Local, Field, Methods, Class, Global } kind = None;
        LocalVarRecord* local = nullptr;
        FieldRecord* field = nullptr;
        std::vector<MethodRecord*> methods;
        ClassRecord* cls = nullptr;
    };

    /* What a.b refers to */
    struct MemberLookup {
        enum Kind { Failed, Field, Methods, CtorGroup, ArrayLength } kind = Failed;
        FieldRecord* field = nullptr;
        std::vector<MethodRecord*> methods;
        ClassRecord* owner = nullptr;
        bool viaClass = false;
        bool isMyBase = false;
    };

    /* Implicit conversions */
    void wrapConvert(ExprNode* e, Type* target);
    void makeDefaultLiteral(ExprNode* e, Type* type);
    void coerce(ExprNode* e, Type* target);
    bool checkAssignable(Type* target, ExprNode* value, int line, const char* context);

    /* Expressions */
    Type* analyzeExpr(Context& c, ExprNode* e, Type* expected = nullptr);
    Type* valueExpr(Context& c, ExprNode* e, Type* expected = nullptr);
    void requireConvertible(Context& c, ExprNode* e, Type* target, const char* what);
    void requireInteger(Context& c, ExprNode* e, const char* what) { requireConvertible(c, e, Types::Integer(), what); }
    void requireBoolean(Context& c, ExprNode* e, const char* what) { requireConvertible(c, e, Types::Boolean(), what); }
    Type* analyzeInitializer(Context& c, VariableNode* v, Type* declared, bool isConst, const char* kind);
    bool analyzeArgs(Context& c, std::vector<ExprNode*>& args);
    Type* analyzeId(Context& c, ExprNode* e);
    Type* analyzeMember(Context& c, ExprNode* e);
    NameLookup lookupName(Context& c, ExprNode* e);
    MemberLookup lookupMember(Context& c, ExprNode* e);
    Type* annotateField(Context& c, ExprNode* e, FieldRecord* field, bool viaClass);
    LocalVarRecord* lookupLocal(Context& c, const std::string& name) const;
    bool checkAccess(Context& c, AccessModifier access, ClassRecord* owner, const char* what, const std::string& name, int line);
    ClassRecord* ownerClassOf(const Type* type) const;
    Type* fieldType(FieldRecord* field, int line);
    void analyzeFieldInit(FieldRecord* field);
    bool isConstantExpr(const ExprNode* e) const;
    void checkConstantCycles();
    void checkConstructorCycles();
    ConstResult evalIntConst(const ExprNode* e, long long& out) const;
    void checkConstantArithmetic(const ExprNode* e);

    /* Calls, indexing, New */
    Type* analyzeCallOrIndex(Context& c, ExprNode* e);
    Type* analyzeNew(Context& c, ExprNode* e);
    Type* finishCall(Context& c, ExprNode* e, const std::vector<MethodRecord*>& candidates, std::vector<ExprNode*>& args, const std::string& name, bool viaClass, bool implicitReceiver);
    Type* finishCtorCall(Context& c, ExprNode* e, const MemberLookup& lookup, std::vector<ExprNode*>& args);
    Type* finishIndex(Context& c, ExprNode* e, Type* calleeType);
    MethodRecord* pickOverload(const std::vector<MethodRecord*>& candidates, const std::vector<ExprNode*>& args, int line, const std::string& name);
    void applyArgs(MethodRecord* method, std::vector<ExprNode*>& args);
    void markCall(ExprNode* e, const std::string& name);

    /* Bodies and statements */
    void analyzeClass(ClassRecord* cls);
    void analyzeMethod(MethodRecord* method);
    void resolveImplicitBaseCtor(MethodRecord* ctor, int line);
    LocalVarRecord* declareLocal(Context& c, const std::string& name, Type* type, bool isConst, int line);
    void pushScope(Context& c);
    ExprNode* cloneExpr(const ExprNode* e) const;
    void analyzeBlock(Context& c, Block& block, bool newScope = true);
    void analyzeStmt(Context& c, StmtNode* s);
    void analyzeVarDecl(Context& c, StmtNode* s);
    void analyzeAssignment(Context& c, StmtNode* s);
    void analyzeReturn(Context& c, StmtNode* s);
    void analyzeIf(Context& c, StmtNode* s);
    void analyzeWhile(Context& c, StmtNode* s);
    void analyzeDo(Context& c, StmtNode* s);
    void analyzeFor(Context& c, StmtNode* s);
    void analyzeForEach(Context& c, StmtNode* s);
    void analyzeSelect(Context& c, StmtNode* s);
    void analyzeJump(Context& c, StmtNode* s);

    /* Operators */
    Type* analyzeUnary(Context& c, ExprNode* e);
    Type* analyzeBinary(Context& c, ExprNode* e);
    Type* analyzeCast(Context& c, ExprNode* e);
    Type* analyzeIfExpr(Context& c, ExprNode* e, Type* expected);
    Type* analyzeCoalesce(Context& c, ExprNode* e, Type* expected);

    /* Arrays */
    Type* analyzeCollection(Context& c, ExprNode* e, Type* expected);
    Type* inferLiteral(Context& c, ExprNode* literal, int& rank);
    bool checkArrayInitializer(Context& c, const std::vector<ExprNode*>& elements, Type* arrayType, int line);
    bool checkInitLevel(Context& c, const std::vector<ExprNode*>& elements, Type* elemType, int rank, int level, std::vector<size_t>& sizes, int line);

    /* Constant pool */
    void registerClassHeader(ClassRecord* cls);
    void touchType(Context& c, Type* type);
    void touchField(Context& c, FieldRecord* field);
    void touchMethod(Context& c, MethodRecord* method);
    void touchLiteral(Context& c, ExprNode* e);

    /* Error reporting */
    void nameError(int line, const char* format, ...) PRINTF_FORMAT(3, 4);
    void typeError(int line, const char* format, ...) PRINTF_FORMAT(3, 4);
    void valueError(int line, const char* format, ...) PRINTF_FORMAT(3, 4);
    void flowError(int line, const char* format, ...) PRINTF_FORMAT(3, 4);
    void report(ErrorKind kind, int line, const char* format, va_list args);

    std::map<std::string, ClassRecord*> _classMap;
};

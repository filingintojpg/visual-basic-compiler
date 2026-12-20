#include <iostream>
#include <cstdio>
#include "compiler/ast.hpp"
#include "compiler/semantic/analyzer.hpp"

extern bool DEBUG_LEXER;
extern bool DEBUG_LEXER_BY_LINE;
extern bool DEBUG_LEXER_EOL;
extern bool DEBUG_PARSER_AST;
extern bool DEBUG_SEMANTIC_AST;

extern int yydebug;
extern int yyparse();
extern FILE* yyin;

extern int lexerErrors;
extern int parserErrors;
extern int semanticErrors;

extern ProgramNode* program_root;

void setDebugOptions() {
    DEBUG_LEXER = false;
    DEBUG_LEXER_BY_LINE = false;
    DEBUG_LEXER_EOL = false;

    yydebug = 0;
    DEBUG_PARSER_AST = false;

    DEBUG_SEMANTIC_AST = false;
}

int main(int argc, char* argv[]) {
    setDebugOptions();

    if (argc != 2) {
        std::cerr << "File path required only" << std::endl;
        return 1;
    }

    yyin = fopen(argv[1], "r");
    if (!yyin) {
        std::cerr << "Error opening file: " << argv[1] << std::endl;
        return 1;
    }

    yyparse();
    fclose(yyin);
    if (lexerErrors > 0 || parserErrors > 0) {
        std::cerr << "\nCompilation failed: " << lexerErrors << " lexer error(s), " << parserErrors << " parser error(s)" << std::endl;
        return 1;
    }

    if (DEBUG_PARSER_AST && !DEBUG_SEMANTIC_AST) {
        render_ast(program_root, argv[1]);
    }

    SemanticAnalyzer analyzer;
    semanticErrors = analyzer.analyze(program_root);
    if (semanticErrors > 0) {
        std::cerr << "\nCompilation failed: " << semanticErrors << " semantic error(s)" << std::endl;
        analyzer.diagnostics.print();
        return 1;
    }

    if (DEBUG_SEMANTIC_AST) {
        render_ast(program_root, argv[1]);
    }

    return 0;
}

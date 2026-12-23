#pragma once
#include <cstdint>
#include <string>
#include <vector>
#include "compiler/semantic/constant_pool.hpp"

enum class Op : uint8_t {
    // constants
    AconstNull = 0x01, IconstM1 = 0x02, Iconst0 = 0x03, Iconst1 = 0x04, Iconst2 = 0x05, Iconst3 = 0x06,
    Iconst4 = 0x07, Iconst5 = 0x08, Fconst0 = 0x0B, Fconst1 = 0x0C, Fconst2 = 0x0D,
    // arrays: load and store an element
    Iaload = 0x2E, Faload = 0x30, Aaload = 0x32, Baload = 0x33, Caload = 0x34,
    Iastore = 0x4F, Fastore = 0x51, Aastore = 0x53, Bastore = 0x54, Castore = 0x55,
    // stack
    Pop = 0x57, Dup = 0x59, DupX1 = 0x5A, Dup2 = 0x5C, Swap = 0x5F,
    // arithmetic
    Iadd = 0x60, Fadd = 0x62, Isub = 0x64, Fsub = 0x66, Imul = 0x68, Fmul = 0x6A, Idiv = 0x6C, Fdiv = 0x6E,
    Irem = 0x70, Frem = 0x72, Ineg = 0x74, Fneg = 0x76,
    Ishl = 0x78, Ishr = 0x7A, Iushr = 0x7C, Iand = 0x7E, Ior = 0x80, Ixor = 0x82,
    I2f = 0x86, Fcmpl = 0x95, Fcmpg = 0x96,
    // jumps
    Ifeq = 0x99, Ifne = 0x9A, Iflt = 0x9B, Ifge = 0x9C, Ifgt = 0x9D, Ifle = 0x9E,
    IfIcmpeq = 0x9F, IfIcmpne = 0xA0, IfIcmplt = 0xA1, IfIcmpge = 0xA2, IfIcmpgt = 0xA3, IfIcmple = 0xA4,
    IfAcmpeq = 0xA5, IfAcmpne = 0xA6, Goto = 0xA7, Ifnull = 0xC6, Ifnonnull = 0xC7,
    // returns
    Ireturn = 0xAC, Freturn = 0xAE, Areturn = 0xB0, Return = 0xB1,
    // fields and calls
    Getstatic = 0xB2, Putstatic = 0xB3, Getfield = 0xB4, Putfield = 0xB5,
    Invokevirtual = 0xB6, Invokespecial = 0xB7, Invokestatic = 0xB8,
    // objects and arrays
    New = 0xBB, Arraylength = 0xBE, Anewarray = 0xBD, Checkcast = 0xC0, Instanceof = 0xC1
};

enum class Kind { Int, Float, Ref };

enum class ArrayElem : uint8_t { Boolean = 4, Char = 5, Float = 6, Int = 10 };

struct Label {
    int id = -1;
};

class CodeBuilder {
public:
    explicit CodeBuilder(ConstantPool& pool) : _pool(pool) {}

    void pushNull();
    void pushInt(int32_t value);
    void pushFloat(float value);
    void pushString(const std::string& text);

    void load(Kind kind, int slot);
    void store(Kind kind, int slot);

    void op(Op instruction);

    Label newLabel();
    void place(Label label);
    void jump(Op instruction, Label target);

    void invoke(Op instruction, uint16_t methodRef);
    void field(Op instruction, uint16_t fieldRef);
    void typeOp(Op instruction, uint16_t classRef);
    void newArray(ArrayElem element);
    void multiNewArray(uint16_t arrayClassRef, int dimensions);

    bool reachable() const { return _reachable; }
    int stackDepth() const { return _depth; }

    std::vector<uint8_t> finish();
    uint16_t maxStack() const { return static_cast<uint16_t>(_maxDepth); }

private:
    struct LabelInfo {
        int position = -1;
        int depth = -1;
        bool deadPlace = false;
    };
    struct Fixup {
        int instructionPos;
        int label;
    };

    void emit1(uint32_t value);
    void emit2(uint32_t value);
    void changeStack(int needed, int delta);
    void stopFlow();
    void pushConstant(uint16_t index);
    const PoolEntry& entry(uint16_t index) const;
    std::string descriptorOf(uint16_t memberRef) const;

    ConstantPool& _pool;
    std::vector<uint8_t> _code;
    std::vector<LabelInfo> _labels;
    std::vector<Fixup> _fixups;
    bool _reachable = true;
    int _depth = 0;
    int _maxDepth = 0;
};

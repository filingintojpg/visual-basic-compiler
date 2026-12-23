#include "compiler/codegen/code_builder.hpp"
#include <cstring>
#include <stdexcept>

namespace {

struct Effect {
    int needed;
    int delta;
};

Effect simpleEffect(Op instruction) {
    switch (instruction) {
        case Op::AconstNull: case Op::IconstM1: case Op::Iconst0: case Op::Iconst1: case Op::Iconst2:
        case Op::Iconst3: case Op::Iconst4: case Op::Iconst5: case Op::Fconst0: case Op::Fconst1: case Op::Fconst2:
            return { 0, +1 };
        case Op::Iaload: case Op::Faload: case Op::Aaload: case Op::Baload: case Op::Caload:
            return { 2, -1 };
        case Op::Iastore: case Op::Fastore: case Op::Aastore: case Op::Bastore: case Op::Castore:
            return { 3, -3 };
        case Op::Pop:
            return { 1, -1 };
        case Op::Dup:
            return { 1, +1 };
        case Op::DupX1:
            return { 2, +1 };
        case Op::Dup2:
            return { 2, +2 };
        case Op::Swap:
            return { 2, 0 };
        case Op::Iadd: case Op::Fadd: case Op::Isub: case Op::Fsub: case Op::Imul: case Op::Fmul:
        case Op::Idiv: case Op::Fdiv: case Op::Irem: case Op::Frem:
        case Op::Ishl: case Op::Ishr: case Op::Iushr: case Op::Iand: case Op::Ior: case Op::Ixor:
        case Op::Fcmpl: case Op::Fcmpg:
            return { 2, -1 };
        case Op::Ineg: case Op::Fneg: case Op::I2f: case Op::Arraylength:
            return { 1, 0 };
        case Op::Ireturn: case Op::Freturn: case Op::Areturn:
            return { 1, -1 };
        case Op::Return:
            return { 0, 0 };
        default:
            throw std::logic_error("CodeBuilder::op: this instruction has operands, use its own method");
    }
}

bool isReturn(Op instruction) {
    return instruction == Op::Ireturn || instruction == Op::Freturn || instruction == Op::Areturn || instruction == Op::Return;
}

int jumpPops(Op instruction) {
    switch (instruction) {
        case Op::Goto:
            return 0;
        case Op::Ifeq: case Op::Ifne: case Op::Iflt: case Op::Ifge: case Op::Ifgt: case Op::Ifle:
        case Op::Ifnull: case Op::Ifnonnull:
            return 1;
        case Op::IfIcmpeq: case Op::IfIcmpne: case Op::IfIcmplt: case Op::IfIcmpge: case Op::IfIcmpgt: case Op::IfIcmple:
        case Op::IfAcmpeq: case Op::IfAcmpne:
            return 2;
        default:
            return -1;
    }
}

void parseMethodDescriptor(const std::string& d, int& args, int& results) {
    args = 0;
    size_t i = 1;
    while (i < d.size() && d[i] != ')') {
        char c = d[i];
        if (c == 'J' || c == 'D') {
            throw std::logic_error("Long and Double are not supported: " + d);
        }
        if (c == 'L') {
            i = d.find(';', i) + 1;
        } else if (c == '[') {
            while (d[i] == '[') {
                ++i;
            }
            i = (d[i] == 'L') ? d.find(';', i) + 1 : i + 1;
        } else {
            ++i;
        }
        ++args;
    }
    char r = d[i + 1];
    if (r == 'J' || r == 'D') {
        throw std::logic_error("Long and Double are not supported: " + d);
    }
    results = (r == 'V') ? 0 : 1;
}

}

void CodeBuilder::emit1(uint32_t value) {
    _code.push_back(static_cast<uint8_t>(value));
}

void CodeBuilder::emit2(uint32_t value) {
    emit1(value >> 8);
    emit1(value);
}

void CodeBuilder::changeStack(int needed, int delta) {
    if (_depth < needed) {
        throw std::logic_error("CodeBuilder: not enough values on the stack for the instruction");
    }
    _depth += delta;
    if (_depth > _maxDepth) {
        _maxDepth = _depth;
    }
}

void CodeBuilder::stopFlow() {
    _reachable = false;
    _depth = 0;
}

const PoolEntry& CodeBuilder::entry(uint16_t index) const {
    if (index == 0 || index > _pool.size()) {
        throw std::logic_error("CodeBuilder: wrong constant pool number");
    }
    return _pool.entries()[index - 1];
}

std::string CodeBuilder::descriptorOf(uint16_t memberRef) const {
    const PoolEntry& member = entry(memberRef);
    if (member.tag != PoolEntry::Fieldref && member.tag != PoolEntry::Methodref) {
        throw std::logic_error("CodeBuilder: the constant is not a field or a method");
    }
    const PoolEntry& nameAndType = entry(member.b);
    return entry(nameAndType.b).text;
}

void CodeBuilder::pushNull() {
    op(Op::AconstNull);
}

void CodeBuilder::pushConstant(uint16_t index) {
    if (!_reachable) {
        return;
    }
    changeStack(0, +1);
    if (index <= 255) {
        emit1(0x12);
        emit1(index);
    } else {
        emit1(0x13);
        emit2(index);
    }
}

void CodeBuilder::pushInt(int32_t value) {
    if (!_reachable) {
        return;
    }
    if (value >= -1 && value <= 5) {
        op(static_cast<Op>(static_cast<int>(Op::Iconst0) + value));
    } else if (value >= -128 && value <= 127) {
        changeStack(0, +1);
        emit1(0x10);
        emit1(static_cast<uint32_t>(value));
    } else if (value >= -32768 && value <= 32767) {
        changeStack(0, +1);
        emit1(0x11);
        emit2(static_cast<uint32_t>(value));
    } else {
        pushConstant(_pool.integerConst(value));
    }
}

void CodeBuilder::pushFloat(float value) {
    if (!_reachable) {
        return;
    }
    uint32_t bits;
    std::memcpy(&bits, &value, sizeof(bits));
    if (bits == 0) {
        op(Op::Fconst0);
    } else if (value == 1.0f) {
        op(Op::Fconst1);
    } else if (value == 2.0f) {
        op(Op::Fconst2);
    } else {
        pushConstant(_pool.floatConst(value));
    }
}

void CodeBuilder::pushString(const std::string& text) {
    if (!_reachable) {
        return;
    }
    pushConstant(_pool.stringConst(text));
}

void CodeBuilder::load(Kind kind, int slot) {
    if (!_reachable) {
        return;
    }
    static const int longForm[] = { 0x15, 0x17, 0x19 };
    static const int shortForm[] = { 0x1A, 0x22, 0x2A };
    int k = static_cast<int>(kind);
    changeStack(0, +1);
    if (slot <= 3) {
        emit1(shortForm[k] + slot);
    } else if (slot <= 255) {
        emit1(longForm[k]);
        emit1(slot);
    } else {
        emit1(0xC4);
        emit1(longForm[k]);
        emit2(slot);
    }
}

void CodeBuilder::store(Kind kind, int slot) {
    if (!_reachable) {
        return;
    }
    static const int longForm[] = { 0x36, 0x38, 0x3A };
    static const int shortForm[] = { 0x3B, 0x43, 0x4B };
    int k = static_cast<int>(kind);
    changeStack(1, -1);
    if (slot <= 3) {
        emit1(shortForm[k] + slot);
    } else if (slot <= 255) {
        emit1(longForm[k]);
        emit1(slot);
    } else {
        emit1(0xC4);
        emit1(longForm[k]);
        emit2(slot);
    }
}

void CodeBuilder::op(Op instruction) {
    if (!_reachable) {
        return;
    }
    Effect effect = simpleEffect(instruction);
    changeStack(effect.needed, effect.delta);
    emit1(static_cast<uint32_t>(instruction));
    if (isReturn(instruction)) {
        stopFlow();
    }
}

Label CodeBuilder::newLabel() {
    _labels.emplace_back();
    Label label;
    label.id = static_cast<int>(_labels.size()) - 1;
    return label;
}

void CodeBuilder::place(Label label) {
    LabelInfo& info = _labels.at(label.id);
    if (info.position >= 0) {
        throw std::logic_error("CodeBuilder: the label is placed twice");
    }
    info.position = static_cast<int>(_code.size());
    if (_reachable) {
        if (info.depth >= 0 && info.depth != _depth) {
            throw std::logic_error("CodeBuilder: different stack depth at the jump and at the label");
        }
        info.depth = _depth;
    } else if (info.depth >= 0) {
        _reachable = true;
        _depth = info.depth;
    } else {
        info.deadPlace = true;
    }
}

void CodeBuilder::jump(Op instruction, Label target) {
    int pops = jumpPops(instruction);
    if (pops < 0) {
        throw std::logic_error("CodeBuilder::jump: this instruction is not a jump");
    }
    if (!_reachable) {
        return;
    }
    LabelInfo& info = _labels.at(target.id);
    if (info.deadPlace) {
        throw std::logic_error("CodeBuilder: jump to a label that was placed in unreachable code");
    }
    changeStack(pops, -pops);
    if (info.depth >= 0 && info.depth != _depth) {
        throw std::logic_error("CodeBuilder: different stack depth at the jump and at the label");
    }
    info.depth = _depth;
    _fixups.push_back({ static_cast<int>(_code.size()), target.id });
    emit1(static_cast<uint32_t>(instruction));
    emit2(0);
    if (instruction == Op::Goto) {
        stopFlow();
    }
}

void CodeBuilder::invoke(Op instruction, uint16_t methodRef) {
    if (instruction != Op::Invokestatic && instruction != Op::Invokevirtual && instruction != Op::Invokespecial) {
        throw std::logic_error("CodeBuilder::invoke: this instruction is not a call");
    }
    if (!_reachable) {
        return;
    }
    if (entry(methodRef).tag != PoolEntry::Methodref) {
        throw std::logic_error("CodeBuilder::invoke: the constant is not a method");
    }
    int args, results;
    parseMethodDescriptor(descriptorOf(methodRef), args, results);
    int takes = args + (instruction == Op::Invokestatic ? 0 : 1);
    changeStack(takes, -takes + results);
    emit1(static_cast<uint32_t>(instruction));
    emit2(methodRef);
}

void CodeBuilder::field(Op instruction, uint16_t fieldRef) {
    Effect effect;
    switch (instruction) {
        case Op::Getstatic: effect = { 0, +1 }; break;
        case Op::Putstatic: effect = { 1, -1 }; break;
        case Op::Getfield:  effect = { 1, 0 }; break;
        case Op::Putfield:  effect = { 2, -2 }; break;
        default:
            throw std::logic_error("CodeBuilder::field: this instruction is not a field access");
    }
    if (!_reachable) {
        return;
    }
    if (entry(fieldRef).tag != PoolEntry::Fieldref) {
        throw std::logic_error("CodeBuilder::field: the constant is not a field");
    }
    char type = descriptorOf(fieldRef)[0];
    if (type == 'J' || type == 'D') {
        throw std::logic_error("Long and Double are not supported");
    }
    changeStack(effect.needed, effect.delta);
    emit1(static_cast<uint32_t>(instruction));
    emit2(fieldRef);
}

void CodeBuilder::typeOp(Op instruction, uint16_t classRef) {
    Effect effect;
    switch (instruction) {
        case Op::New:        effect = { 0, +1 }; break;
        case Op::Checkcast:
        case Op::Instanceof:
        case Op::Anewarray:  effect = { 1, 0 }; break;
        default:
            throw std::logic_error("CodeBuilder::typeOp: this instruction does not take a class");
    }
    if (!_reachable) {
        return;
    }
    if (entry(classRef).tag != PoolEntry::Class) {
        throw std::logic_error("CodeBuilder::typeOp: the constant is not a class");
    }
    changeStack(effect.needed, effect.delta);
    emit1(static_cast<uint32_t>(instruction));
    emit2(classRef);
}

void CodeBuilder::newArray(ArrayElem element) {
    if (!_reachable) {
        return;
    }
    changeStack(1, 0);
    emit1(0xBC);
    emit1(static_cast<uint32_t>(element));
}

void CodeBuilder::multiNewArray(uint16_t arrayClassRef, int dimensions) {
    if (!_reachable) {
        return;
    }
    if (dimensions < 1 || dimensions > 255 || entry(arrayClassRef).tag != PoolEntry::Class) {
        throw std::logic_error("CodeBuilder::multiNewArray: wrong arguments");
    }
    changeStack(dimensions, -dimensions + 1);
    emit1(0xC5);
    emit2(arrayClassRef);
    emit1(dimensions);
}

std::vector<uint8_t> CodeBuilder::finish() {
    if (_reachable) {
        throw std::logic_error("CodeBuilder: the code can run off the end of the method (a return is missing)");
    }
    for (const Fixup& f : _fixups) {
        const LabelInfo& info = _labels[f.label];
        if (info.position < 0) {
            throw std::logic_error("CodeBuilder: a jump leads to a label that was never placed");
        }
        int distance = info.position - f.instructionPos;
        if (distance < -32768 || distance > 32767) {
            throw std::runtime_error("Method is too large: a jump is longer than 32767 bytes");
        }
        _code[f.instructionPos + 1] = static_cast<uint8_t>(distance >> 8);
        _code[f.instructionPos + 2] = static_cast<uint8_t>(distance);
    }
    return _code;
}

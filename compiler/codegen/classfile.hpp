#pragma once
#include <cstdint>
#include <string>
#include <vector>
#include "compiler/semantic/constant_pool.hpp"

namespace Acc {
    constexpr uint16_t Public = 0x0001;
    constexpr uint16_t Private = 0x0002;
    constexpr uint16_t Protected = 0x0004;
    constexpr uint16_t Static = 0x0008;
    constexpr uint16_t Final = 0x0010;
    constexpr uint16_t Super = 0x0020;
}

constexpr uint16_t CLASS_FILE_MAJOR_VERSION = 49;

struct FieldInfo {
    uint16_t access = 0;
    std::string name;
    std::string descriptor;
};

struct MethodInfo {
    uint16_t access = 0;
    std::string name;
    std::string descriptor;
    uint16_t maxStack = 0;
    uint16_t maxLocals = 0;
    std::vector<uint8_t> code;
};

class ClassFileWriter {
public:
    ClassFileWriter(ConstantPool& pool, const std::string& thisName, const std::string& superName) : _pool(pool), _thisName(thisName), _superName(superName) {}

    void setAccess(uint16_t flags) { _access = flags; }
    void addField(const FieldInfo& field) { _fields.push_back(field); }
    void addMethod(const MethodInfo& method) { _methods.push_back(method); }

    std::vector<uint8_t> build();

private:
    void u1(uint32_t v);
    void u2(uint32_t v);
    void u4(uint32_t v);
    void writePool();

    ConstantPool& _pool;
    std::string _thisName;
    std::string _superName;
    uint16_t _access = Acc::Public | Acc::Super;
    std::vector<FieldInfo> _fields;
    std::vector<MethodInfo> _methods;

    std::vector<uint8_t> _out;
};

#include "compiler/semantic/constant_pool.hpp"
#include <cstring>

uint16_t ConstantPool::add(const std::string& key, const PoolEntry& entry) {
    auto it = _index.find(key);
    if (it != _index.end()) {
        return it->second;
    }
    _entries.push_back(entry);
    uint16_t number = static_cast<uint16_t>(_entries.size());
    _index[key] = number;
    return number;
}

uint16_t ConstantPool::utf8(const std::string& text) {
    PoolEntry e;
    e.tag = PoolEntry::Utf8;
    e.text = text;
    return add("U:" + text, e);
}

uint16_t ConstantPool::integerConst(int32_t value) {
    PoolEntry e;
    e.tag = PoolEntry::Integer;
    e.intValue = value;
    return add("I:" + std::to_string(value), e);
}

uint16_t ConstantPool::floatConst(float value) {
    uint32_t bits;
    std::memcpy(&bits, &value, sizeof(bits));
    PoolEntry e;
    e.tag = PoolEntry::Float;
    e.floatValue = value;
    return add("F:" + std::to_string(bits), e);
}

uint16_t ConstantPool::stringConst(const std::string& text) {
    PoolEntry e;
    e.tag = PoolEntry::String;
    e.a = utf8(text);
    return add("S:" + text, e);
}

uint16_t ConstantPool::classRef(const std::string& jvmName) {
    PoolEntry e;
    e.tag = PoolEntry::Class;
    e.a = utf8(jvmName);
    return add("C:" + jvmName, e);
}

uint16_t ConstantPool::nameAndType(const std::string& name, const std::string& descriptor) {
    PoolEntry e;
    e.tag = PoolEntry::NameAndType;
    e.a = utf8(name);
    e.b = utf8(descriptor);
    return add("N:" + name + ":" + descriptor, e);
}

uint16_t ConstantPool::fieldRef(const std::string& owner, const std::string& name, const std::string& descriptor) {
    PoolEntry e;
    e.tag = PoolEntry::Fieldref;
    e.a = classRef(owner);
    e.b = nameAndType(name, descriptor);
    return add("FR:" + owner + "." + name + ":" + descriptor, e);
}

uint16_t ConstantPool::methodRef(const std::string& owner, const std::string& name, const std::string& descriptor) {
    PoolEntry e;
    e.tag = PoolEntry::Methodref;
    e.a = classRef(owner);
    e.b = nameAndType(name, descriptor);
    return add("MR:" + owner + "." + name + descriptor, e);
}

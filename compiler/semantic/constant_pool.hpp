#pragma once
#include <cstdint>
#include <map>
#include <string>
#include <vector>

struct PoolEntry {
    enum Tag : uint8_t {
        Utf8 = 1, Integer = 3, Float = 4, Class = 7, String = 8,
        Fieldref = 9, Methodref = 10, NameAndType = 12
    };
    Tag tag;
    std::string text;
    int32_t intValue = 0;
    float floatValue = 0;
    uint16_t a = 0;
    uint16_t b = 0;
};

class ConstantPool {
public:
    uint16_t utf8(const std::string& text);
    uint16_t integerConst(int32_t value);
    uint16_t floatConst(float value);
    uint16_t stringConst(const std::string& text);
    uint16_t classRef(const std::string& jvmName);
    uint16_t nameAndType(const std::string& name, const std::string& descriptor);
    uint16_t fieldRef(const std::string& owner, const std::string& name, const std::string& descriptor);
    uint16_t methodRef(const std::string& owner, const std::string& name, const std::string& descriptor);

    const std::vector<PoolEntry>& entries() const { return _entries; }
    size_t size() const { return _entries.size(); }

private:
    uint16_t add(const std::string& key, const PoolEntry& entry);

    std::vector<PoolEntry> _entries;
    std::map<std::string, uint16_t> _index;
};

#include "compiler/codegen/classfile.hpp"
#include <cstring>
#include <stdexcept>

static std::string toModifiedUtf8(const std::string& s) {
    std::string r;
    size_t i = 0;
    while (i < s.size()) {
        unsigned char b = static_cast<unsigned char>(s[i]);
        if (b == 0) {
            r += static_cast<char>(0xC0);
            r += static_cast<char>(0x80);
            ++i;
        } else if (b >= 0xF0 && i + 3 < s.size()) {
            uint32_t cp = ((b & 0x07) << 18)
                | ((static_cast<unsigned char>(s[i + 1]) & 0x3F) << 12)
                | ((static_cast<unsigned char>(s[i + 2]) & 0x3F) << 6)
                | (static_cast<unsigned char>(s[i + 3]) & 0x3F);
            cp -= 0x10000;
            uint32_t parts[2] = { 0xD800 + (cp >> 10), 0xDC00 + (cp & 0x3FF) };
            for (uint32_t u : parts) {
                r += static_cast<char>(0xE0 | (u >> 12));
                r += static_cast<char>(0x80 | ((u >> 6) & 0x3F));
                r += static_cast<char>(0x80 | (u & 0x3F));
            }
            i += 4;
        } else {
            r += s[i];
            ++i;
        }
    }
    return r;
}

void ClassFileWriter::u1(uint32_t v) {
    _out.push_back(static_cast<uint8_t>(v));
}

void ClassFileWriter::u2(uint32_t v) {
    u1(v >> 8);
    u1(v);
}

void ClassFileWriter::u4(uint32_t v) {
    u2(v >> 16);
    u2(v);
}

void ClassFileWriter::writePool() {
    u2(static_cast<uint32_t>(_pool.size() + 1));
    for (const PoolEntry& e : _pool.entries()) {
        u1(e.tag);
        switch (e.tag) {
            case PoolEntry::Utf8: {
                std::string text = toModifiedUtf8(e.text);
                if (text.size() > 65535) {
                    throw std::runtime_error("String constant is too long");
                }
                u2(static_cast<uint32_t>(text.size()));
                for (char ch : text) {
                    u1(static_cast<unsigned char>(ch));
                }
                break;
            }
            case PoolEntry::Integer:
                u4(static_cast<uint32_t>(e.intValue));
                break;
            case PoolEntry::Float: {
                uint32_t bits;
                std::memcpy(&bits, &e.floatValue, sizeof(bits));
                u4(bits);
                break;
            }
            case PoolEntry::Class:
            case PoolEntry::String:
                u2(e.a);
                break;
            case PoolEntry::Fieldref:
            case PoolEntry::Methodref:
            case PoolEntry::NameAndType:
                u2(e.a);
                u2(e.b);
                break;
        }
    }
}

std::vector<uint8_t> ClassFileWriter::build() {
    _out.clear();

    // 1. Everything the class file mentions
    uint16_t thisIndex = _pool.classRef(_thisName);
    uint16_t superIndex = _pool.classRef(_superName);
    uint16_t codeName = _pool.utf8("Code");

    struct Names { uint16_t name; uint16_t descriptor; };
    std::vector<Names> fieldNames, methodNames;
    for (const FieldInfo& f : _fields) {
        fieldNames.push_back({ _pool.utf8(f.name), _pool.utf8(f.descriptor) });
    }
    for (const MethodInfo& m : _methods) {
        if (m.code.size() > 65535) {
            throw std::runtime_error("Method '" + m.name + "' is too large for the JVM (more than 65535 bytes of code)");
        }
        methodNames.push_back({ _pool.utf8(m.name), _pool.utf8(m.descriptor) });
    }
    if (_pool.size() > 65534) {
        throw std::runtime_error("Too many constants in class '" + _thisName + "'");
    }

    // 2. Header
    u4(0xCAFEBABE);               // magic number
    u2(0);                        // minor version
    u2(CLASS_FILE_MAJOR_VERSION); // major version

    // 3. Constant pool, class name, parent
    writePool();
    u2(_access);
    u2(thisIndex);
    u2(superIndex);
    u2(0); // interfaces

    // 4. Fields
    u2(static_cast<uint32_t>(_fields.size()));
    for (size_t i = 0; i < _fields.size(); ++i) {
        u2(_fields[i].access);
        u2(fieldNames[i].name);
        u2(fieldNames[i].descriptor);
        u2(0);
    }

    // 5. Methods
    u2(static_cast<uint32_t>(_methods.size()));
    for (size_t i = 0; i < _methods.size(); ++i) {
        const MethodInfo& m = _methods[i];
        u2(m.access);
        u2(methodNames[i].name);
        u2(methodNames[i].descriptor);
        u2(1); // one attribute: Code
        u2(codeName);
        u4(static_cast<uint32_t>(12 + m.code.size())); // length of the attribute: 12 bytes of fields + code
        u2(m.maxStack);
        u2(m.maxLocals);
        u4(static_cast<uint32_t>(m.code.size()));
        _out.insert(_out.end(), m.code.begin(), m.code.end());
        u2(0); // exception table
        u2(0); // attributes of Code
    }

    u2(0); // attributes of the class
    return _out;
}

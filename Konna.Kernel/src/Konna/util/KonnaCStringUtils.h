//
// Created by EgrZver on 26.11.2026.
//

#ifndef KONNA_KERNEL_KONNACSTRINGUTILS_H
#define KONNA_KERNEL_KONNACSTRINGUTILS_H
#include <cstring>
#include <Konna/type/KonnaPrimitiveTypes.h>

namespace Konna::CStringUtils {

    inline bool equals(const char* str1, const char* str2) {
        return strcmp(str1, str2) == 0;
    }

    inline bool endsWith(const char* str, const char* suffix) {
        if (!str || !suffix) {
            return false;
        }

        const ksize str_len = strlen(str);
        const ksize suffix_len = strlen(suffix);

        if (suffix_len > str_len) {
            return false;
        }

        return strcmp(str + (str_len - suffix_len), suffix) == 0;
    }

}

#endif //KONNA_KERNEL_KONNACSTRINGUTILS_H

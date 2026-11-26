//
// Created by EgrZver on 26.11.2026.
//

#ifndef KONNA_KERNEL_KONNANATIVEUTILS_H
#define KONNA_KERNEL_KONNANATIVEUTILS_H

#include <Konna/type/KonnaPrimitiveTypes.h>

#ifdef _WIN32
    #include <Windows.h>
    #include <string>
    #define _AsString(s) L ## s
    #define _AsChar(c) L ## c
    #define _DirSeparator L'\\'
    using KPlatformString = std::wstring;
#else
    #include <dlfcn.h>
    #define _AsString(s) s
    #define _AsChar(c) c
    #define _DirSeparator '/'
    using KPlatformString = std::string;
#endif

namespace Konna::NativeUtils {

    using KSharedLibrary = void*;
    using KAnyLibraryFunction = void*;

    inline KSharedLibrary loadLibrary(const KString& path) {
        #ifdef _WIN32
            const KWideString widePath(path.begin(), path.end());
            return LoadLibraryW(widePath.c_str());
        #else
            return dlopen(path, RTLD_LAZY | RTLD_LOCAL);
        #endif
    }

    inline KAnyLibraryFunction getExport(const KSharedLibrary lib, const KString& name) {
        #ifdef _WIN32
            return reinterpret_cast<void*>(
                GetProcAddress(static_cast<HMODULE>(lib), name.c_str())
            );
        #else
            return dlsym(h, name);
        #endif
    }

}

#endif //KONNA_KERNEL_KONNANATIVEUTILS_H

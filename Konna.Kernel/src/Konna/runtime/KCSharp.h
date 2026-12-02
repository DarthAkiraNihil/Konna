/*
* Copyright 2025-present the original author or authors.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *      https://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

#ifndef KONNA_KERNEL_KCSHARP_H
#define KONNA_KERNEL_KCSHARP_H

#include <coreclr_delegates.h>
#include <Konna/KonnaExport.h>
#include <Konna/type/KonnaPrimitiveTypes.h>

namespace Konna::Kernel::Runtime {

    struct KCSharp final {

        public:

            using LoadFunction = bool(*)(const char_t* configPath);
            using CloseFunction = void(*)();

            using LoadAssemblyAndFunctionFunction = ki32(*)(
                const char_t *assemblyPath,
                const char_t *typeName,
                const char_t *methodMethodName,
                const char_t *delegateTypeName,
                void *reserved,
                void **delegate
            );

            LoadFunction load;// = nullptr;
            CloseFunction close;// = nullptr;
            LoadAssemblyAndFunctionFunction loadAssemblyAndFunction;// = nullptr;

            KONNA_KERNEL_API static KCSharp get();



    };

    extern "C" {
        KCSharp KonnaKernel_Runtime_getCSharp();
    }

}

#endif //KONNA_KERNEL_KCSHARP_H

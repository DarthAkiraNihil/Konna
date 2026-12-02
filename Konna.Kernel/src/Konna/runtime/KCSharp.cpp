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

#include "KCSharp.h"

#include <coreclr_delegates.h>
#include <vector>

#include <Konna/runtime/KHostFxr.h>
#include <Konna/type/KonnaPrimitiveTypes.h>

namespace Konna::Kernel::Runtime {

    namespace {
        class KCSharpInternal final {
            private:
                KHostFxr::Handle hostFxrCtx;
                KHostFxr hostFxr;
                KCSharp::LoadAssemblyAndFunctionFunction loadAssemblyAndFunction;

            public:
                explicit KCSharpInternal(const KHostFxr& hostFxr) {
                    this->hostFxrCtx = nullptr;
                    this->loadAssemblyAndFunction = nullptr;
                    this->hostFxr = hostFxr;
                }

                bool load(const char_t* configPath) {
                    ki32 result;
                    #ifdef _WIN32
                        //const KWideString wideConfigPath(configPath.begin(), configPath.end());
                        // result = this->hostFxr.init(wideConfigPath.c_str(), nullptr, &this->hostFxrCtx);
                        result = this->hostFxr.init(configPath, nullptr, &this->hostFxrCtx);
                    #else
                        result = this->hostFxr.init(configPath.c_str(), nullptr, &this->hostFxrCtx);
                    #endif

                    if (result != 0 || this->hostFxrCtx == nullptr) {
                        return false;
                    }

                    result = this->hostFxr.getDelegate(
                        this->hostFxrCtx,
                        hdt_load_assembly_and_get_function_pointer,
                        reinterpret_cast<void**>(&this->loadAssemblyAndFunction)
                    );

                    return result == 0 && this->loadAssemblyAndFunction != nullptr;
                }

                void close() const {
                    this->hostFxr.close(this->hostFxrCtx);
                }

                ki32 loadAssemblyAndGetFunction(
                    const char_t *assemblyPath,
                    const char_t *typeName,
                    const char_t *methodName,
                    const char_t *delegateTypeName,
                    void *reserved,
                    void **delegate
                ) {
                    #ifdef _WIN32
                        const KWideString wideAssemblyPath(assemblyPath);
                        return this->loadAssemblyAndFunction(
                            wideAssemblyPath.c_str(),
                            typeName,
                            methodName,
                            UNMANAGEDCALLERSONLY_METHOD,
                            reserved,
                            delegate
                        );
                    #else
                        return this->loadAssemblyAndFunction(
                            assemblyPath.c_str(),
                            typeName,
                            methodName,
                            UNMANAGEDCALLERSONLY_METHOD,
                            reserved,
                            delegate
                        );
                    #endif
                }
        };
    }

    KCSharp KCSharp::get() {
        static KCSharpInternal cSharpInternal(KHostFxr::get());
        static KCSharp cSharp = []() {
            KCSharp cs;

            cs.load = [](const char_t* configPath) {
                return cSharpInternal.load(configPath);
            };
            cs.close = []() {
                cSharpInternal.close();
            };
            cs.loadAssemblyAndFunction = [](
                const char_t *assemblyPath,
                const char_t *typeName,
                const char_t *methodName,
                const char_t *delegateTypeName,
                void *reserved,
                void **delegate
            ) {
                return cSharpInternal.loadAssemblyAndGetFunction(assemblyPath, typeName, methodName, delegateTypeName, reserved, delegate);
            };

            return cs;
        }();

        return cSharp;
    }

    KCSharp KonnaKernel_Runtime_getCSharp() {
        return KCSharp::get();
    }

}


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

#include <Konna/runtime/KArgv.h>
#include <Konna/runtime/KCSharp.h>
#include <Konna/type/KonnaPrimitiveTypes.h>
#include <Konna/util/KonnaCStringUtils.h>
#include <iostream>

namespace Konna::Konnax {

    #ifdef WIN32
        constexpr const Kernel::Runtime::KPlatformChar* KONNAX_RUNTIME_CONFIG = L"Konnax.runtimeconfig.json";
        constexpr const Kernel::Runtime::KPlatformChar* KONNAX_KONNA_CORE_ASSEMBLY = L"Konna.Core.dll";
        constexpr const Kernel::Runtime::KPlatformChar* KONNAX_KONNA_CORE_BOOTSTRAP_TYPE = L"Konna.Core.KBootstrap, Konna.Core";
        constexpr const Kernel::Runtime::KPlatformChar* KONNAX_KONNA_CORE_GAME_ENTRYPOINT = L"Launch";
    #else
        constexpr const Kernel::Runtime::KPlatformChar* KONNAX_RUNTIME_CONFIG = "Konnax.runtimeconfig.json";
        constexpr const Kernel::Runtime::KPlatformChar* KONNAX_KONNA_CORE_ASSEMBLY = "Konna.Core.dll";
        constexpr const Kernel::Runtime::KPlatformChar* KONNAX_KONNA_CORE_BOOTSTRAP_TYPE = "Konna.Core.KBootstrap, Konna.Core";
        constexpr const Kernel::Runtime::KPlatformChar* KONNAX_KONNA_CORE_GAME_ENTRYPOINT = "Launch";
    #endif

    using KGameEntrypoint = ki32(CORECLR_DELEGATE_CALLTYPE*)(const Kernel::Runtime::KArgv* args, ksize argsSize);

    namespace {
        class Konnax final {

            private:
                enum class BaseArgsValidationStatus : ku8 {
                    OkStartGame,
                    OkStartPureEditor,
                    OkStartGameEditor,
                    ErrorNoGame,
                };

                static BaseArgsValidationStatus baseValidateArgs(const ku32 argc, char* argv[]) {
                    if (argc == 1) {
                        return BaseArgsValidationStatus::ErrorNoGame;
                    }

                    if (!CStringUtils::equals(argv[1], "editor")) {
                        return BaseArgsValidationStatus::OkStartGame;
                    }

                    return argc > 2 ? BaseArgsValidationStatus::OkStartGameEditor
                                    : BaseArgsValidationStatus::OkStartPureEditor;
                }

            public:
                static int run(const ku32 argc, char* argv[]) {
                    const BaseArgsValidationStatus validationStatus = Konnax::baseValidateArgs(argc, argv);
                    if (validationStatus == BaseArgsValidationStatus::ErrorNoGame) {
                        std::cout << "Konna fatal error: no game specified";
                        return 1;
                    }

                    const Kernel::Runtime::KCSharp cSharp = Kernel::Runtime::KCSharp::get();
                    if (const bool configReadOk = cSharp.load(KONNAX_RUNTIME_CONFIG); !configReadOk) {
                        std::cout << "Konna fatal error: could not load runtime config" << std::endl;
                        return 2;
                    }

                    switch (validationStatus) {
                        case BaseArgsValidationStatus::OkStartGame: {
                            KGameEntrypoint entrypoint = nullptr;

                            const bool entrypointGetFail = cSharp.loadAssemblyAndGetFunctionPointer(
                                KONNAX_KONNA_CORE_ASSEMBLY,
                                KONNAX_KONNA_CORE_BOOTSTRAP_TYPE,
                                KONNAX_KONNA_CORE_GAME_ENTRYPOINT,
                                UNMANAGEDCALLERSONLY_METHOD,
                                nullptr,
                                reinterpret_cast<void**>(&entrypoint)
                            );

                            if (entrypointGetFail) {
                                std::cout << "Konna fatal error: could not load entrypoint" << std::endl;
                                cSharp.close();
                                return 4;
                            }

                            const Kernel::Runtime::KArgv packedArgv = {argc, argv};
                            const ki32 statusCode = entrypoint(&packedArgv, sizeof(Kernel::Runtime::KArgv));
                            cSharp.close();

                            return statusCode;
                        }
                        case BaseArgsValidationStatus::OkStartPureEditor:
                        case BaseArgsValidationStatus::OkStartGameEditor: {
                            std::cout << "Not implemented yet";
                            return 0;
                        }
                        default: {
                            // yeah, it's empty because what should I put here?
                        }
                    }

                    std::cout << "How the hell have you got here?" << std::endl;
                    return 0xDEADBEEF;
                }
        };
    } // namespace
} // namespace Konna::Konnax

int main(const int argc, char* argv[]) {
    return Konna::Konnax::Konnax::run(argc, argv);
}

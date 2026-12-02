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

#include "KAppManifest.h"

namespace Konna::Konnax {

    static auto toHostFxrStr(const char* arg) {
        #ifdef WIN32
            return std::filesystem::path(arg);
        #else
            struct View {
                    const char* p;
                    const char* c_str() const noexcept {
                        return p;
                    }
            };
            return View{arg};
        #endif
    }

    #ifdef WIN32
        constexpr const Kernel::Runtime::KPlatformChar* KONNAX_RUNTIME_CONFIG = L"Konnax.runtimeconfig.json";
        constexpr const Kernel::Runtime::KPlatformChar* KONNAX_APP_MANIFEST = L"manifest.kmf";
    #else
        constexpr const Kernel::Runtime::KPlatformChar* KONNAX_RUNTIME_CONFIG = "Konnax.runtimeconfig.json";
        constexpr const Kernel::Runtime::KPlatformChar* KONNAX_APP_MANIFEST = "manifest.kmf";
    #endif

    //using KGameEntrypoint = void(CORECLR_DELEGATE_CALLTYPE*)(Kernel::Runtime::KArgv args);
    using KGameEntrypoint = void(CORECLR_DELEGATE_CALLTYPE*)(int, int);

    namespace {
        class Konnax final {

            private:
                enum class BaseArgsValidationStatus : ku8 {
                    OkStartGame,
                    OkStartPureEditor,
                    OkStartGameEditor,
                    ErrorNoGame,
                };

                BaseArgsValidationStatus baseValidateArgs(const ku32 argc, char* argv[]) const {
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
                int run(const ku32 argc, char* argv[]) const {
                    const BaseArgsValidationStatus validationStatus = this->baseValidateArgs(argc, argv);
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
                            const KResult<KAppManifest> manifestResult = KAppManifest::load(KONNAX_APP_MANIFEST);
                            if (!manifestResult.ok) {
                                std::cout << "Konna fatal error: malformed app manifest" << std::endl;
                                return 3;
                            }

                            const KAppManifest manifest = manifestResult.value;
                            KGameEntrypoint entrypoint = nullptr;

                            const bool entrypointGetFail = cSharp.loadAssemblyAndGetFunctionPointer(
                                toHostFxrStr(argv[1]).c_str(),
                                manifest.appClass.c_str(),
                                manifest.entrypoint.c_str(),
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
                            //entrypoint(packedArgv);
                            entrypoint(1, 2);
                            cSharp.close();
                            return 0;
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
    constexpr Konna::Konnax::Konnax player{};
    return player.run(static_cast<Konna::ku32>(argc), argv);
}

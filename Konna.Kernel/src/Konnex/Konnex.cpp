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

#include <iostream>
#include <Konna/runtime/KCSharp.h>
#include <Konna/type/KonnaPrimitiveTypes.h>
#include <Konna/util/KonnaCStringUtils.h>

namespace Konna {

    class Konnex final {

        public:
            int run(const ku32 argc, char* argv[]) const {
                switch (BaseArgsValidationStatus validationStatus = this->baseValidateArgs(argc, argv)) {
                    case BaseArgsValidationStatus::OkStartGame: {
                        typedef int (CORECLR_DELEGATE_CALLTYPE *add_fn)(int a, int b);
                        add_fn csharp_add = nullptr;
                        Kernel::Runtime::KCSharp cs = Kernel::Runtime::KCSharp::get();
                        std::cout << "RDCONF" << std::endl;
                        bool ok = cs.load(L"Konnex.runtimeconfig.json");
                        if (!ok) {
                            std::cout << "FUCK" << std::endl;
                            return 1;
                        }
                        std::cout << "LOAAF" << std::endl;
                        cs.loadAssemblyAndFunction(L"Konna.Core.dll", L"Konna.Core.KSandbox, Konna.Core",
                             L"Add", UNMANAGEDCALLERSONLY_METHOD, nullptr, (void**)&csharp_add);
                        csharp_add(1, 2);
                        cs.close();
                    }
                    case BaseArgsValidationStatus::OkStartPureEditor: {

                    }
                    case BaseArgsValidationStatus::OkStartGameEditor: {
                        return 0;
                    }
                    case BaseArgsValidationStatus::ErrorNoGame: {
                        std::cout << "Konna fatal error: no game specified";
                        return 1;
                    }
                }

                return 0;
            }
        private:
            enum class BaseArgsValidationStatus: ku8 {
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

                return argc > 2
                    ? BaseArgsValidationStatus::OkStartGameEditor
                    : BaseArgsValidationStatus::OkStartPureEditor;
            }

    };

}

int main(const int argc, char* argv[]) {
    Konna::Konnex player{};
    return player.run(static_cast<Konna::ku32>(argc), argv);
}

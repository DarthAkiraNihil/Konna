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

#ifndef KONNAX_KAPPMANIFEST_H
#define KONNAX_KAPPMANIFEST_H

#include <Konna/runtime/KHostFxr.h>
#include <Konna/type/KResult.h>
#include <fstream>
#include <string>

namespace Konna::Konnax {

    #ifdef WIN32

    struct KAppManifest {
        std::wstring appClass;
        std::wstring entrypoint;

        static KResult<KAppManifest> load(const Kernel::Runtime::KPlatformChar* filename) {

            std::wifstream fin(filename);
            if (!fin.is_open() || fin.eof()) {
                fin.close();
                return KResult<KAppManifest>::notOk();
            }

            KAppManifest manifest;
            std::getline(fin, manifest.appClass);

            if (fin.eof()) {
                fin.close();
                return KResult<KAppManifest>::notOk();
            }

            std::getline(fin, manifest.entrypoint);
            fin.close();
            return KResult<KAppManifest>::allIsOk(manifest);

        }
    };

    #else

    struct KAppManifest {
        std::string appClass;
        std::string entrypoint;

        static KResult<KAppManifest> load(const Kernel::Runtime::KPlatformChar* filename) {

            std::ifstream fin(filename);
            if (!fin.is_open() || fin.eof()) {
                fin.close();
                return KResult<KAppManifest>::notOk();
            }

            KAppManifest manifest;
            std::getline(fin, manifest.appClass);

            if (!fin.eof()) {
                fin.close();
                return KResult<KAppManifest>::notOk();
            }

            std::getline(fin, manifest.entrypoint);
            fin.close();
            return KResult<KAppManifest>::allIsOk(manifest);

        }
    };

    #endif
}

#endif //KONNAX_KAPPMANIFEST_H

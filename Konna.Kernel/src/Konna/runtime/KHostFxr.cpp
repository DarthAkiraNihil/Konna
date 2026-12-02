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

#define _WCHAR_T_DEFINED
#include <nethost.h>
#include <vector>

#include "KHostFxr.h"

#include <Konna/type/KonnaPrimitiveTypes.h>
#include <Konna/util/KonnaNativeUtils.h>

namespace Konna::Kernel::Runtime {

    namespace {

        constexpr ku32 KONNA_HOST_API_BUFFER_TO_SMALL = 0x80008098;

        KHostFxr createHostFxr() {
            KHostFxr hostFxr{};

            ksize pathBufferSize = 0;
            ku32 rc = get_hostfxr_path(nullptr, &pathBufferSize, nullptr);

            if (rc != KONNA_HOST_API_BUFFER_TO_SMALL || pathBufferSize == 0) {
                return hostFxr;
            };

            std::vector<char_t> pathBuffer(pathBufferSize); // TODO: should we use our lists here?
            rc = get_hostfxr_path(pathBuffer.data(), &pathBufferSize, nullptr);
            if (rc != 0) {
                return hostFxr;
            }

            const KString path(pathBuffer.begin(), pathBuffer.end());
            void* lib = NativeUtils::loadLibrary(path);
            if (!lib) {
                return {};
            }

            hostFxr.init = reinterpret_cast<hostfxr_initialize_for_runtime_config_fn>(
                NativeUtils::getExport(lib, "hostfxr_initialize_for_runtime_config")
            );
            hostFxr.getDelegate = reinterpret_cast<hostfxr_get_runtime_delegate_fn>(
                NativeUtils::getExport(lib, "hostfxr_get_runtime_delegate")
            );
            hostFxr.close = reinterpret_cast<hostfxr_close_fn>(
                NativeUtils::getExport(lib, "hostfxr_close")
            );

            return hostFxr;
        }
    }

    KHostFxr KHostFxr::get() {
        static KHostFxr hostFxr = createHostFxr();
        return hostFxr;
    }

}

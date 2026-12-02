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

#ifndef KONNA_KERNEL_KHOSTFXR_H
#define KONNA_KERNEL_KHOSTFXR_H

#include <hostfxr.h>
#include <Konna/type/KonnaPrimitiveTypes.h>

namespace Konna::Kernel::Runtime {

    using KPlatformChar = char_t;

    struct KHostFxr final {

        using InitParameters = hostfxr_initialize_parameters;
        using Handle = hostfxr_handle;
        using DelegateType = hostfxr_delegate_type;

        using InitFunction = ki32(HOSTFXR_CALLTYPE *)(const KPlatformChar* runtime_config_path, const InitParameters* parameters, Handle* ctxHandle);
        using GetDelegateFunction = ki32(HOSTFXR_CALLTYPE *)(Handle ctxHandle, DelegateType delegateType, void** delegate);
        using CloseFunction = ki32(HOSTFXR_CALLTYPE *)(Handle ctxHandle);

        InitFunction init = nullptr;
        GetDelegateFunction getDelegate = nullptr;
        CloseFunction close = nullptr;

        static KHostFxr get();

        bool isLoaded() const {
            return this->init != nullptr && this->getDelegate != nullptr && this->close != nullptr;
        }

    };

}

#endif //KONNA_KERNEL_KHOSTFXR_H

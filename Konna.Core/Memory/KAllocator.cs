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

using System.Runtime.InteropServices;

namespace Konna.Core.Memory;

/// <summary>
///     A wrapper class over Konna.Kernel KAllocator API of exported functions.
///     For internal use only (maybe it will be closed by corresponding access modifier).
/// </summary>
/// <remarks>
///     Version: 0.7.0, Author: Darth Akira Nihil
/// </remarks>
public static partial class KAllocator { // todo: maybe internal

    /// <summary>
    ///     Allocates a native memory segment with specific alignment.
    /// </summary>
    /// <param name="size">Size of allocated segment</param>
    /// <param name="alignment">Segment alignment</param>
    /// <returns>Data of allocated memory segment</returns>
    public static KMemorySegment AllocateNative(nuint size, nuint alignment) {
        return KAllocator.KonnaKernel_Memory_allocate(size, alignment);
    }
    
    /// <summary>
    ///     Allocates a native memory segment with default alignment, provided by Konna.Kernel.
    /// </summary>
    /// <param name="size">Size of allocated segment</param>
    /// <returns>Data of allocated memory segment</returns>
    public static KMemorySegment AllocateNativeAligned(nuint size) {
        return KAllocator.KonnaKernel_Memory_allocateAligned(size);
    }
    
    /// <summary>
    ///     Frees a native memory segment that has been allocated by this class.
    /// </summary>
    /// <param name="segment">Segment to free</param>
    public static void FreeNative(KMemorySegment segment) {
        KAllocator.KonnaKernel_Memory_free(segment);
    }
    
    [LibraryImport("Konna.Kernel.shared")]
    private static partial KMemorySegment KonnaKernel_Memory_allocate(nuint size, nuint alignment);

    [LibraryImport("Konna.Kernel.shared")]
    private static partial KMemorySegment KonnaKernel_Memory_allocateAligned(nuint size);
    
    [LibraryImport("Konna.Kernel.shared")]
    private static partial void KonnaKernel_Memory_free(KMemorySegment segment);
    

}

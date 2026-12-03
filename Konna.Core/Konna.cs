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

using Konna.Core.Runtime;
using Konna.Core.Runtime.Cmdline;

namespace Konna.Core;

// ReSharper disable once InconsistentNaming
public static class Konna {
    
    // ReSharper disable once MemberCanBePrivate.Global
    public static readonly KVersion VERSION = new KVersion(0, 7, postfix: "dev");

    [UnmanagedCallersOnly]
    public static int Launch(nint nativeArgvPtr, nuint nativeArgvSize) {

        if (nativeArgvPtr == IntPtr.Zero || nativeArgvSize < (nuint) Marshal.SizeOf<KArgv>()) {
            Console.WriteLine("Konna fatal error: malformed argv");
            return -1;
        }
        
        var argv = Marshal.PtrToStructure<KArgv>(nativeArgvPtr);
        var managedArgs = new string[argv.Argc];

        for (var i = 0; i < argv.Argc; i++) {
            nint strPtr = Marshal.ReadIntPtr(argv.Argv, i * IntPtr.Size);
            
            managedArgs[i] = (
                    RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                ?   Marshal.PtrToStringUTF8(strPtr)
                :   Marshal.PtrToStringUni(strPtr)
            ) ?? string.Empty;
        }
        
        Console.WriteLine($"Welcome to Konna {Konna.VERSION}");
        Console.Write($"Received arguments: ");
        foreach (var arg in managedArgs) {
            Console.Write($"{arg}; ");
        }

        return 0;
    }
    
    private static KApp GetApp

}

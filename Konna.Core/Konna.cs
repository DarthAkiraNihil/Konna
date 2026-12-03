using System.Runtime.InteropServices;

using Konna.Core.Runtime;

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

}

namespace Konna.Core.Runtime;

internal struct KArgv {

    public uint Argc { get; }
    public nint Argv { get; }
    
    public KArgv(uint argc, nint argv) {
        this.Argc = argc;
        this.Argv = argv;
    }
    
}

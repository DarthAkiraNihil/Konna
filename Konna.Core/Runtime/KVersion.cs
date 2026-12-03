namespace Konna.Core.Runtime;

public readonly struct KVersion: IEquatable<KVersion>, IComparable<KVersion> {

    public int Major { get; }
    public int Minor { get; }
    public int Patch { get; }
    
    public string? Name { get; }
    public string? Postfix { get; }
    
    public string VersionString { get; }

    public KVersion(int major, int minor, int patch = 0, string? name = null, string? postfix = null) {
        this.Major = major;
        this.Minor = minor;
        this.Patch = patch;
        this.Name = name;
        this.Postfix = postfix;
        
        // p.s. this is supposed to prevent multiple string format allocations since we only do it at instantiation.
        // idk if it really works, but it is literally caching so it should.
        
        string v = this.Postfix == null ? $"{this.Major}.{this.Minor}.{this.Patch}" : $"{this.Major}.{this.Minor}.{this.Patch}-{this.Postfix}";
        this.VersionString = this.Name == null
            ? v
            : $"{v} \"{this.Name}\"";
    }

    public override string ToString() {
        return this.VersionString;
    }

    public bool Equals(KVersion other) {
        return this.Major == other.Major && this.Minor == other.Minor && this.Patch == other.Patch && this.Name == other.Name && this.Postfix == other.Postfix;
    }

    public override bool Equals(object? obj) {
        return obj is KVersion other && this.Equals(other);
    }

    public override int GetHashCode() {
        return HashCode.Combine(this.Major, this.Minor, this.Patch, this.Name, this.Postfix);
    }

    public int CompareTo(KVersion other) {
        int majorComparison = this.Major.CompareTo(other.Major);

        if (majorComparison != 0) {
            return majorComparison;
        }

        int minorComparison = this.Minor.CompareTo(other.Minor);

        if (minorComparison != 0) {
            return minorComparison;
        }

        return this.Patch.CompareTo(other.Patch);
    }

}

using System.Runtime.InteropServices;

namespace PSRemoteSub.MacOS.Tests;

public class NativeTests
{
    [MacFact]
    public void Version_IsOne() => Assert.Equal(1, Native.psrs_native_version());

    /// <summary>The shipped dylib must be a thin Mach-O for the architecture the process runs as (never a stale one from another RID).</summary>
    [MacFact]
    public void Dylib_Architecture_MatchesProcess()
    {
        var header = new byte[8];
        using (var fs = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "libPSRemoteSubMac.dylib")))
            fs.ReadExactly(header);

        Assert.Equal(0xFEEDFACFu, BitConverter.ToUInt32(header, 0)); // thin 64-bit Mach-O, little-endian
        uint expected = RuntimeInformation.ProcessArchitecture switch
        {
            Architecture.Arm64 => 0x0100000Cu,
            Architecture.X64 => 0x01000007u,
            var other => throw new InvalidOperationException($"unsupported architecture {other}"),
        };
        Assert.Equal(expected, BitConverter.ToUInt32(header, 4));
    }
}

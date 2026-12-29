using System;
using ChooseDealLocationsContinued;

static void Check(bool ok, string what)
{
    if (!ok) throw new Exception("FAILED: " + what);
}

for (int window = 0; window < 4; window++)
{
    Check(!DealCode.TryUnpack(window, out int plain, out _) && plain == window, "a normal accept message is left alone");

    for (int i = 0; i < 10000; i++)
    {
        string guid = Guid.NewGuid().ToString();
        int packed = DealCode.Pack(window, guid);
        Check(packed > 15, "a packed message is positive and never looks like a normal one");
        Check(DealCode.TryUnpack(packed, out int w, out int hash) && w == window && hash == DealCode.Hash(guid.ToUpperInvariant()), "round trip");
    }
}
Check(DealCode.Hash("a") == 0x0C29C8, "the hash is the same on every PC"); // FNV-1a("a") = 0xE40C292C, folded
Console.WriteLine("All checks passed.");

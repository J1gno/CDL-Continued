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

var english = Strings.For("en");
Check(Strings.For(null) == english && Strings.For("xx") == english, "unknown languages get English");
foreach (var code in new[] { "en", "de", "es", "fr", "it", "pt-BR", "ja", "zh-Hans" })
{
    var text = Strings.For(code);
    Check(code == "en" || text != english, code + " is translated");
    Check(string.Format(text.ChooseFor, "Jessi").Contains("Jessi") && string.Format(text.Deals, 7).Contains('7'), code + " keeps the name and number");
}
Console.WriteLine("All checks passed.");

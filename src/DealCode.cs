namespace ChooseDealLocationsContinued
{
    /// <summary>
    /// Packs a chosen location into the deal-window number the game already sends to the host.
    /// Bits 0-3: the game's own window (0-3). Bits 4-27: location hash, never 0.
    /// </summary>
    internal static class DealCode
    {
        internal static int Hash(string guid)
        {
            uint hash = 2166136261; // FNV-1a: string.GetHashCode differs between players
            foreach (char c in guid.ToLowerInvariant())
                hash = (hash ^ c) * 16777619;
            int folded = (int)((hash >> 24) ^ (hash & 0xFFFFFF));
            return folded == 0 ? 1 : folded;
        }

        internal static int Pack(int window, string guid) => window | (Hash(guid) << 4);

        internal static bool TryUnpack(int value, out int window, out int hash)
        {
            window = value & 0xF;
            hash = (value >> 4) & 0xFFFFFF;
            return hash != 0;
        }
    }
}

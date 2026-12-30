namespace RebornBoss
{
    // Preserve RebornBoss's seeded std::mt19937 and MSVC's bounded integer mapping.
    internal sealed class DropRandom
    {
        private readonly uint[] state = new uint[624];
        private int index;

        internal DropRandom()
        {
            state[0] = 0x52424F53u;
            for (int i = 1; i < state.Length; i++)
            {
                uint previous = state[i - 1];
                state[i] = unchecked(1812433253u * (previous ^ (previous >> 30)) + (uint)i);
            }
        }

        private uint Next()
        {
            int next = (index + 1) % state.Length;
            uint pair = (state[index] & 0x80000000u) | (state[next] & 0x7fffffffu);
            uint word = state[(index + 397) % state.Length] ^ (pair >> 1);
            if ((pair & 1u) != 0)
            {
                word ^= 0x9908b0dfu;
            }
            state[index] = word;
            index = next;
            word ^= word >> 11;
            word ^= (word << 7) & 0x9d2c5680u;
            word ^= (word << 15) & 0xefc60000u;
            return word ^ (word >> 18);
        }

        internal int NextRoll()
        {
            const uint threshold = (uint)((1UL << 32) % 100);
            ulong product;
            do
            {
                product = Next() * 100UL;
            }
            while (unchecked((uint)product) < threshold);
            return (int)(product >> 32);
        }
    }
}

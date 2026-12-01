using System;

[assembly: System.Reflection.AssemblyVersion("1.8.2.2")]

namespace System.Data.HashFunction
{
    public class xxHash : IHashFunction
    {
        private readonly int _hashSizeBits;
        public int HashSize => _hashSizeBits;

        public xxHash(int hashSize)
        {
            _hashSizeBits = hashSize;
        }

        public byte[] ComputeHash(byte[] input)
        {
            if (input == null) input = Array.Empty<byte>();
            if (_hashSizeBits <= 32)
            {
                uint h = XxHash32(input, 0);
                return new[]
                {
                    (byte)(h & 0xFF), (byte)((h >> 8) & 0xFF),
                    (byte)((h >> 16) & 0xFF), (byte)((h >> 24) & 0xFF)
                };
            }
            ulong h64 = XxHash64(input, 0);
            var outp = new byte[8];
            for (int i = 0; i < 8; i++) outp[i] = (byte)((h64 >> (8 * i)) & 0xFF);
            return outp;
        }

        private static uint Rol32(uint v, int r) => (v << r) | (v >> (32 - r));
        private static ulong Rol64(ulong v, int r) => (v << r) | (v >> (64 - r));

        private static uint Read32(byte[] d, int i) =>
            (uint)(d[i] | (d[i + 1] << 8) | (d[i + 2] << 16) | (d[i + 3] << 24));

        private static ulong Read64(byte[] d, int i) =>
            Read32(d, i) | ((ulong)Read32(d, i + 4) << 32);

        public static uint XxHash32(byte[] data, uint seed)
        {
            const uint P1 = 2654435761U, P2 = 2246822519U, P3 = 3266489917U, P4 = 668265263U, P5 = 374761393U;
            int len = data.Length;
            int i = 0;
            uint h;
            unchecked
            {
                if (len >= 16)
                {
                    uint v1 = seed + P1 + P2, v2 = seed + P2, v3 = seed, v4 = seed - P1;
                    int limit = len - 16;
                    while (i <= limit)
                    {
                        v1 = Rol32(v1 + Read32(data, i) * P2, 13) * P1; i += 4;
                        v2 = Rol32(v2 + Read32(data, i) * P2, 13) * P1; i += 4;
                        v3 = Rol32(v3 + Read32(data, i) * P2, 13) * P1; i += 4;
                        v4 = Rol32(v4 + Read32(data, i) * P2, 13) * P1; i += 4;
                    }
                    h = Rol32(v1, 1) + Rol32(v2, 7) + Rol32(v3, 12) + Rol32(v4, 18);
                }
                else
                {
                    h = seed + P5;
                }
                h += (uint)len;
                while (i + 4 <= len)
                {
                    h = Rol32(h + Read32(data, i) * P3, 17) * P4;
                    i += 4;
                }
                while (i < len)
                {
                    h = Rol32(h + data[i] * P5, 11) * P1;
                    i++;
                }
                h ^= h >> 15; h *= P2; h ^= h >> 13; h *= P3; h ^= h >> 16;
                return h;
            }
        }

        public static ulong XxHash64(byte[] data, ulong seed)
        {
            const ulong P1 = 11400714785074694791UL, P2 = 14029467366897019727UL,
                        P3 = 1609587929392839161UL, P4 = 9650029242287828579UL,
                        P5 = 2870177450012600261UL;
            int len = data.Length;
            int i = 0;
            ulong h;
            unchecked
            {
                if (len >= 32)
                {
                    ulong v1 = seed + P1 + P2, v2 = seed + P2, v3 = seed, v4 = seed - P1;
                    int limit = len - 32;
                    while (i <= limit)
                    {
                        v1 = Rol64(v1 + Read64(data, i) * P2, 31) * P1; i += 8;
                        v2 = Rol64(v2 + Read64(data, i) * P2, 31) * P1; i += 8;
                        v3 = Rol64(v3 + Read64(data, i) * P2, 31) * P1; i += 8;
                        v4 = Rol64(v4 + Read64(data, i) * P2, 31) * P1; i += 8;
                    }
                    h = Rol64(v1, 1) + Rol64(v2, 7) + Rol64(v3, 12) + Rol64(v4, 18);
                    v1 = Rol64(v1 * P2, 31) * P1; h = (h ^ v1) * P1 + P4;
                    v2 = Rol64(v2 * P2, 31) * P1; h = (h ^ v2) * P1 + P4;
                    v3 = Rol64(v3 * P2, 31) * P1; h = (h ^ v3) * P1 + P4;
                    v4 = Rol64(v4 * P2, 31) * P1; h = (h ^ v4) * P1 + P4;
                }
                else
                {
                    h = seed + P5;
                }
                h += (ulong)len;
                while (i + 8 <= len)
                {
                    ulong k1 = Rol64(Read64(data, i) * P2, 31) * P1;
                    h = Rol64(h ^ k1, 27) * P1 + P4;
                    i += 8;
                }
                if (i + 4 <= len)
                {
                    h = Rol64(h ^ Read32(data, i) * P1, 23) * P2 + P3;
                    i += 4;
                }
                while (i < len)
                {
                    h = Rol64(h ^ data[i] * P5, 11) * P1;
                    i++;
                }
                h ^= h >> 33; h *= P2; h ^= h >> 29; h *= P3; h ^= h >> 32;
                return h;
            }
        }
    }
}

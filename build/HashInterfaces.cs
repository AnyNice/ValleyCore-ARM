[assembly: System.Reflection.AssemblyVersion("1.0.0.2")]

namespace System.Data.HashFunction
{
    public interface IHashFunction
    {
        int HashSize { get; }
        byte[] ComputeHash(byte[] input);
    }
}

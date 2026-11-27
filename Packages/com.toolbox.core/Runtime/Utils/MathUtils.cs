#nullable enable
namespace Toolbox.Core
{
    /// <summary>Small numeric helpers.</summary>
    public static class MathUtils
    {
        /// <summary>Modulo whose result is never negative for a positive <paramref name="m"/>.</summary>
        public static float Mod(float x, float m)
        {
            return (x % m + m) % m;
        }

        /// <summary>Integer modulo whose result is never negative for a positive <paramref name="m"/>.</summary>
        public static int Mod(int x, int m)
        {
            return (x % m + m) % m;
        }
    }
}

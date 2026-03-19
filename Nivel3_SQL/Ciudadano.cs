using System.Runtime.InteropServices;

namespace Nivel3_SQL
{
    // Estructura de tamaño fijo: Id(4) + Nombre(50 chars) + Edad(4) = 58 bytes
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    public struct Ciudadano
    {
        public int Id;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)]
        public string Nombre;

        public int Edad;

        public Ciudadano(int id, string nombre, int edad)
        {
            Id = id;
            Nombre = nombre;
            Edad = edad;
        }

        public static int Size => Marshal.SizeOf<Ciudadano>();
    }
}
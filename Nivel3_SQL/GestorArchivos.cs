using System.Text;

namespace Nivel3_SQL
{
    // Esta clase lee el archivo binario generado en el Nivel 1
    public class GestorArchivos
    {
        private readonly string _path;

        public GestorArchivos(string path)
        {
            _path = path;
        }

        // Lee TODOS los ciudadanos del archivo binario de forma secuencial
        public List<Ciudadano> LeerTodos()
        {
            var lista = new List<Ciudadano>();

            if (!File.Exists(_path))
                return lista;

            using var fs = new FileStream(_path, FileMode.Open, FileAccess.Read);
            using var reader = new BinaryReader(fs, Encoding.UTF8, leaveOpen: true);

            long totalRegistros = fs.Length / Ciudadano.Size;

            for (long i = 0; i < totalRegistros; i++)
            {
                int id = reader.ReadInt32();
                string nombre = new string(reader.ReadChars(50)).TrimEnd();
                int edad = reader.ReadInt32();

                lista.Add(new Ciudadano(id, nombre, edad));
            }

            return lista;
        }
    }
}
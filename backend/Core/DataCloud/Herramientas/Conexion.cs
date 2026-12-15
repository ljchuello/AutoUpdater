namespace Core.DataCloud.Herramientas
{
    public class Conexion
    {
        public static string Ubicacion()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "AutoUpdate.db");
        }
    }
}

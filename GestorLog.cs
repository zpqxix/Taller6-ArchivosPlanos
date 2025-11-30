using System.IO;

class GestorLog
{
    private string ruta;

    public GestorLog(string rutaArchivo)
    {
        ruta = rutaArchivo;
        if (!File.Exists(ruta)) File.WriteAllText(ruta, "");
    }

    public void Escribir(string mensaje)
    {
        File.AppendAllText(ruta, DateTime.Now + " → " + mensaje + "\n");
    }
}

using System.Collections.Generic;
using System.IO;

class GestorPersonas
{
    private string ruta;

    public GestorPersonas(string rutaArchivo)
    {
        ruta = rutaArchivo;
        if (!File.Exists(ruta)) File.WriteAllText(ruta, "");
    }

    public List<Persona> ObtenerPersonas()
    {
        var personas = new List<Persona>();
        var lineas = File.ReadAllLines(ruta);

        foreach (var l in lineas)
        {
            var datos = l.Split('|');
            personas.Add(new Persona(datos[0], datos[1], datos[2]));
        }

        return personas;
    }

    public void Guardar(Persona p)
    {
        File.AppendAllText(ruta, p + "\n");
    }
}

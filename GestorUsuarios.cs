using System.Collections.Generic;
using System.IO;

class GestorUsuarios
{
    private string ruta;

    public GestorUsuarios(string rutaArchivo)
    {
        ruta = rutaArchivo;
        if (!File.Exists(ruta)) File.WriteAllText(ruta, "");
    }

    public List<Usuario> ObtenerUsuarios()
    {
        var usuarios = new List<Usuario>();
        var lineas = File.ReadAllLines(ruta);

        foreach (var l in lineas)
        {
            var datos = l.Split('|');
            usuarios.Add(new Usuario(datos[0], datos[1], bool.Parse(datos[2])));
        }

        return usuarios;
    }

    public Usuario GetByUsername(string username)
    {
        foreach (var u in ObtenerUsuarios())
            if (u.Username == username)
                return u;

        return null;
    }

    public bool ValidarLogin(string username, string password)
    {
        var u = GetByUsername(username);
        return u != null && u.Password == password;
    }

    public void Guardar(Usuario u)
    {
        File.AppendAllText(ruta, u + "\n");
    }

    public void Bloquear(string username)
    {
        var lista = ObtenerUsuarios();
        foreach (var u in lista)
            if (u.Username == username)
                u.Active = false;

        File.WriteAllLines(ruta, lista.ConvertAll(x => x.ToString()));
    }
}

using System;

class Program
{
    static void Main()
    {
        var gestorUsuarios = new GestorUsuarios("Usuarios.txt");
        var gestorPersonas = new GestorPersonas("Personas.txt");
        var log = new GestorLog("Log.txt");

        gestorUsuarios.Guardar(new Usuario("admin", "1234", true));

        Console.WriteLine("---- LOGIN ----");
        Console.Write("Usuario: ");
        string user = Console.ReadLine();
        Console.Write("Contraseña: ");
        string pass = Console.ReadLine();

        if (!gestorUsuarios.ValidarLogin(user, pass))
        {
            Console.WriteLine("❌ Acceso denegado.");
            log.Escribir($"Intento fallido: {user}");
            return;
        }

        Console.WriteLine("✔ Bienvenido");
        log.Escribir($"Login exitoso: {user}");

        Console.WriteLine("\n---- REGISTRO DE PERSONA ----");
        Console.Write("Cédula: ");
        string ced = Console.ReadLine();
        Console.Write("Nombre: ");
        string nom = Console.ReadLine();
        Console.Write("Carrera: ");
        string car = Console.ReadLine();

        gestorPersonas.Guardar(new Persona(ced, nom, car));

        Console.WriteLine("✔ Persona registrada y guardada.");
        log.Escribir($"Registro persona → {ced} | {nom}");
    }
}

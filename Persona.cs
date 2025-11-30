class Persona
{
    public string Cedula { get; set; }
    public string Nombre { get; set; }
    public string Carrera { get; set; }

    public Persona(string cedula, string nombre, string carrera)
    {
        Cedula = cedula;
        Nombre = nombre;
        Carrera = carrera;
    }

    public override string ToString()
    {
        return $"{Cedula}|{Nombre}|{Carrera}";
    }
}

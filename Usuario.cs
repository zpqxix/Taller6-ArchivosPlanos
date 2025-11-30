class Usuario
{
    public string Username { get; set; }
    public string Password { get; set; }
    public bool Active { get; set; }

    public Usuario(string username, string password, bool active)
    {
        Username = username;
        Password = password;
        Active = active;
    }

    public override string ToString()
    {
        return $"{Username}|{Password}|{Active}";
    }
}

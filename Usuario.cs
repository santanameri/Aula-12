public class Usuario
{
    public string Nome {get; set;}
    public string Email {get; set;}

    private Usuario (string nome, string email)
    {
        Nome = nome;
        Email = email;
    }

    public static Usuario CriarUsuario(string nome, string email)
    {
        if(!email.Contains("@"))
            return null;


        if(nome.Length == 0)
            return null;

        return new Usuario(nome, email);
    }
}
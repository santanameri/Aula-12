public class SessaoUsuario
{
    public string NomeUsuario {get; set;}

    public static SessaoUsuario UsuarioAtivo {get; private set;}

    public SessaoUsuario (string nome)
    {
        NomeUsuario = nome;

        UsuarioAtivo = this;
    }

}
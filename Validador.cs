public static class Validador
{
    public static bool EhMaiorDeIdade (int idade)
    {
        if(idade >= 18)
        {
            return true;
        } else
        {
            return false;
        }
    }

    public static bool EmailValido (string email)
    {
        if (email.Contains("@") && email.Contains(".com"))
        {
            return true;
        } else
        {
            return false;
        }
    }
    
}
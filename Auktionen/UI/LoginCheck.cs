// Klass som håller koll på vilken användare som är inloggad i programmet
public static class LoginCheck
{
    // Om ingen är inloggad är detta null
    public static User? CurrentUser { get; set; }
}

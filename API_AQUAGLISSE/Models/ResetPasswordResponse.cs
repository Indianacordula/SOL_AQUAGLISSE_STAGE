namespace API_AQUAGLISSE.Models;

public class ResetPasswordResponse
{
    public bool Success { get; set; }
    public string ResetLink { get; set; }
}

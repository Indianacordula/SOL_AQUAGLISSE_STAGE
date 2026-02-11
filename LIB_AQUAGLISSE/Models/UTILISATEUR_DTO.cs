namespace LIB_AQUAGLISSE.Models;

public class UTILISATEUR_DTO
{
    public Guid Guid { get; set; }
    public string Username { get; set; }
    public bool Role { get; set; }
    public string Numero { get; set; }
    public string Email { get; set; }
    public string Nom {  get; set; }
    public string Prenom {  get; set; }
    public bool Enabled { get; set; }
}

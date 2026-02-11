using LIB_AQUAGLISSE.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace API_AQUAGLISSE.Infrastructure
{
    public class Token
    {
        public string AccessToken { get; set; }
        public RefreshToken RefreshToken { get; set; }
    }

    /// <summary>
    /// Service responsable de la génération des JWT (AccessToken + RefreshToken).
    /// </summary>
    public class TokenProvider
    {
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Injection de la configuration contenant les paramètres JWT.
        /// </summary>
        public TokenProvider(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Génère un couple AccessToken + RefreshToken pour un utilisateur donné.
        /// </summary>
        public Token GenerateToken(UTILISATEUR_DTO P_User)
        {
            var accesstoken = GenerateAccessToken(P_User);
            var refreshtoken = GenerateRefreshToken();

            return new Token
            {
                AccessToken = accesstoken,
                RefreshToken = refreshtoken
            };
        }

        /// <summary>
        /// Génère un RefreshToken persistant, utilisé pour renouveler un AccessToken expiré.
        /// </summary>
        public RefreshToken GenerateRefreshToken()
        {

            var refreshToken = new RefreshToken
            {
                Token = Guid.NewGuid().ToString(),      // Token unique et non prédictible
                Expires = DateTime.UtcNow.AddMonths(1),    // Durée de vie du refresh token
                CreateDate = DateTime.UtcNow,
                Enabled = true                          // Permet de désactiver un token compromis
            };

            return refreshToken;
        }

        /// <summary>
        /// Génère un JWT signé contenant les informations essentielles de l'utilisateur.
        /// </summary>
        private string GenerateAccessToken(UTILISATEUR_DTO P_User)
        {
            // Récupération de la clé secrète depuis la configuration
            string secretkey = _configuration["JWT:SecretKey"];

            // Construction de la clé symétrique utilisée pour signer le token
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretkey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Définition des claims intégrés dans le token
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, P_User.Guid.ToString()), // Identifiant unique
                new Claim(ClaimTypes.Name, P_User.Username),               // Nom affiché
               new Claim(ClaimTypes.Role, P_User.Role.ToString())
      // Rôle pour l'autorisation
            };

            // Création de l'identité associée au token
            var identity = new ClaimsIdentity(claims);

            // Configuration du token JWT
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = identity,
                Expires = DateTime.UtcNow.AddMinutes(5),                 // Durée de vie courte pour la sécurité
                SigningCredentials = credentials,
                Issuer = _configuration["JWT:Issuer"],                // Émetteur du token
                Audience = _configuration["JWT:Audience"]             // Audience autorisée
            };

            // Génération du token final
            return new JsonWebTokenHandler().CreateToken(tokenDescriptor);
        }
    }
}

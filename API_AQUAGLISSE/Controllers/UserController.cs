using API_AQUAGLISSE.Infrastructure;
using API_AQUAGLISSE.Models;
using LIB_AQUAGLISSE;
using LIB_AQUAGLISSE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API_AQUAGLISSE.Controllers
{
    [ApiController]
    [Route("/USER")]
    public class UserController : ControllerBase
    {
        private BDD_AQUAGLISSE _la_base;
        private TokenProvider _tokenProvider;
        private readonly EmailService email;

        public UserController(BDD_AQUAGLISSE la_base, TokenProvider tokenProvider, EmailService email)
        {
            _la_base = la_base;
            _tokenProvider = tokenProvider;
            this.email = email;
        }
        [HttpPost("Add")]
        public async Task<UTILISATEUR_DTO> On_Inscription([FromBody] AJOUTE_USER P_user)
        {
            return await _la_base.Ajoute_user(P_user);
        }

        [HttpPost("Login")]
        public async Task<ActionResult<AuthReponse>> On_Phase_Login([FromBody] LOGIN P_login)
        {
            AuthReponse reponse = new AuthReponse();

            // Vérification des identifiants utilisateur
            var user = await _la_base.Phase_Login(P_login.email, P_login.password);
            if (user == null)
                return BadRequest("username/password incorrect");

            if(!user.Enabled)
                return BadRequest("Vous n'êtes pas autorisé");
            // --- Génération du couple AccessToken + RefreshToken ---
            var token = _tokenProvider.GenerateToken(user);

            // AccessToken envoyé directement dans la réponse
            reponse.AccessToken = token.AccessToken;

            reponse.RefreshToken = token.RefreshToken.Token;

            // Créer cookie pour AccessToken
            Response.Cookies.Append("access_token", token.AccessToken, new CookieOptions
            {
                HttpOnly = false,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddMinutes(15),
                Path = "/"
            });

            // Créer cookie pour RefreshToken
            Response.Cookies.Append("refreshtoken", token.RefreshToken.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(7),
                Path = "/"
            });

            // Invalidation des anciens refresh tokens de cet utilisateur
            await _la_base.DisableUserTokenById(user.Guid);

            // Enregistrement du nouveau refresh token en base (permet révocation + rotation)
            await _la_base.InsertRefreshToken(token.RefreshToken, user.Guid);

            return reponse;
        }

        [HttpPost("Refresh")]
        public async Task<ActionResult<AuthReponse>> RefreshToken()
        {
            AuthReponse reponse = new AuthReponse();

            var refreshToken = Request.Cookies["refreshtoken"];
            if (string.IsNullOrEmpty(refreshToken))
                return BadRequest();

            var isValid = await _la_base.IsRefreshTokenValid(refreshToken);
            if (!isValid)
                return BadRequest();

            var currentUser = await _la_base.GetUserByToken(refreshToken);
            if (currentUser == null || !currentUser.Enabled)
            {
                await _la_base.DisableUserToken(refreshToken);
                return BadRequest();
            }

            var token = _tokenProvider.GenerateToken(currentUser);

            reponse.AccessToken = token.AccessToken;
            reponse.RefreshToken = token.RefreshToken.Token;

            // Cookie AccessToken
            Response.Cookies.Append("access_token", token.AccessToken, new CookieOptions
            {
                HttpOnly = false,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddMinutes(15),
                Path = "/"
            });

            // Cookie RefreshToken
            Response.Cookies.Append("refreshtoken", token.RefreshToken.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(7),
                Path = "/"
            });

            // Rotation du refresh token
            await _la_base.DisableUserToken(refreshToken);
            await _la_base.InsertRefreshToken(token.RefreshToken, currentUser.Guid);

            return Ok(reponse);
        }


        [HttpPost("logout")]
        public async Task<ActionResult> Logout()
        {
            var refreshToken = Request.Cookies["refreshtoken"];
            if (refreshToken != null)
                await _la_base.DisableUserToken(refreshToken);

            Response.Cookies.Delete("access_token");
            Response.Cookies.Delete("refreshtoken");

            return Ok();
        }

        [Authorize]
        [HttpPut("Update/Username")]
        public async Task<ActionResult<UTILISATEUR_DTO>> UpdateUsername(string username)
        {
            var userId = Guid.Parse(
                            User.FindFirstValue(ClaimTypes.NameIdentifier)
                        );

            var res = await _la_base.Modifier_username(username, userId);
            if (res == null) return BadRequest();
            return Ok(res);
        }

        [Authorize]
        [HttpPut("Update/Email")]
        public async Task<ActionResult<UTILISATEUR_DTO>> UpdateEmail(string email)
        {
            var userId = Guid.Parse(
                            User.FindFirstValue(ClaimTypes.NameIdentifier)
                        );
            var res = await _la_base.Modifier_email(email, userId);
            if (res == null) return BadRequest();
            return Ok(res);
        }

        [Authorize]
        [HttpPut("Update/Prenom")]
        public async Task<ActionResult<UTILISATEUR_DTO>> UpdatePrenom(string prenom)
        {
            var userId = Guid.Parse(
                            User.FindFirstValue(ClaimTypes.NameIdentifier)
                        );
            var res = await _la_base.Modifier_Prenom(prenom, userId);
            if (res == null) return BadRequest();
            return Ok(res);
        }

        [Authorize]
        [HttpPut("Update/Nom")]
        public async Task<ActionResult<UTILISATEUR_DTO>> UpdateNom(string nom)
        {
            var userId = Guid.Parse(
                            User.FindFirstValue(ClaimTypes.NameIdentifier)
                        );
            var res = await _la_base.Modifier_Nom(nom, userId);
            if (res == null) return BadRequest();
            return Ok(res);
        }

        [Authorize]
        [HttpPut("Update/Photo")]
        public async Task<ActionResult<UTILISATEUR_DTO>> UpdatePhoto(string photo)
        {
            var userId = Guid.Parse(
                            User.FindFirstValue(ClaimTypes.NameIdentifier)
                        );
            var res = await _la_base.Modifier_photo(photo, userId);
            if (res == null) return BadRequest();
            return Ok(res);
        }
        public class UpdatePasswordDto
        {
            public string AncienPassword { get; set; }
            public string NouveauPassword { get; set; }
        }

        [Authorize]
        [HttpPut("Update/Password")]
        public async Task<ActionResult<UTILISATEUR_DTO>> UpdatePassword(
    [FromBody] UpdatePasswordDto dto)
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)
            );

            var res = await _la_base.Modifier_info_Password(
                userId,
                dto.AncienPassword,
                dto.NouveauPassword
            );

            if (res == null)
                return BadRequest("Mot de passe incorrect");

            return Ok(res);
        }


        // =======================
        // SUPPRESSION UTILISATEUR
        // =======================
        [Authorize]
        [HttpDelete("Delete")]
        public async Task<ActionResult> DeleteUser()
        {
            var userId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)
            );

            var res = await _la_base.Supp_User(userId);
            if (!res) return BadRequest();

            return Ok();
        }


        // =======================
        // LECTURE
        // =======================

        [Authorize(Roles = "True")]
        [HttpGet("GetAll")]
        public async Task<IEnumerable<UTILISATEUR_DTO>> GetAllUsers()
        {
            return await _la_base.Get_All_Utilisateur();
        }

        [Authorize]
        [HttpGet("GetUser")]
        public async Task<UTILISATEUR_DTO> GetUser(Guid id)
        {
            return await _la_base.Get_User_By_Id(id);
        }


        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] string email)
        {
            var link = await _la_base.Reset_Password(email);

            if (link == null)
                return NotFound(new { message = "Email introuvable" });

            // Envoi de l'email réel
            await this.email.SendEmailAsync(
                email,
                "Réinitialisation de votre mot de passe",
                $@"
            <p>Bonjour,</p>
            <p>Vous avez demandé une réinitialisation de mot de passe.</p>
            <p>Cliquez sur le lien ci-dessous pour définir un nouveau mot de passe :</p>
            <p><a href='{link}'>Réinitialiser mon mot de passe</a></p>
            <p>Ce lien expire dans 5 minutes.</p>
            <br/>
            <p>Si vous n'êtes pas à l'origine de cette demande, ignorez cet email.</p>
        "
            );

            return Ok(new ResetPasswordResponse
            {
                Success = true,
                ResetLink = link.ToString() // Utile pour les tests, tu pourras l’enlever plus tard
            });
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest req)
        {
            var ok = await _la_base.ApplyResetPassword(req.Token, req.NewPassword);

            if (!ok)
                return BadRequest(false);

            return Ok(true);
        }

        public class ResetPasswordRequest
        {
            public Guid Token { get; set; }
            public string NewPassword { get; set; }
        }

        [Authorize(Roles = "True")]
        [HttpPut("DisableUser")]
        public async Task<ActionResult> DisableUser([FromQuery(Name = "guid")] Guid id)
        {
            
            var result = await _la_base.Disable_User(id);

            if (!result)
                return NotFound(new { message = "Utilisateur introuvable ou déjà désactivé." });

            return Ok(new { message = "Utilisateur désactivé avec succès." });
        }

        [Authorize(Roles = "True")]
        [HttpPut("EnableUser")]
        public async Task<ActionResult> EnableUser([FromQuery(Name = "guid")] Guid id)
        {
            var result = await _la_base.Enable_User(id); // méthode à créer côté BDD
            if (!result)
                return NotFound(new { message = "Utilisateur introuvable ou déjà actif." });

            return Ok(new { message = "Utilisateur activé avec succès." });
        }

        
    }
}

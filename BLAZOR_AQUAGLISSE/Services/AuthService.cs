using API_CLIENT.Models;
using Microsoft.AspNetCore.Components;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BLAZOR_AQUAGLISSE.Services
{
    public class LOGIN
    {
        public string email { get; set; }
        public string password { get; set; }
    }
    public class AuthService
    {
        private readonly AccessTokenService accessTokenService;
        private readonly NavigationManager nav;
        private readonly HttpClient httpClient;

        public AuthService(
            AccessTokenService accessTokenService,
            NavigationManager nav,
            HttpClient httpClient)
        {
            this.accessTokenService = accessTokenService;
            this.nav = nav;
            this.httpClient = httpClient;
        }

        public async Task<bool> Login(LOGIN P_login)
        {
            var json = JsonSerializer.Serialize(P_login);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var res = await httpClient.PostAsync("/USER/Login", content);

            if (!res.IsSuccessStatusCode)
                return false;

            var token = await res.Content.ReadAsStringAsync();
            var authreponse = JsonSerializer.Deserialize<AuthResponse>(token);

            // On stocke uniquement l'access token
            await accessTokenService.RemoveToken();
            await accessTokenService.SetToken(authreponse.accessToken);

            // Le refresh token est déjà dans un cookie HttpOnly envoyé par l'API
            return true;
        }

        public async Task<bool> RefreshTokenAsync()
        {
            var response = await httpClient.PostAsync("/USER/Refresh", null);

            if (!response.IsSuccessStatusCode)
                return false;

            var json = await response.Content.ReadAsStringAsync();
            var res = JsonSerializer.Deserialize<AuthResponse>(json);

            // On met à jour uniquement l'access token
            await accessTokenService.SetToken(res.accessToken);

            // Le backend a déjà mis à jour le cookie refresh token
            return true;
        }

        public async Task Logout()
        {
            await httpClient.PostAsync("/USER/logout", null);

            // On supprime uniquement l'access token
            await accessTokenService.RemoveToken();

            nav.NavigateTo("/login", forceLoad: true);
        }
    }



}


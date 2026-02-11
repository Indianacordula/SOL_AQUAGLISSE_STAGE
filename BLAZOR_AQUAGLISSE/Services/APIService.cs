using Microsoft.AspNetCore.Components;
using System.Net.Http.Headers;
using System.Text.Json;

namespace BLAZOR_AQUAGLISSE.Services
{
    public class APIService
    {
        private readonly AccessTokenService tokenService;
        private readonly NavigationManager nav;
        private readonly AuthService authService;
        private HttpClient client;
        public bool RefreshUsed { get; private set; }

        public APIService(
            AccessTokenService tokenService,
            NavigationManager nav,
            AuthService authService,
            HttpClient client)
        {
            this.client = client;
            this.tokenService = tokenService;
            this.nav = nav;
            this.authService = authService;
        }

 
        public async Task<HttpResponseMessage> GetAsync(string endpoint)
        {
            var token = await tokenService.GetToken();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var reponseMessage = await client.GetAsync(endpoint);
            RefreshUsed = false;

            if (reponseMessage.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                RefreshUsed = true;

                var refreshTokenResult = await authService.RefreshTokenAsync();
                if (!refreshTokenResult) await authService.Logout();

                var newtoken = await tokenService.GetToken();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", newtoken);
                
                var newResponse = await client.GetAsync(endpoint);
                return newResponse;
            }
            return reponseMessage;
        }

        public async Task<HttpResponseMessage> PostAsync(string endpoint, object obj)
        {
            var token = await tokenService.GetToken();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var json = JsonSerializer.Serialize(obj);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var reponseMessage = await client.PostAsync(endpoint, content);
            if (reponseMessage.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                var refreshTokenResult = await authService.RefreshTokenAsync();
                if (!refreshTokenResult) await authService.Logout();

                var newtoken = await tokenService.GetToken();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", newtoken);

                var newResponse = await client.PostAsync(endpoint,content);
                return newResponse;
            }
            return reponseMessage;
        }

        public async Task<HttpResponseMessage> DeleteAsync(string endpoint)
        {
            var token = await tokenService.GetToken();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var responseMessage = await client.DeleteAsync(endpoint);
            if(responseMessage.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                var refreshTokenResult = await authService.RefreshTokenAsync();
                if(!refreshTokenResult) await authService.Logout();

                var newtoken = await tokenService.GetToken();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", newtoken);
                var newReponse = await client.DeleteAsync(endpoint);    
                return newReponse;
            }
            return responseMessage;
        }

        public async Task<HttpResponseMessage> PutAsync(string endpoint, object obj)
        {
            var token = await tokenService.GetToken();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var json = JsonSerializer.Serialize(obj);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var responseMessage = await client.PutAsync(endpoint, content);

            if (responseMessage.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                var refreshTokenResult = await authService.RefreshTokenAsync();
                if (!refreshTokenResult) await authService.Logout();

                var newtoken = await tokenService.GetToken();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", newtoken);

                var newResponse = await client.PutAsync(endpoint, content);
                return newResponse;
            }

            return responseMessage;
        }

    }
}

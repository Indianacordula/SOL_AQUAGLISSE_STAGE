using Microsoft.JSInterop;

namespace BLAZOR_AQUAGLISSE.Services
{
    public class CookieService
    {
        private readonly IJSRuntime jsRuntime;
        public CookieService(IJSRuntime jSRuntime)
        {
            this.jsRuntime = jSRuntime; 
        }

        public async Task<string> Get(string key) => await jsRuntime.InvokeAsync<string>("getCookie", key);

        public async Task Remove(string key) => await jsRuntime.InvokeVoidAsync("deleteCookie", key);
        
        public async Task Set(string key, string value, int days) => await jsRuntime.InvokeVoidAsync("setCookie", key, value, days);


    }
}

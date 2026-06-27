namespace TaskCo.Web.Pages.Auth;

using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public sealed class RegisterModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public RegisterModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [BindProperty]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    public string Password { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var client = _httpClientFactory.CreateClient("TaskCoApi");
        var response = await client.PostAsJsonAsync("api/v1/auth/register", new { Email, Password });

        if (!response.IsSuccessStatusCode)
        {
            ErrorMessage = "Registration failed. Email may already be in use.";
            return Page();
        }

        var body = await response.Content.ReadFromJsonAsync<TokenEnvelope>();
        HttpContext.Session.SetString("jwt", body?.Data?.Token ?? string.Empty);
        return RedirectToPage("/Projects/Index");
    }

    private sealed record TokenData(string Token);
    private sealed record TokenEnvelope(TokenData? Data);
}

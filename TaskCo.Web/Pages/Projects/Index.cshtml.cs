namespace TaskCo.Web.Pages.Projects;

using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public sealed class IndexModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public IndexModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public List<ProjectItem> Projects { get; set; } = new();

    [BindProperty]
    public string NewProjectName { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var client = CreateAuthorizedClient();
        if (client is null) return RedirectToPage("/Auth/Login");

        var response = await client.GetFromJsonAsync<Envelope<List<ProjectItem>>>("api/v1/projects");
        Projects = response?.Data ?? new();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var client = CreateAuthorizedClient();
        if (client is null) return RedirectToPage("/Auth/Login");

        var response = await client.PostAsJsonAsync("api/v1/projects", new { Name = NewProjectName });
        if (!response.IsSuccessStatusCode)
            ErrorMessage = "Failed to create project.";

        return RedirectToPage();
    }

    private HttpClient? CreateAuthorizedClient()
    {
        var token = HttpContext.Session.GetString("jwt");
        if (string.IsNullOrEmpty(token)) return null;

        var client = _httpClientFactory.CreateClient("TaskCoApi");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public sealed record ProjectItem(Guid Id, string Name, DateTime CreatedAt);
    private sealed record Envelope<T>(T? Data);
}

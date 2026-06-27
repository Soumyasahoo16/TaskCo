namespace TaskCo.Web.Pages.Projects;

using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public sealed class DetailModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public DetailModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public Guid ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var token = HttpContext.Session.GetString("jwt");
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Auth/Login");

        var client = _httpClientFactory.CreateClient("TaskCoApi");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetFromJsonAsync<Envelope<ProjectItem>>($"api/v1/projects/{id}");
        if (response?.Data is null) return NotFound();

        ProjectId = response.Data.Id;
        ProjectName = response.Data.Name;
        return Page();
    }

    private sealed record ProjectItem(Guid Id, string Name, DateTime CreatedAt);
    private sealed record Envelope<T>(T? Data);
}

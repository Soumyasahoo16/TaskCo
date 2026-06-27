namespace TaskCo.Web.Pages.Tasks;

using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public sealed class BoardModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public BoardModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [BindProperty(SupportsGet = true)]
    public Guid ProjectId { get; set; }

    [BindProperty]
    public string NewTaskTitle { get; set; } = string.Empty;

    public List<TaskItem> Tasks { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var client = CreateAuthorizedClient();
        if (client is null) return RedirectToPage("/Auth/Login");

        var response = await client.GetFromJsonAsync<Envelope<List<TaskItem>>>($"api/v1/projects/{ProjectId}/tasks");
        Tasks = response?.Data ?? new();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var client = CreateAuthorizedClient();
        if (client is null) return RedirectToPage("/Auth/Login");

        var response = await client.PostAsJsonAsync(
            $"api/v1/projects/{ProjectId}/tasks",
            new { Title = NewTaskTitle, Phase = 0 });

        if (!response.IsSuccessStatusCode)
            ErrorMessage = "Failed to create task.";

        return RedirectToPage(new { projectId = ProjectId });
    }

    private HttpClient? CreateAuthorizedClient()
    {
        var token = HttpContext.Session.GetString("jwt");
        if (string.IsNullOrEmpty(token)) return null;

        var client = _httpClientFactory.CreateClient("TaskCoApi");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public sealed record TaskItem(Guid Id, Guid ProjectId, string Title, string? Description, string Phase, DateTime? DueDate, DateTime CreatedAt);
    private sealed record Envelope<T>(T? Data);
}

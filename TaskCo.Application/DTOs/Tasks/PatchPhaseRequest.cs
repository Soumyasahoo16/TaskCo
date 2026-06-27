namespace TaskCo.Application.DTOs.Tasks;

using TaskCo.Domain.Enums;

public sealed class PatchPhaseRequest
{
    public TaskPhase Phase { get; set; }
}

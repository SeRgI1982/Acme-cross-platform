namespace Acme.Infrastructure.Dtos;

internal class CreateVideoDto
{
    public string Id { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string BulletText { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int RunningTime { get; set; }

    public string ArtUrl { get; set; } = string.Empty;
}

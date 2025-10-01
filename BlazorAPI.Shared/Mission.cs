using System.ComponentModel.DataAnnotations;

namespace BlazorAPI.Shared;
public record Mission {
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(140)]
    public string Title { get; set; }
    [MaxLength]
    public string? Description { get; set; }

    public DateTime? Deadline { get; set; }
    public bool IsCompleted { get; set; } = false;

}

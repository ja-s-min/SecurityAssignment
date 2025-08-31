using System.ComponentModel.DataAnnotations;

public class TodoViewModel
{
    [Required]
    [MaxLength(30, ErrorMessage = "Max 30 tecken.")]
    public required int Id { get; set; }
    public required string Description { get; set; }

}
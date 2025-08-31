using System.ComponentModel.DataAnnotations;

public class CreateTodoViewModel
{
    [Required]
    [MaxLength(30, ErrorMessage = "Max 30 tecken.")]
    public required string Description { get; set; }
}
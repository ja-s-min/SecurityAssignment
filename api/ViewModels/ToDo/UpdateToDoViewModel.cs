using System.ComponentModel.DataAnnotations;

public class UpdateToDoViewModel
    {
    [Required]
    [MaxLength(30, ErrorMessage = "Max 30 tecken.")]
        public required string Description { get; set; }
    }

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace api.Entities;

public class TodoItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty; 

    public bool IsCompleted { get; set; } = false; 
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;

   
    public required string UserId { get; set; } 
    public User? User { get; set; } 
}
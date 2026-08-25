using System.ComponentModel.DataAnnotations;

namespace BookManagementSystem.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Author { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Isbn { get; set; }

    [MaxLength(80)]
    public string? Genre { get; set; }

    public int? PublishedYear { get; set; }

    public int Quantity { get; set; } = 1;
}

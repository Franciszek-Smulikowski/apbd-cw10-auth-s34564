using System.ComponentModel.DataAnnotations;

namespace apbd_cw10_auth_s34564.ViewModels;

public class CreateNoteViewModel
{
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Content { get; set; } = string.Empty;
}

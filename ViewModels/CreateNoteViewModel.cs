using System.ComponentModel.DataAnnotations;

namespace apbd_cw10_auth_s34564.ViewModels;

public class CreateNoteViewModel
{
    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(100, ErrorMessage = "Title can have at most 100 characters.")]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Content is required.")]
    [MaxLength(2000, ErrorMessage = "Content can have at most 2000 characters.")]
    [Display(Name = "Content")]
    public string Content { get; set; } = string.Empty;
}

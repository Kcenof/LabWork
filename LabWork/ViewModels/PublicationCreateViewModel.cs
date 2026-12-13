using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LabWork.ViewModels;

public class PublicationCreateViewModel
{
    [Required(ErrorMessage = "TitleRequired")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "TitleLength")]
    [Remote(action: "CheckPublicationTitle", controller: "ModelValidation", ErrorMessage = "TitleNotUnique")]
    [Display(Name = "PublicationTitle")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "YearRequired")]
    [Range(1800, 2026, ErrorMessage = "YearRange")]
    [Display(Name = "PublicationYear")]
    public int Year { get; set; }

    [Required(ErrorMessage = "PagesRequired")]
    [Range(1, 5000, ErrorMessage = "PagesRange")]
    [Remote(
        action: "ValidatePagesForYear",
        controller: "ModelValidation",
        AdditionalFields = nameof(Year),
        ErrorMessage = "PagesInvalidForYear")]
    [Display(Name = "PagesCount")]
    public int PagesCount { get; set; }

    [Required(ErrorMessage = "EmailRequired")]
    [EmailAddress(ErrorMessage = "EmailInvalid")]
    [Remote(action: "CheckAuthorEmail", controller: "ModelValidation", ErrorMessage = "EmailAlreadyUsed")]
    [Display(Name = "AuthorEmail")]
    public string AuthorEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "ConfirmEmailRequired")]
    [EmailAddress(ErrorMessage = "EmailInvalid")]
    [Compare(nameof(AuthorEmail), ErrorMessage = "EmailsDoNotMatch")]
    [Display(Name = "ConfirmAuthorEmail")]
    public string ConfirmAuthorEmail { get; set; } = string.Empty;
}
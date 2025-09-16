using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lab2_signup_dostaw.Pages
{
    // Portions of this file were generated using ChatGPT. I adapted the code for my project.
    public class SignupModel : PageModel
    {
        // Form fields
        [BindProperty]
        [Required(ErrorMessage = "Name is required.")]
        public string? Name { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email.")]
        public string? Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Year is required.")]
        public string? Year { get; set; } // Freshman/Sophomore/Junior/Senior

        [BindProperty]
        public string? Major { get; set; } // Optional

        [BindProperty]
        [Required(ErrorMessage = "Please select Yes or No.")]
        public string? RSVP { get; set; } // Yes/No

        [BindProperty]
        [Display(Name = "T-shirt size")]
        public string? ShirtSize { get; set; } // Optional

        // UI state
        public bool Success { get; set; }
        public string ConfirmationMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            // No initialization needed for this lab
        }

        // Default submit handler
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                // Show the form with validation errors
                return Page();
            }

            Success = true;
            ConfirmationMessage = $"Thanks, {Name}! Your RSVP has been recorded.";
            return Page();
        }

        // Populate button: quick demo data
        public IActionResult OnGetPopulate()
        {
            Name = "Jamie Duke";
            Email = "jamie.duke@dukes.jmu.edu";
            Year = "Junior";
            Major = "CIS";
            RSVP = "Yes";
            ShirtSize = "L";

            ModelState.Clear(); // ensure no old errors render
            return Page();
        }

        // Clear button: reset all fields
        public IActionResult OnGetClear()
        {
            Name = Email = Year = Major = RSVP = ShirtSize = null;
            Success = false;
            ConfirmationMessage = string.Empty;

            ModelState.Clear();
            return Page();
        }
    }
}


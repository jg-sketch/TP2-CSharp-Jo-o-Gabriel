using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TP2_Ex7.Models;

namespace TP2_Ex7.Pages.CountryManager
{
    public class BulkCreateModel : PageModel
    {
        [BindProperty]
        public List<CountryInputModel> CountriesInput { get; set; } = new();

        public List<Country> SavedCountries { get; set; } = new();

        public class CountryInputModel
        {
            [Required(ErrorMessage = "O nome é obrigatório.")]
            public string CountryName { get; set; } = string.Empty;

            [Required(ErrorMessage = "O código é obrigatório.")]
            [StringLength(2, MinimumLength = 2, ErrorMessage = "Deve ter 2 caracteres.")]
            public string CountryCode { get; set; } = string.Empty;
        }

        public void OnGet()
        {
            for (int i = 0; i < 5; i++)
            {
                CountriesInput.Add(new CountryInputModel());
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            foreach (var item in CountriesInput)
            {
                if (!string.IsNullOrEmpty(item.CountryName) && !string.IsNullOrEmpty(item.CountryCode))
                {
                    SavedCountries.Add(new Country
                    {
                        CountryName = item.CountryName,
                        CountryCode = item.CountryCode.ToUpper()
                    });
                }
            }

            return Page();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using TP2_Ex5.Models;

namespace TP2_Ex5.Pages
{
    public class BulkCreateModel : PageModel
    {
        [BindProperty]
        public List<CountryInputModel> CountriesInput { get; set; } = new();

        public List<Country> SavedCountries { get; set; } = new();

        public class CountryInputModel
        {
            [Required(ErrorMessage = "O nome do país é obrigatório.")]
            public string CountryName { get; set; } = string.Empty;

            [Required(ErrorMessage = "O código é obrigatório.")]
            [StringLength(2, MinimumLength = 2, ErrorMessage = "O código deve ter 2 caracteres.")]
            public string CountryCode { get; set; } = string.Empty;
        }

        public void OnGet()
        {
            // Inicializa a lista com 5 registros vazios para gerar as linhas no formulário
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
                // Ignora linhas que foram deixadas totalmente em branco se necessário,
                // ou processa todas caso o Required seja estrito.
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
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TP2_Ex7.Models;

namespace TP2_Ex7.Pages.CountryManager
{
    public class CreateCountryModel : PageModel
    {
        [BindProperty]
        public InputModel Input { get; set; } = new();

        public Country? CreatedCountry { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "O nome do país é obrigatório.")]
            public string CountryName { get; set; } = string.Empty;

            [Required(ErrorMessage = "O código do país é obrigatório.")]
            [StringLength(2, MinimumLength = 2, ErrorMessage = "O código deve ter exatamente 2 caracteres.")]
            public string CountryCode { get; set; } = string.Empty;
        }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (Input.CountryName.Length >= 2)
            {
                string nomeIniciais = Input.CountryName.Substring(0, 2).ToUpper();
                string codigoProcessado = Input.CountryCode.ToUpper();

                if (nomeIniciais == codigoProcessado)
                {
                    ModelState.AddModelError("Input.CountryCode",
                        "Regra: O código ISO não pode ser idêntico às duas primeiras letras do nome.");
                    return Page();
                }
            }

            CreatedCountry = new Country
            {
                CountryName = Input.CountryName,
                CountryCode = Input.CountryCode.ToUpper()
            };

            return Page();
        }
    }
}
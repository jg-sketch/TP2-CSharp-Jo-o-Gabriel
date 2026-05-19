using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TP2_Ex12.Pages
{
    public class CreateCountryModel : PageModel
    {
        [BindProperty]
        public InputModel Input { get; set; } = new();

        public bool IsSuccess { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "O nome do país é obrigatório.")]
            public string CountryName { get; set; } = string.Empty;

            [Required(ErrorMessage = "O código do país é obrigatório.")]
            [StringLength(2, MinimumLength = 2, ErrorMessage = "O código deve ter exatamente 2 caracteres.")]
            public string CountryCode { get; set; } = string.Empty;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // 1ª Etapa: Validação das anotações de dados (Data Annotations)
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // 2ª Etapa: Validação Customizada (Regra de Negócio)
            if (!string.IsNullOrEmpty(Input.CountryName) && !string.IsNullOrEmpty(Input.CountryCode))
            {
                char firstLetterName = char.ToUpper(Input.CountryName[0]);
                char firstLetterCode = char.ToUpper(Input.CountryCode[0]);

                if (firstLetterName != firstLetterCode)
                {
                    // Vincula o erro diretamente à propriedade CountryCode para exibição na interface
                    ModelState.AddModelError("Input.CountryCode", "O código do país deve obrigatoriamente começar com a mesma letra do nome do país.");

                    return Page();
                }
            }

            // Se passar por todas as validações, o fluxo de sucesso é acionado
            IsSuccess = true;
            return Page();
        }
    }
}
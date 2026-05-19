using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TP2_Ex5.Models; // Namespace onde está a classe Country

namespace TP2_Ex5.Pages
{
    public class CreateCountryModel : PageModel
    {
        // Propriedade vinculada para receber os dados limpos do formulário
        [BindProperty]
        public InputModel Input { get; set; } = new();

        // Propriedade comum para armazenar o objeto complexo criado e exibi-lo na tela
        public Country? CreatedCountry { get; set; }

        // Estrutura de entrada que reflete o formulário
        public class InputModel
        {
            public string CountryName { get; set; } = string.Empty;
            public string CountryCode { get; set; } = string.Empty;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // Validação básica do ciclo de vida
            if (!ModelState.IsValid) return Page();

            // TAREFA: Criando uma instância de Country a partir do InputModel
            CreatedCountry = new Country
            {
                CountryName = Input.CountryName,
                CountryCode = Input.CountryCode
            };

            

            return Page();
        }
    }
}
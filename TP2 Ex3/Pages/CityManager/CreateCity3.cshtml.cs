using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TP2_Ex3.Pages.CityManager
{
    public class CreateCityModel : PageModel
    {
        // Vincula a classe de entrada inteira ao ciclo de vida da página
        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? SuccessMessage { get; set; }

        // Classe aninhada (Nested Class) para encapsular e validar a entrada
        public class InputModel
        {
            [Required(ErrorMessage = "O nome da cidade é obrigatório.")]
            [MinLength(3, ErrorMessage = "O nome da cidade deve ter no mínimo 3 caracteres.")]
            public string CityName { get; set; } = string.Empty;
        }

        public void OnGet()
        {
        }

        // Alterado para IActionResult para permitir o retorno de Page()
        public IActionResult OnPost()
        {
            // Verifica se as regras do Data Annotations foram violadas
            if (!ModelState.IsValid)
            {
                // Retorna a página atual exibindo as mensagens de erro
                return Page();
            }

            // Lógica executada apenas se o formulário for 100% válido
            SuccessMessage = $"Sucesso! A cidade '{Input.CityName}' passou na validação do servidor.";

            return Page();
        }
    }
}
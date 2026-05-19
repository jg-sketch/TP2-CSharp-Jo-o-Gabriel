using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TP2_CSharp_João_Gabriel.Pages.CityManager
{
    public class CreateCityModel : PageModel
    {
        // O BindProperty garante que o valor do formulário seja injetado nesta propriedade
        [BindProperty]
        public string? CityName { get; set; }

        // Método executado ao carregar a página normalmente (GET)
        public void OnGet()
        {
        }

        // Método executado quando o formulário é enviado (POST)
        public void OnPost()
        {
            // A propriedade CityName já estará 
            // preenchida com o que o usuário digitou no form.
           
        }
    }
}
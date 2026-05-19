using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TP2_Ex2.Pages.CityManager
{
    public class CreateCityModel : PageModel
    {
        // Propriedade comum, SEM [BindProperty]. 
        // Ela serve apenas para enviar o dado do OnPost para a View.
        public string? SubmittedCityName { get; set; }

        public void OnGet()
        {
        }

        // O ASP.NET Core injeta o valor do input cujo 'name' seja igual a 'cityName'
        public void OnPost(string cityName)
        {
            // o parâmetro recebido atribuido à propriedade de exibição
            SubmittedCityName = cityName;
        }
    }
}
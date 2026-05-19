using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TP2_Ex7.Pages.CityManager
{
    public class IndexModel : PageModel
    {
        public List<string> Cities { get; set; } = new();

        public void OnGet()
        {
            Cities = new List<string> { "Rio de Janeiro", "São Paulo", "Curitiba", "Belo Horizonte", "Salvador" };
        }
    }
}
using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TP2_Ex10.Pages
{
    public class SaveNoteModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public SaveNoteModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? SuccessMessage { get; set; }
        public string? DownloadLink { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "O conteúdo é obrigatório.")]
            public string Content { get; set; } = string.Empty;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Define o caminho físico do diretório de destino: wwwroot/files
            string folderPath = Path.Combine(_environment.WebRootPath, "files");

            // Garante que o diretório exista antes de tentar salvar
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Cria o nome do arquivo com timestamp para garantir unicidade
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string fileName = $"note-{timestamp}.txt";
            string filePath = Path.Combine(folderPath, fileName);

            // Escreve o conteúdo assincronamente no arquivo físico
            await System.IO.File.WriteAllTextAsync(filePath, Input.Content);

            SuccessMessage = "Arquivo de texto gerado e salvo no servidor!";
            DownloadLink = $"/files/{fileName}"; // Rota relativa para o arquivo estático

            return Page();
        }
    }
}
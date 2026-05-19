using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TP2_Ex11.Pages
{
    public class ReadNotesModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public ReadNotesModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public List<string> Files { get; set; } = new();
        public string? SelectedFileName { get; set; }
        public string? SelectedFileContent { get; set; }

        public void OnGet(string? fileName)
        {
            string folderPath = Path.Combine(_environment.WebRootPath, "files");

            if (Directory.Exists(folderPath))
            {
                // Busca todos os arquivos com extensão .txt no diretório especificado
                string[] filePaths = Directory.GetFiles(folderPath, "*.txt");
                foreach (string path in filePaths)
                {
                    Files.Add(Path.GetFileName(path));
                }

                // Caso um arquivo específico tenha sido selecionado via URL
                if (!string.IsNullOrEmpty(fileName))
                {
                    // Tratamento para evitar falhas de Path Traversal (segurança de diretório)
                    string safeFileName = Path.GetFileName(fileName);
                    string filePath = Path.Combine(folderPath, safeFileName);

                    if (System.IO.File.Exists(filePath))
                    {
                        SelectedFileName = safeFileName;
                        SelectedFileContent = System.IO.File.ReadAllText(filePath);
                    }
                }
            }
        }
    }
}
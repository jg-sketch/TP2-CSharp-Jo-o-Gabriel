using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TP2_Ex7.Pages.NoteManager
{
    public class SaveNoteModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public SaveNoteModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public string NoteContent { get; set; } = string.Empty;

        public string? Message { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(NoteContent))
            {
                ModelState.AddModelError("NoteContent", "O conteúdo da nota não pode estar vazio.");
                return Page();
            }

            string folderPath = Path.Combine(_environment.WebRootPath, "notes");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fileName = $"nota_{DateTime.Now:yyyyMMdd_HHmmssfff}.txt";
            string filePath = Path.Combine(folderPath, fileName);

            await System.IO.File.WriteAllTextAsync(filePath, NoteContent);

            Message = $"Nota salva com sucesso como '{fileName}'.";
            NoteContent = string.Empty;

            return Page();
        }
    }
}
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TP2_Ex7.Pages.NoteManager
{
    public class ReadNotesModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public ReadNotesModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public List<NoteItem> NotesList { get; set; } = new();

        public class NoteItem
        {
            public string FileName { get; set; } = string.Empty;
            public string Content { get; set; } = string.Empty;
        }

        public void OnGet()
        {
            string folderPath = Path.Combine(_environment.WebRootPath, "notes");

            if (Directory.Exists(folderPath))
            {
                string[] filePaths = Directory.GetFiles(folderPath, "*.txt");

                foreach (string path in filePaths)
                {
                    NotesList.Add(new NoteItem
                    {
                        FileName = Path.GetFileName(path),
                        Content = System.IO.File.ReadAllText(path)
                    });
                }
            }
        }
    }
}
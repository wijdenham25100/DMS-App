using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DMS_App.Models;

namespace DMS_App.Pages
{
    public class IndexModel : PageModel
    {
        // Statische Liste = bleibt solange App läuft (wie global variable in Python)
        private static List<Dokument> _dokumente = new List<Dokument>
        {
            new Dokument { Id=1, Name="Anforderungsspezifikation", Typ="PDF", Projekt="Projekt Alpha", Status="Freigegeben" },
            new Dokument { Id=2, Name="API-Dokumentation", Typ="DOCX", Projekt="Infrastruktur", Status="Entwurf" },
            new Dokument { Id=3, Name="Testprotokoll_v1", Typ="XLSX", Projekt="Projekt Beta", Status="Freigegeben" },
        };

        public List<Dokument> Dokumente { get; set; } = new();

        // Wird aufgerufen wenn Seite geladen wird (GET)
        public void OnGet()
        {
            Dokumente = _dokumente;
        }

        // Wird aufgerufen wenn Formular abgeschickt wird (POST)
        public IActionResult OnPostHinzufuegen(string name, string typ, string projekt)
        {
            if (!string.IsNullOrEmpty(name))
            {
                _dokumente.Add(new Dokument
                {
                    Id = _dokumente.Count + 1,
                    Name = name,
                    Typ = typ,
                    Projekt = projekt,
                    Status = "Entwurf",
                    Datum = DateTime.Now
                });
            }
            return RedirectToPage();
        }

        // Dokument löschen
        public IActionResult OnPostLoeschen(int id)
        {
            _dokumente.RemoveAll(d => d.Id == id);
            return RedirectToPage();
        }

        // Status ändern
        public IActionResult OnPostStatusAendern(int id)
        {
            var doc = _dokumente.FirstOrDefault(d => d.Id == id);
            if (doc != null)
            {
                doc.Status = doc.Status == "Entwurf" ? "Freigegeben" : "Entwurf";
            }
            return RedirectToPage();
        }
    }
}

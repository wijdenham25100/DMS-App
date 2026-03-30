using Microsoft.AspNetCore.Mvc.RazorPages;
using DMS_App.Models;

namespace DMS_App.Pages
{
    public class IndexModel : PageModel
    {
        // Das ist wie eine Liste in Python: dokumente = []
        public List<Dokument> Dokumente { get; set; } = new();

        public void OnGet()
        {
            // Testdaten laden (später aus Datenbank)
            Dokumente = new List<Dokument>
            {
                new Dokument { Id=1, Name="Anforderungsspezifikation", Typ="PDF", Projekt="Projekt Alpha", Status="Freigegeben" },
                new Dokument { Id=2, Name="API-Dokumentation", Typ="DOCX", Projekt="Infrastruktur", Status="Entwurf" },
                new Dokument { Id=3, Name="Testprotokoll_v1", Typ="XLSX", Projekt="Projekt Beta", Status="Freigegeben" },
            };
        }
    }
}

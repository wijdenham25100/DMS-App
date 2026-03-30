namespace DMS_App.Models
{
    public class Dokument
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Typ { get; set; } = "";
        public string Status { get; set; } = "Entwurf";
        public string Projekt { get; set; } = "";
        public DateTime Datum { get; set; } = DateTime.Now;
    }
}

namespace WebApplication1.Models;

public class Approvisionnement
{
    public string Reference { get; set; }
    public DateTime Date { get; set; }
    public string Fournisseur { get; set; }
    public int NombreArticles { get; set; }
    public decimal MontantTotal { get; set; }
    public string Statut { get; set; }
}

namespace WebApplication1.Models;

public class Article
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public decimal PrixUnitaire { get; set; }
}

public class Fournisseur
{
    public int Id { get; set; }
    public string Nom { get; set; }
}

namespace WebApplication1.Models;

public class CreateApprovisionnementsViewModel
{
    public DateTime DateApprovisionnement { get; set; } = DateTime.Now;
    public int? FournisseurId { get; set; }
    public string Reference { get; set; }
    public string Observations { get; set; }
    
    public List<ArticleLigneApprovisionnement> ArticlesLignes { get; set; } = new();
    
    public List<Fournisseur> Fournisseurs { get; set; }
    public List<Article> Articles { get; set; }
}

public class ArticleLigneApprovisionnement
{
    public int ArticleId { get; set; }
    public int Quantite { get; set; }
    public decimal PrixUnitaire { get; set; }
}

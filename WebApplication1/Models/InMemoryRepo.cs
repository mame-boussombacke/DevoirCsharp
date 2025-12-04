using System.Collections.Concurrent;

namespace WebApplication1.Models;

public static class InMemoryRepo
{
    private static readonly ConcurrentBag<Approvisionnement> _approvisionnements = new();

    static InMemoryRepo()
    {
        // Seed initial data
        _approvisionnements.Add(new Approvisionnement
        {
            Reference = "APP-2023-001",
            Date = new DateTime(2023, 04, 15),
            Fournisseur = "Textiles Dakar SARL",
            NombreArticles = 3,
            MontantTotal = 750000,
            Statut = "Reçu"
        });

        _approvisionnements.Add(new Approvisionnement
        {
            Reference = "APP-2023-002",
            Date = new DateTime(2023, 04, 10),
            Fournisseur = "Mercerie Centrale",
            NombreArticles = 5,
            MontantTotal = 320000,
            Statut = "Reçu"
        });

        _approvisionnements.Add(new Approvisionnement
        {
            Reference = "APP-2023-003",
            Date = new DateTime(2023, 04, 05),
            Fournisseur = "Tissus Premium",
            NombreArticles = 2,
            MontantTotal = 450000,
            Statut = "En attente"
        });

        _approvisionnements.Add(new Approvisionnement
        {
            Reference = "APP-2023-004",
            Date = new DateTime(2023, 04, 01),
            Fournisseur = "Textiles Dakar SARL",
            NombreArticles = 4,
            MontantTotal = 680000,
            Statut = "Reçu"
        });

        _approvisionnements.Add(new Approvisionnement
        {
            Reference = "APP-2023-005",
            Date = new DateTime(2023, 03, 25),
            Fournisseur = "Mercerie Centrale",
            NombreArticles = 6,
            MontantTotal = 520000,
            Statut = "Reçu"
        });
    }

    public static IEnumerable<Approvisionnement> GetAll()
    {
        return _approvisionnements.OrderByDescending(a => a.Date).ToList();
    }

    public static void Add(Approvisionnement a)
    {
        _approvisionnements.Add(a);
    }
}

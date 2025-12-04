using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class ApprovisionnementsController : Controller
{
    private readonly ILogger<ApprovisionnementsController> _logger;

    public ApprovisionnementsController(ILogger<ApprovisionnementsController> logger)
    {
        _logger = logger;
    }

    private List<Fournisseur> GetFournisseurs()
    {
        return new List<Fournisseur>
        {
            new Fournisseur { Id = 1, Nom = "Textiles Dakar SARL" },
            new Fournisseur { Id = 2, Nom = "Mercerie Centrale" },
            new Fournisseur { Id = 3, Nom = "Tissus Premium" }
        };
    }

    private List<Article> GetArticles()
    {
        return new List<Article>
        {
            new Article { Id = 1, Nom = "Tissu Coton", PrixUnitaire = 5000 },
            new Article { Id = 2, Nom = "Tissu Polyester", PrixUnitaire = 4000 },
            new Article { Id = 3, Nom = "Tissu Soie", PrixUnitaire = 15000 },
            new Article { Id = 4, Nom = "Boutons", PrixUnitaire = 100 },
            new Article { Id = 5, Nom = "Fermetures à glissière", PrixUnitaire = 500 }
        };
    }

    public IActionResult Index(string q, string fournisseur, string article, string sort, DateTime? dateFrom, DateTime? dateTo, int page = 1, bool viewAll = false)
    {
        var approvisionnements = InMemoryRepo.GetAll().ToList();

        // Apply text search if provided (search in Reference and Fournisseur)
        if (!string.IsNullOrWhiteSpace(q))
        {
            approvisionnements = approvisionnements.Where(a => a.Reference.Contains(q, StringComparison.OrdinalIgnoreCase)
                || a.Fournisseur.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        // Apply fournisseur filter
        if (!string.IsNullOrWhiteSpace(fournisseur))
        {
            approvisionnements = approvisionnements.Where(a => a.Fournisseur == fournisseur).ToList();
        }

        // Apply date filters if provided
        if (dateFrom.HasValue)
        {
            approvisionnements = approvisionnements.Where(a => a.Date.Date >= dateFrom.Value.Date).ToList();
        }

        if (dateTo.HasValue)
        {
            approvisionnements = approvisionnements.Where(a => a.Date.Date <= dateTo.Value.Date).ToList();
        }

        // Apply sorting
        approvisionnements = sort switch
        {
            "date_asc" => approvisionnements.OrderBy(a => a.Date).ToList(),
            "montant_asc" => approvisionnements.OrderBy(a => a.MontantTotal).ToList(),
            "montant_desc" => approvisionnements.OrderByDescending(a => a.MontantTotal).ToList(),
            _ => approvisionnements.OrderByDescending(a => a.Date).ToList(),
        };

        // Pagination
        const int pageSize = 5;
        var totalItems = approvisionnements.Count;
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        page = Math.Max(1, Math.Min(page, Math.Max(1, totalPages)));

        // Pass filter values back to the view so inputs can be pre-filled
        ViewBag.DateFrom = dateFrom?.ToString("yyyy-MM-dd");
        ViewBag.DateTo = dateTo?.ToString("yyyy-MM-dd");
        ViewBag.Q = q;
        ViewBag.Fournisseur = fournisseur;
        ViewBag.Article = article;
        ViewBag.Sort = sort;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalItems = totalItems;

        if (viewAll)
        {
            ViewBag.ShowAll = true;
            return View(approvisionnements);
        }

        var paged = approvisionnements.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        ViewBag.ShowAll = false;
        return View(paged);
    }

    public IActionResult Create()
    {
        var viewModel = new CreateApprovisionnementsViewModel
        {
            Fournisseurs = GetFournisseurs(),
            Articles = GetArticles()
        };
        return View(viewModel);
    }

    [HttpPost]
    public IActionResult Create(CreateApprovisionnementsViewModel model)
    {
        // Basic validation
        if (model == null || model.ArticlesLignes == null || model.ArticlesLignes.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Veuillez ajouter au moins un article.");
            if (model != null)
            {
                model.Fournisseurs = GetFournisseurs();
                model.Articles = GetArticles();
            }
            return View(model ?? new CreateApprovisionnementsViewModel { Fournisseurs = GetFournisseurs(), Articles = GetArticles() });
        }

        // Map to Approvisionnement
        var fournisseur = GetFournisseurs().FirstOrDefault(f => f.Id == model.FournisseurId);
        var appro = new Approvisionnement
        {
            Reference = string.IsNullOrWhiteSpace(model.Reference) ? $"APP-{DateTime.Now:yyyyMMddHHmmss}" : model.Reference,
            Date = model.DateApprovisionnement,
            Fournisseur = fournisseur?.Nom ?? "-",
            NombreArticles = model.ArticlesLignes.Sum(l => l.Quantite),
            MontantTotal = model.ArticlesLignes.Sum(l => l.Quantite * l.PrixUnitaire),
            Statut = "Reçu"
        };

        InMemoryRepo.Add(appro);

        // After creation show all items so user can see the new entry immediately
        return RedirectToAction("Index", new { viewAll = true });
    }
}

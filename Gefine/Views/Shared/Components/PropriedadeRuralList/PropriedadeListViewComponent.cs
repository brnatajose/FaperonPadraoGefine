// Components/PropriedadeRuralListViewComponent.cs
using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class PropriedadeRuralListViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _context;

    public PropriedadeRuralListViewComponent(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync(
        List<PropriedadeRural> propriedades,
        Guid? associadoId = null,
        string formPrefix = "Propriedades")
    {
        // Obtém produtos diretamente do contexto
        var produtosDisponiveis = await _context.Produtos
        .Select(p => new Produto { Id = p.Id, Nome = p.Nome })
        .ToListAsync();


        var model = new PropriedadeRuralListViewModel
        {
            Propriedades = propriedades ?? new List<PropriedadeRural>(),
            AssociadoId = associadoId,
            FormPrefix = formPrefix,
            ProdutosDisponiveis = produtosDisponiveis
        };

        return View(model);
    }
}
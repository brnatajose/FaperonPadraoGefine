using Application.ViewModels;
using Core.Entities;

public class PropriedadeRuralListViewModel
{
    public List<PropriedadeRural> Propriedades { get; set; } = new();
    public Guid? AssociadoId { get; set; }
    public string FormPrefix { get; set; } = "Propriedades";
    public List<Produto> ProdutosDisponiveis { get; set; } = new();
}
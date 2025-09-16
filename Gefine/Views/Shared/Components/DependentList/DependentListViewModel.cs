using Core.Entities;

public class DependentListViewModel
{
    public List<Dependente> Dependentes { get; set; } = new();
    public Guid? AssociadoId { get; set; }
    public string FormPrefix { get; set; } = "Dependentes";
}
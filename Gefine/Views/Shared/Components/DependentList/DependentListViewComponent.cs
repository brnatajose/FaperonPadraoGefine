using Core.Entities;
using Core.Enums;
using Microsoft.AspNetCore.Mvc;

public class DependentListViewComponent : ViewComponent
{



    public IViewComponentResult Invoke(
        List<Dependente> dependentes, 
        Guid? associadoId = null,
        string formPrefix = "Dependentes")
    {

        var model = new DependentListViewModel
        {
            Dependentes = dependentes ?? new List<Dependente>(),
            AssociadoId = associadoId,
            FormPrefix = formPrefix
        };       

        return View(model);
    }
}
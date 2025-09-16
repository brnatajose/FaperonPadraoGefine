using Core.Entities;
using Core.Enums;
using Microsoft.AspNetCore.Mvc;

public class ContactListViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(
        List<Contato> contatos,
        TipoEntidade tipoEntidade,
        string formPrefix = "Contatos")
    {
        var model = new ContactListViewModel
        {
            Contatos = contatos ?? new List<Contato>(),
            TipoEntidade = tipoEntidade,
            FormPrefix = formPrefix
        };

        return View(model);
    }
}
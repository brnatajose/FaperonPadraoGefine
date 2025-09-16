// Components/AddressViewComponent.cs
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

public class EnderecoViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(
        Endereco endereco,
        string formPrefix = "Endereco",
        bool isRequired = true)
    {
        var model = new AddressViewModel
        {
            Endereco = endereco ?? new Endereco(),
            FormPrefix = formPrefix,
            IsRequired = isRequired
        };

        return View(model);
    }
}


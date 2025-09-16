using Microsoft.AspNetCore.Mvc;

namespace Web.Views.Shared.Components.MenuLateral
{
    public class MenuLateralViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var menus = new List<MenuViewModel>
        {
            new MenuViewModel
            {
                Nome = "Sindicato",
                Itens = new List<MenuItemViewModel>
                {
                    new MenuItemViewModel { Nome = "Categoria Arquivo", Action = "/Categoria/Index" },
                    new MenuItemViewModel { Nome = "Opção 2", Action = "#" }
                }
            },
            new MenuViewModel
            {
                Nome = "Relatórios",
                Itens = new List<MenuItemViewModel>
                {
                    new MenuItemViewModel { Nome = "Criar Relatório", Action = "CreateReport", Controller = "Relatorio", Area = null },
                    new MenuItemViewModel { Nome = "Exibir Relatório de Produtos", Action = "ProductsReport", Controller = "Relatorio", Area = null }
                }
            }
        };

            return View(menus);
        }
    }
}
public class MenuViewModel
{
    public string Nome { get; set; }
    public List<MenuItemViewModel> Itens { get; set; }
}

public class MenuItemViewModel
{
    public string Nome { get; set; }
    public string Action { get; set; }
    public string Controller { get; set; }
    public string Area { get; set; }
}
using Core.Entities;
using Core.Enums;

public class ContactListViewModel
{
    public List<Contato> Contatos { get; set; }
    public TipoEntidade TipoEntidade { get; set; }
    public string FormPrefix { get; set; }
}
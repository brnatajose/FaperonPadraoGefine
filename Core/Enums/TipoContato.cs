using System.ComponentModel;

namespace Core.Enums
{
    public enum TipoContato
    {
        [Description("Telefone fixo")]
        TelefoneFixo,

        [Description("Celular")]
        Celular,

        [Description("Whatsapp")]
        WhatsApp,

        [Description("E-mail")]
        Email,

        [Description("Outro")]
        Outro
    }
}
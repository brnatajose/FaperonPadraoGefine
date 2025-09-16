using System.Collections.Generic;

namespace Core.Helpers
{
    public static class MunicipioHelper
    {
        private static readonly Dictionary<string, string> SiglasMunicipiosRO = new()
        {
            { "Alta Floresta d'Oeste", "AFL" },
            { "Alto Alegre dos Parecis", "AAP" },
            { "Alto Paraíso", "APA" },
            { "Alvorada d'Oeste", "ADO" },
            { "Ariquemes", "ARI" },
            { "Buritis", "BUR" },
            { "Cabixi", "CBX" },
            { "Cacaulândia", "CCL" },
            { "Cacoal", "CAC" },
            { "Campo Novo de Rondônia", "CNR" },
            { "Candeias do Jamari", "CDJ" },
            { "Castanheiras", "CTN" },
            { "Cerejeiras", "CER" },
            { "Chupinguaia", "CPG" },
            { "Colorado do Oeste", "CDO" },
            { "Corumbiara", "CRB" },
            { "Costa Marques", "CMA" },
            { "Cujubim", "CJB" },
            { "Espigão d'Oeste", "EDO" },
            { "Governador Jorge Teixeira", "GJT" },
            { "Guajará-Mirim", "GUM" },
            { "Itapuã do Oeste", "IDO" },
            { "Jaru", "JAR" },
            { "Ji-Paraná", "JIP" },
            { "Machadinho d'Oeste", "MDO" },
            { "Ministro Andreazza", "MAN" },
            { "Mirante da Serra", "MSE" },
            { "Monte Negro", "MNE" },
            { "Nova Brasilândia d'Oeste", "NBO" },
            { "Nova Mamoré", "NMA" },
            { "Nova União", "NUN" },
            { "Novo Horizonte do Oeste", "NHO" },
            { "Ouro Preto do Oeste", "OPO" },
            { "Parecis", "PRC" },
            { "Pimenta Bueno", "PIB" },
            { "Pimenteiras do Oeste", "POE" },
            { "Porto Velho", "PVH" },
            { "Presidente Médici", "PME" },
            { "Primavera de Rondônia", "PRO" },
            { "Rio Crespo", "RCR" },
            { "Rolim de Moura", "RDM" },
            { "Santa Luzia d'Oeste", "SLO" },
            { "São Felipe d'Oeste", "SFO" },
            { "São Francisco do Guaporé", "SFG" },
            { "São Miguel do Guaporé", "SMG" },
            { "Seringueiras", "SRG" },
            { "Teixeirópolis", "TXR" },
            { "Theobroma", "THB" },
            { "Urupá", "URP" },
            { "Vale do Anari", "VDA" },
            { "Vale do Paraíso", "VDP" },
            { "Vilhena", "VIL" }
        };

        public static string ObterSigla(string nomeMunicipio)
        {
            if (string.IsNullOrWhiteSpace(nomeMunicipio))
                return "XX";

            return SiglasMunicipiosRO.TryGetValue(nomeMunicipio.Trim(), out var sigla)
                ? sigla
                : "XX";
        }
    }
}

// Controllers/FreteController.cs
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace MinhaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FreteController : ControllerBase
    {
        public class FreteRequest
        {
            public string NomeProduto { get; set; }
            public double PesoKg { get; set; }
            public double AlturaCm { get; set; }
            public double LarguraCm { get; set; }
            public double ComprimentoCm { get; set; }
            public string UF { get; set; }
        }

        private const double TAXA_POR_CM3 = 0.01; // R$ por cm³
        private static readonly Dictionary<string, double> TAXAS_ESTADO = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            { "SP", 50.0 },
            { "RJ", 60.0 },
            { "MG", 55.0 }
        };

        // POST api/frete
        [HttpPost]
        public IActionResult CalcularFrete([FromBody] FreteRequest req)
        {
            if (req == null) return BadRequest("Requisição inválida.");
            if (req.AlturaCm <= 0 || req.LarguraCm <= 0 || req.ComprimentoCm <= 0) return BadRequest("Dimensões devem ser maiores que zero.");
            if (string.IsNullOrWhiteSpace(req.UF) || req.UF.Length != 2) return BadRequest("UF inválida. Deve ter 2 caracteres.");

            double volume = req.AlturaCm * req.LarguraCm * req.ComprimentoCm; // cm³
            double valorVolume = Math.Round(volume * TAXA_POR_CM3, 2);

            double taxaEstado = TAXAS_ESTADO.ContainsKey(req.UF.ToUpper()) ? TAXAS_ESTADO[req.UF.ToUpper()] : 70.0;

            double valorFrete = Math.Round(valorVolume + taxaEstado, 2);

            return Ok(new
            {
                req.NomeProduto,
                Volume_cm3 = Math.Round(volume, 2),
                Valor_por_volume = valorVolume,
                Taxa_por_estado = taxaEstado,
                Valor_frete_total = valorFrete
            });
        }
    }
}
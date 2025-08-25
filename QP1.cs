// Controllers/PessoaController.cs
using Microsoft.AspNetCore.Mvc;
using System;

namespace MinhaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoaController : ControllerBase
    {
        public class PessoaDto
        {
            public string Nome { get; set; }
            public double Peso { get; set; } // kg
            public double Altura { get; set; } // metros
        }

        // POST api/pessoa/calcular-imc
        [HttpPost("calcular-imc")]
        public IActionResult CalcularImc([FromBody] PessoaDto pessoa)
        {
            if (pessoa == null) return BadRequest("Dados da pessoa não podem ser nulos.");
            if (pessoa.Peso <= 0 || pessoa.Altura <= 0) return BadRequest("Peso e altura devem ser maiores que zero.");

            double imc = pessoa.Peso / (pessoa.Altura * pessoa.Altura);
            imc = Math.Round(imc, 2);

            return Ok(new { pessoa.Nome, IMC = imc });
        }

        // GET api/pessoa/consulta-tabela-imc/{imc}
        [HttpGet("consulta-tabela-imc/{imc}")]
        public IActionResult ConsultaTabelaImc(double imc)
        {
            if (imc <= 0) return BadRequest("IMC deve ser maior que zero.");

            string descricao;
            if (imc < 18.5) descricao = "Abaixo do peso";
            else if (imc < 25) descricao = "Peso normal";
            else if (imc < 30) descricao = "Sobrepeso";
            else if (imc < 35) descricao = "Obesidade grau I";
            else if (imc < 40) descricao = "Obesidade grau II";
            else descricao = "Obesidade grau III";

            return Ok(new { IMC = Math.Round(imc, 2), Descricao = descricao });
        }
    }
}
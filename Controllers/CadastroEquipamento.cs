using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ValeAtivos324118333.Data;
using ValeAtivos324118333.Models;

namespace ValeAtivos324118333.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CadastroEquipamento : ControllerBase
    {
        private readonly AppDbContext _context;
        public CadastroEquipamento(AppDbContext context) => _context = context;

        [HttpGet]
            public IActionResult Get()
            {
                var equipamentos = _context.Equipamentos.ToList();
                return Ok(equipamentos);

            }
        
        [HttpGet("{id}")]
            public IActionResult GetById(int id)
            {
                var equipamento = _context.Equipamentos.Find(id);
                if (equipamento == null)
                    return NotFound("Equipamento não encontrado");
                return Ok(equipamento);
            }


        [HttpPost]
            public IActionResult CriarEquipamento([FromBody] Equipamento equipamento)
            {
                _context.Equipamentos.Add(equipamento);
                _context.SaveChanges();
                return Ok("Equipamento cadastrado com sucesso");
            }
        
        [HttpPatch("{id}")]
        public IActionResult Patch(int id, string novaLocalizacao){
            
            var equipamento = _context.Equipamentos.Find(id);
            if (equipamento == null)
                return NotFound("Equipamento não encontrado");

            equipamento.Localizacao = novaLocalizacao;
            _context.SaveChanges();
            return Ok("Localização do equipamento atualizada com sucesso");
        }


    [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var equipamento = _context.Equipamentos.Find(id);
            if (equipamento == null)
            {
                return NotFound();
            }

            _context.Equipamentos.Remove(equipamento);
            _context.SaveChanges();
            return Ok("Equipamento removido com sucesso");
        }

    }    
}   
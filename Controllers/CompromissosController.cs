using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgendaAPI.Models;
using AgendaAPI.DTOs;
using AgendaAPI.Repositories;

namespace AgendaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompromissosController : ControllerBase
    {
        private readonly ICompromissoRepository _repository;

        public CompromissosController(ICompromissoRepository repository)
        {
            _repository = repository;
        }

        // GET: api/compromissos
        [HttpGet]
        public async Task<ActionResult> GetCompromissos(
            [FromQuery] int pagina = 1, 
            [FromQuery] int itensPorPagina = 10)
        {
            var paginacao = new PaginacaoDTO 
            { 
                Pagina = pagina, 
                ItensPorPagina = itensPorPagina 
            };
            
            // Validação simples
            if (paginacao.Pagina < 1) paginacao.Pagina = 1;
            if (paginacao.ItensPorPagina < 1 || paginacao.ItensPorPagina > 100) 
                paginacao.ItensPorPagina = 10;

            try
            {
                var compromissos = await _repository.GetAllAsync(paginacao);
                var total = await _repository.GetTotalCountAsync();

                var response = new
                {
                    Dados = compromissos,
                    PaginaAtual = paginacao.Pagina,
                    ItensPorPagina = paginacao.ItensPorPagina,
                    TotalItens = total,
                    TotalPaginas = (int)Math.Ceiling(total / (double)paginacao.ItensPorPagina)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor", erro = ex.Message });
            }
        }

        // GET: api/compromissos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Compromisso>> GetCompromisso(int id)
        {
            try
            {
                var compromisso = await _repository.GetByIdAsync(id);

                if (compromisso == null)
                {
                    return NotFound(new { mensagem = $"Compromisso com ID {id} não encontrado" });
                }

                return Ok(compromisso);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno no servidor", erro = ex.Message });
            }
        }

        // POST: api/compromissos
        [HttpPost]
        public async Task<ActionResult<Compromisso>> PostCompromisso([FromBody] Compromisso compromisso)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Validações adicionais
                if (string.IsNullOrWhiteSpace(compromisso.Titulo))
                    return BadRequest(new { mensagem = "O título é obrigatório" });
                
                if (compromisso.DataHora < DateTime.Now)
                    return BadRequest(new { mensagem = "A data/hora não pode ser no passado" });

                // Garante que a data de criação está correta
                compromisso.DataCriacao = DateTime.Now;
                compromisso.Concluido = false;

                var compromissoCriado = await _repository.CreateAsync(compromisso);

                return CreatedAtAction(nameof(GetCompromisso), 
                    new { id = compromissoCriado.Id }, 
                    compromissoCriado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao criar compromisso", erro = ex.Message });
            }
        }

        // PUT: api/compromissos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCompromisso(int id, [FromBody] Compromisso compromisso)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != compromisso.Id)
            {
                return BadRequest(new { mensagem = "ID do compromisso não corresponde" });
            }

            try
            {
                var existe = await _repository.ExistsAsync(id);
                if (!existe)
                {
                    return NotFound(new { mensagem = $"Compromisso com ID {id} não encontrado" });
                }

                await _repository.UpdateAsync(compromisso);
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _repository.ExistsAsync(id))
                {
                    return NotFound();
                }
                else
                {
                    return StatusCode(500, new { mensagem = "Erro de concorrência ao atualizar compromisso" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao atualizar compromisso", erro = ex.Message });
            }
        }

        // DELETE: api/compromissos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompromisso(int id)
        {
            try
            {
                var existe = await _repository.ExistsAsync(id);
                if (!existe)
                {
                    return NotFound(new { mensagem = $"Compromisso com ID {id} não encontrado" });
                }

                await _repository.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao excluir compromisso", erro = ex.Message });
            }
        }

        // PATCH: api/compromissos/5/concluir
        [HttpPatch("{id}/concluir")]
        public async Task<IActionResult> ConcluirCompromisso(int id)
        {
            try
            {
                var compromisso = await _repository.GetByIdAsync(id);
                if (compromisso == null)
                {
                    return NotFound(new { mensagem = $"Compromisso com ID {id} não encontrado" });
                }

                compromisso.Concluido = true;
                compromisso.DataAtualizacao = DateTime.Now;

                await _repository.UpdateAsync(compromisso);

                return Ok(new { 
                    mensagem = "Compromisso marcado como concluído",
                    compromisso = new {
                        compromisso.Id,
                        compromisso.Titulo,
                        compromisso.Concluido,
                        compromisso.DataAtualizacao
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao concluir compromisso", erro = ex.Message });
            }
        }

        // GET: api/compromissos/proximos
        [HttpGet("proximos")]
        public async Task<ActionResult<IEnumerable<Compromisso>>> GetProximosCompromissos()
        {
            try
            {
                var todosCompromissos = await _repository.GetAllAsync(new PaginacaoDTO { 
                    Pagina = 1, 
                    ItensPorPagina = 1000 
                });
                
                var proximos = todosCompromissos
                    .Where(c => c.DataHora >= DateTime.Now && !c.Concluido)
                    .OrderBy(c => c.DataHora)
                    .Take(5);

                return Ok(proximos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar próximos compromissos", erro = ex.Message });
            }
        }

        // GET: api/compromissos/filtrar
        [HttpGet("filtrar")]
        public async Task<ActionResult<IEnumerable<Compromisso>>> FiltrarCompromissos(
            [FromQuery] DateTime? dataInicio,
            [FromQuery] DateTime? dataFim,
            [FromQuery] bool? concluido)
        {
            try
            {
                var todosCompromissos = await _repository.GetAllAsync(new PaginacaoDTO { 
                    Pagina = 1, 
                    ItensPorPagina = 1000 
                });

                var query = todosCompromissos.AsQueryable();

                if (dataInicio.HasValue)
                {
                    query = query.Where(c => c.DataHora >= dataInicio.Value);
                }

                if (dataFim.HasValue)
                {
                    query = query.Where(c => c.DataHora <= dataFim.Value);
                }

                if (concluido.HasValue)
                {
                    query = query.Where(c => c.Concluido == concluido.Value);
                }

                var resultados = query.OrderBy(c => c.DataHora).ToList();
                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao filtrar compromissos", erro = ex.Message });
            }
        }
    }
}
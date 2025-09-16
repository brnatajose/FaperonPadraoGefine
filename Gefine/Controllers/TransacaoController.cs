using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Web.Helpers;
using Core.Enums;
using System.Globalization;

namespace Web.Controllers
{
    [Authorize(Policy = "PodeEditarFinanceiro")]
    public class TransacaoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Usuario> _userManager;
        private readonly ILogger<TransacaoController> _logger;

        public TransacaoController(
            ApplicationDbContext context,
            UserManager<Usuario> userManager,
            ILogger<TransacaoController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Transacao
        public async Task<IActionResult> Index()
        {
            try
            {
                var sindicatoId = (await GetCurrentUserAsync()).SindicatoId;
                if (sindicatoId == Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction("Index", "Home");
                }

                var transacoes = await _context.Transacoes
                    .Where(t => t.CodigoSindicato == sindicatoId)
                    .Include(t => t.ContaBancaria)
                    .Include(t => t.Sindicato)
                    .OrderByDescending(t => t.DataCriacao)
                    .AsNoTracking()
                    .ToListAsync();

                return View(transacoes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar transações");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar as transações.";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: Transacao/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                var sindicatoId = (await GetCurrentUserAsync()).SindicatoId;
                if (sindicatoId == Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction(nameof(Index));
                }

                var transacao = await _context.Transacoes
                    .Include(t => t.ContaBancaria)
                    .Include(t => t.Sindicato)
                    .FirstOrDefaultAsync(t => t.Id == id && t.CodigoSindicato == sindicatoId);

                if (transacao == null)
                {
                    TempData["ErrorMessage"] = "Transação não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                return View(transacao);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao exibir detalhes da transação ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao exibir os detalhes da transação.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Transacao/Create

        public async Task<IActionResult> Create()
        {
            try
            {
                var sindicatoId = (await GetCurrentUserAsync()).SindicatoId;

                if (sindicatoId == Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction(nameof(Index));
                }

                var model = new Transacao
                {
                    DataPagamento = DateTime.Today,
                    CodigoSindicato = sindicatoId,
                };

                await CarregarViewBags(sindicatoId);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar formulário de criação de transação");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar o formulário.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Transacao/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Transacao transacao)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (user.SindicatoId == Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction(nameof(Index));
                }

                // Aproveita o model binding com a cultura pt-BR
                // Não precisa de conversão adicional
                transacao.CodigoSindicato = user.SindicatoId;

                if (ModelState.IsValid)
                {
                    transacao.Id = Guid.NewGuid();
                    _context.Add(transacao);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Transação cadastrada com sucesso!";
                    return RedirectToAction(nameof(Details), new { id = transacao.Id });
                }

                await CarregarViewBags(user.SindicatoId);
                return View(transacao);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar transação");
                TempData["ErrorMessage"] = "Ocorreu um erro ao criar a transação.";

                var user = await GetCurrentUserAsync();
                if (user.SindicatoId != Guid.Empty)
                {
                    await CarregarViewBags(user.SindicatoId);
                }

                return View(transacao);
            }
        }        // GET: Transacao/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var sindicatoId = (await GetCurrentUserAsync()).SindicatoId;
                if (sindicatoId == Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction(nameof(Index));
                }

                var transacao = await _context.Transacoes
                    .FirstOrDefaultAsync(t => t.Id == id && t.CodigoSindicato == sindicatoId);

                if (transacao == null)
                {
                    TempData["ErrorMessage"] = "Transação não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                await CarregarViewBags(sindicatoId);
                return View(transacao);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao carregar edição da transação ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar a transação para edição.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Transacao/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Transacao transacao)
        {
            if (id != transacao.Id)
            {
                TempData["ErrorMessage"] = "ID da transação não corresponde.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var user = await GetCurrentUserAsync();
                if (user.SindicatoId == Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction(nameof(Index));
                }

                transacao.CodigoSindicato = user.SindicatoId;

                if (ModelState.IsValid)
                {
                    var existingTransacao = await _context.Transacoes
                        .FirstOrDefaultAsync(t => t.Id == id && t.CodigoSindicato == user.SindicatoId);

                    if (existingTransacao == null)
                    {
                        TempData["ErrorMessage"] = "Transação não encontrada.";
                        return RedirectToAction(nameof(Index));
                    }

                    _context.Entry(existingTransacao).CurrentValues.SetValues(transacao);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Transação atualizada com sucesso!";
                    return RedirectToAction(nameof(Details), new { id = transacao.Id });
                }

                await CarregarViewBags(user.SindicatoId);
                return View(transacao);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!TransacaoExists(transacao.Id))
                {
                    TempData["ErrorMessage"] = "Transação não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogError(ex, $"Conflito de concorrência ao editar transação ID: {id}");
                ModelState.AddModelError("", "Os dados foram modificados por outro usuário. Recarregue a página e tente novamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao editar transação ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao editar a transação.";
            }

            var currentUser = await GetCurrentUserAsync();
            if (currentUser.SindicatoId != Guid.Empty)
            {
                await CarregarViewBags(currentUser.SindicatoId);
            }

            return View(transacao);
        }

        // GET: Transacao/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var sindicatoId = (await GetCurrentUserAsync()).SindicatoId;
                if (sindicatoId == Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction(nameof(Index));
                }

                var transacao = await _context.Transacoes
                    .Include(t => t.ContaBancaria)
                    .FirstOrDefaultAsync(t => t.Id == id && t.CodigoSindicato == sindicatoId);

                if (transacao == null)
                {
                    TempData["ErrorMessage"] = "Transação não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                return View(transacao);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao carregar exclusão da transação ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar a transação para exclusão.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Transacao/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                var sindicatoId = (await GetCurrentUserAsync()).SindicatoId;
                if (sindicatoId != Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction(nameof(Index));
                }

                var transacao = await _context.Transacoes
                    .FirstOrDefaultAsync(t => t.Id == id && t.CodigoSindicato == sindicatoId);

                if (transacao == null)
                {
                    TempData["ErrorMessage"] = "Transação não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Transacoes.Remove(transacao);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Transação excluída com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, $"Erro ao excluir transação ID: {id}");
                TempData["ErrorMessage"] = "Não foi possível excluir a transação. Ela pode estar sendo referenciada por outros registros.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro inesperado ao excluir transação ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro inesperado ao excluir a transação.";
            }

            return RedirectToAction(nameof(Delete), new { id });
        }

        private bool TransacaoExists(Guid id)
        {
            return _context.Transacoes.Any(e => e.Id == id);
        }

        private async Task<Usuario> GetCurrentUserAsync()
        {
            return await _userManager.GetUserAsync(User);
        }

        private async Task CarregarViewBags(Guid sindicatoId)
        {
            // Carregar os enums para o ViewBag
            ViewBag.TipoTransacao = EnumHelper.GetEnumSelectListWithDescriptions<TipoTransacao>();
            ViewBag.FormaPagamento = EnumHelper.GetEnumSelectListWithDescriptions<FormaPagamento>();

            // Carregar as contas bancárias sem tentar formatar a string diretamente na consulta
            var contas = await _context.ContasBancarias
                .Where(c => c.SindicatoId == sindicatoId)
                .OrderBy(c => c.Descricao)
                .ToListAsync();

            // Agora formatar as strings em memória (cliente)
            var contasFormatadas = contas.Select(c => new
            {
                c.Id,
                DescricaoCompleta = $"Ag: {c.Agencia} CC: {c.NumeroConta} - {c.Descricao}"
            }).ToList();

            // Carregar o SelectList com as contas formatadas
            ViewBag.ContaBancariaId = new SelectList(contasFormatadas, "Id", "DescricaoCompleta");
        }
    }
}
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

namespace Web.Controllers
{
    
    [Authorize(Policy = "PodeEditarFinanceiro")]

    public class ContaBancariaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Usuario> _userManager;
        private readonly ILogger<ContaBancariaController> _logger;

        public ContaBancariaController(
            ApplicationDbContext context,
            UserManager<Usuario> userManager,
            ILogger<ContaBancariaController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: ContaBancaria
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

                var contas = await _context.ContasBancarias
                    .Where(c => c.SindicatoId == sindicatoId)
                    .Include(c => c.Sindicato)
                    .OrderBy(c => c.Descricao)
                    .AsNoTracking()
                    .ToListAsync();

                return View(contas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar contas bancárias");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar as contas bancárias.";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: ContaBancaria/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                var sindicatoId = (await GetCurrentUserAsync()).SindicatoId;
                if (sindicatoId != Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction(nameof(Index));
                }

                var contaBancaria = await _context.ContasBancarias
                    .Include(c => c.Sindicato)
                    .FirstOrDefaultAsync(c => c.Id == id && c.SindicatoId == sindicatoId);

                if (contaBancaria == null)
                {
                    TempData["ErrorMessage"] = "Conta bancária não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                return View(contaBancaria);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao exibir detalhes da conta bancária ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao exibir os detalhes da conta bancária.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: ContaBancaria/Create
        public IActionResult Create()
        {
            try
            {
                var model = new ContaBancaria();
                ViewBag.TipoConta = EnumHelper.GetEnumSelectListWithDescriptions<TipoConta>();
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar formulário de criação de conta bancária");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar o formulário.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: ContaBancaria/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContaBancaria contaBancaria)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (user.SindicatoId == Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction(nameof(Index));
                }

                contaBancaria.SindicatoId = user.SindicatoId;

                if (ModelState.IsValid)
                {
                    contaBancaria.Id = Guid.NewGuid();
                    _context.Add(contaBancaria);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Conta bancária criada com sucesso!";
                    return RedirectToAction(nameof(Details), new { id = contaBancaria.Id });
                }

                ViewBag.TipoConta = EnumHelper.GetEnumSelectListWithDescriptions<TipoConta>();
                return View(contaBancaria);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar conta bancária");
                TempData["ErrorMessage"] = "Ocorreu um erro ao criar a conta bancária.";
                ViewBag.TipoConta = EnumHelper.GetEnumSelectListWithDescriptions<TipoConta>();
                return View(contaBancaria);
            }
        }

        // GET: ContaBancaria/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var sindicatoId = (await GetCurrentUserAsync()).SindicatoId;
                if (sindicatoId != Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction(nameof(Index));
                }

                var contaBancaria = await _context.ContasBancarias
                    .FirstOrDefaultAsync(c => c.Id == id && c.SindicatoId == sindicatoId);

                if (contaBancaria == null)
                {
                    TempData["ErrorMessage"] = "Conta bancária não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.TipoConta = EnumHelper.GetEnumSelectListWithDescriptions<TipoConta>();
                return View(contaBancaria);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao carregar edição da conta bancária ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar a conta bancária para edição.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: ContaBancaria/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ContaBancaria contaBancaria)
        {
            if (id != contaBancaria.Id)
            {
                TempData["ErrorMessage"] = "ID da conta bancária não corresponde.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var user = await GetCurrentUserAsync();
                if (user.SindicatoId != Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction(nameof(Index));
                }

                contaBancaria.SindicatoId = user.SindicatoId;

                if (ModelState.IsValid)
                {
                    var existingConta = await _context.ContasBancarias
                        .FirstOrDefaultAsync(c => c.Id == id && c.SindicatoId == user.SindicatoId);

                    if (existingConta == null)
                    {
                        TempData["ErrorMessage"] = "Conta bancária não encontrada.";
                        return RedirectToAction(nameof(Index));
                    }

                    existingConta.Descricao = contaBancaria.Descricao;
                    existingConta.TipoConta = contaBancaria.TipoConta;
                    existingConta.Banco = contaBancaria.Banco;
                    existingConta.Agencia = contaBancaria.Agencia;
                    existingConta.NumeroConta = contaBancaria.NumeroConta;

                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Conta bancária atualizada com sucesso!";
                    return RedirectToAction(nameof(Details), new { id = contaBancaria.Id });
                }

                ViewBag.TipoConta = EnumHelper.GetEnumSelectListWithDescriptions<TipoConta>();
                return View(contaBancaria);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!ContaBancariaExists(contaBancaria.Id))
                {
                    TempData["ErrorMessage"] = "Conta bancária não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogError(ex, $"Conflito de concorrência ao editar conta bancária ID: {id}");
                ModelState.AddModelError("", "Os dados foram modificados por outro usuário. Recarregue a página e tente novamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao editar conta bancária ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao editar a conta bancária.";
            }

            ViewBag.TipoConta = EnumHelper.GetEnumSelectListWithDescriptions<TipoConta>();
            return View(contaBancaria);
        }

        // GET: ContaBancaria/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var sindicatoId = (await GetCurrentUserAsync()).SindicatoId;
                if (sindicatoId != Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Usuário não vinculado a um sindicato.";
                    return RedirectToAction(nameof(Index));
                }

                var contaBancaria = await _context.ContasBancarias
                    .Include(c => c.Sindicato)
                    .FirstOrDefaultAsync(c => c.Id == id && c.SindicatoId == sindicatoId);

                if (contaBancaria == null)
                {
                    TempData["ErrorMessage"] = "Conta bancária não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                return View(contaBancaria);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao carregar exclusão da conta bancária ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar a conta bancária para exclusão.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: ContaBancaria/Delete/5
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

                var contaBancaria = await _context.ContasBancarias
                    .FirstOrDefaultAsync(c => c.Id == id && c.SindicatoId == sindicatoId);

                if (contaBancaria == null)
                {
                    TempData["ErrorMessage"] = "Conta bancária não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                _context.ContasBancarias.Remove(contaBancaria);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Conta bancária excluída com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, $"Erro ao excluir conta bancária ID: {id}");
                TempData["ErrorMessage"] = "Não foi possível excluir a conta bancária. Ela pode estar sendo referenciada por outros registros.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro inesperado ao excluir conta bancária ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro inesperado ao excluir a conta bancária.";
            }

            return RedirectToAction(nameof(Delete), new { id });
        }

        private bool ContaBancariaExists(Guid id)
        {
            return _context.ContasBancarias.Any(e => e.Id == id);
        }

        private async Task<Usuario> GetCurrentUserAsync()
        {
            return await _userManager.GetUserAsync(User);
        }
    }
}
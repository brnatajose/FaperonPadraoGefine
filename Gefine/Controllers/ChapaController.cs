using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Core.Entities;
using Infrastructure.Data;
using Web.Helpers;
using Core.Enums;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;

namespace Web.Controllers
{
    [Authorize(Policy = "AdminOrFaperon")]

    public class ChapaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ChapaController> _logger;

        public ChapaController(ApplicationDbContext context, ILogger<ChapaController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Chapa
        public async Task<IActionResult> Index()
        {
            try
            {
                var chapas = await _context.Chapas
                    .Include(c => c.Sindicato)
                    .Include(c => c.Integrantes)
                    .OrderBy(c => c.NomeChapa)
                    .AsNoTracking()
                    .ToListAsync();

                return View(chapas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar lista de chapas");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar a lista de chapas.";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: Chapa/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                var chapa = await _context.Chapas
                    .Include(c => c.Sindicato)
                    .Include(c => c.Integrantes)
                        .ThenInclude(i => i.Contatos)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (chapa == null)
                {
                    TempData["ErrorMessage"] = "Chapa não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                return View(chapa);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao exibir detalhes da chapa ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao exibir os detalhes da chapa.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Chapa/Create
        public async Task<IActionResult> Create()
        {
            try
            {
                await CarregarViewBags();
                return View(new Chapa { Integrantes = new List<Integrante> { new Integrante() } });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar formulário de criação de chapa");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar o formulário.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Chapa/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Chapa chapa)
        {
            try
            {
                ModelState.Remove("Integrantes.Chapa");
                ModelState.Remove("Sindicato");

                if (ModelState.IsValid)
                {
                    using var transaction = await _context.Database.BeginTransactionAsync();

                    try
                    {
                        chapa.Id = Guid.NewGuid();
                        chapa.DataCriacao = DateTime.Now;

                        // Processa integrantes
                        if (chapa.Integrantes != null && chapa.Integrantes.Any())
                        {
                            chapa.Integrantes = chapa.Integrantes
                                .Where(i => !string.IsNullOrWhiteSpace(i.Nome))
                                .ToList();

                            foreach (var integrante in chapa.Integrantes)
                            {
                                integrante.Id = Guid.NewGuid();
                                integrante.ChapaId = chapa.Id;
                                integrante.DataCriacao = DateTime.Now;
                            }
                        }

                        _context.Add(chapa);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        TempData["SuccessMessage"] = "Chapa criada com sucesso!";
                        return RedirectToAction(nameof(Details), new { id = chapa.Id });
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        _logger.LogError(ex, "Erro durante transação ao criar chapa");
                        throw;
                    }
                }

                await CarregarViewBags(chapa.SindicatoId);
                return View(chapa);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Erro ao salvar nova chapa");
                ModelState.AddModelError("", "Não foi possível salvar a chapa. Verifique os dados e tente novamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao criar chapa");
                TempData["ErrorMessage"] = "Ocorreu um erro inesperado ao criar a chapa.";
            }

            await CarregarViewBags(chapa.SindicatoId);
            return View(chapa);
        }

        // GET: Chapa/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var chapa = await _context.Chapas
                    .Include(c => c.Integrantes)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (chapa == null)
                {
                    TempData["ErrorMessage"] = "Chapa não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                await CarregarViewBags(chapa.SindicatoId);
                return View(chapa);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao carregar edição da chapa ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar a chapa para edição.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Chapa/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Chapa chapa)
        {
            if (id != chapa.Id)
            {
                TempData["ErrorMessage"] = "ID da chapa não corresponde.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (ModelState.IsValid)
                {
                    var existingChapa = await _context.Chapas
                        .Include(c => c.Integrantes)
                        .FirstOrDefaultAsync(c => c.Id == id);

                    if (existingChapa == null)
                    {
                        TempData["ErrorMessage"] = "Chapa não encontrada.";
                        return RedirectToAction(nameof(Index));
                    }

                    using var transaction = await _context.Database.BeginTransactionAsync();

                    try
                    {
                        // Atualiza propriedades básicas da chapa
                        existingChapa.NomeChapa = chapa.NomeChapa;
                        existingChapa.DataEleicao = chapa.DataEleicao;
                        existingChapa.DataPosse = chapa.DataPosse;
                        existingChapa.InicioMandato = chapa.InicioMandato;
                        existingChapa.FimMandato = chapa.FimMandato;
                        existingChapa.SindicatoId = chapa.SindicatoId;
                        existingChapa.DataAtualizacao = DateTime.Now;

                        // Processa integrantes de forma segura
                        await ProcessarIntegrantesSeguro(chapa, existingChapa);

                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        TempData["SuccessMessage"] = "Chapa atualizada com sucesso!";
                        return RedirectToAction(nameof(Details), new { id = chapa.Id });
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        _logger.LogError(ex, $"Erro durante transação ao editar chapa ID: {id}");
                        throw;
                    }
                }

                await CarregarViewBags(chapa.SindicatoId);
                return View(chapa);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!await ChapaExists(chapa.Id))
                {
                    TempData["ErrorMessage"] = "Chapa não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogError(ex, $"Conflito de concorrência ao editar chapa ID: {id}");
                ModelState.AddModelError("", "Os dados foram modificados por outro usuário. Recarregue a página e tente novamente.");
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, $"Erro de banco de dados ao editar chapa ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao salvar as alterações. Verifique os dados e tente novamente.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro inesperado ao editar chapa ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro inesperado ao editar a chapa.";
            }

            await CarregarViewBags(chapa.SindicatoId);
            return View(chapa);
        }

        // GET: Chapa/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var chapa = await _context.Chapas
                    .Include(c => c.Sindicato)
                    .Include(c => c.Integrantes)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (chapa == null)
                {
                    TempData["ErrorMessage"] = "Chapa não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                return View(chapa);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao carregar exclusão da chapa ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro ao carregar a chapa para exclusão.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Chapa/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                var chapa = await _context.Chapas
                    .Include(c => c.Integrantes)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (chapa == null)
                {
                    TempData["ErrorMessage"] = "Chapa não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    // Remove os integrantes primeiro para evitar problemas de FK
                    if (chapa.Integrantes?.Any() == true)
                    {
                        _context.IntegrantesChapa.RemoveRange(chapa.Integrantes);
                        await _context.SaveChangesAsync();
                    }

                    _context.Chapas.Remove(chapa);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["SuccessMessage"] = "Chapa excluída com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, $"Erro durante transação ao excluir chapa ID: {id}");
                    throw;
                }
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, $"Erro ao excluir chapa ID: {id}");
                TempData["ErrorMessage"] = "Não foi possível excluir a chapa. Ela pode estar sendo usada como chapa eleita em um sindicato, faça primeiro a desvinculação.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro inesperado ao excluir chapa ID: {id}");
                TempData["ErrorMessage"] = "Ocorreu um erro inesperado ao excluir a chapa.";
            }

            return RedirectToAction(nameof(Delete), new { id });
        }

        private async Task<bool> ChapaExists(Guid id)
        {
            return await _context.Chapas.AnyAsync(e => e.Id == id);
        }

        private async Task CarregarViewBags(Guid? sindicatoId = null)
        {
            ViewBag.SindicatoId = new SelectList(
                await _context.Sindicatos.OrderBy(s => s.Nome).ToListAsync(),
                "Id", "Nome",
                sindicatoId);

            ViewBag.Cargos = EnumHelper.GetEnumSelectListWithDescriptions<CargoSindicato>();
        }

        private async Task ProcessarIntegrantesSeguro(Chapa chapa, Chapa existingChapa)
        {
            // Primeiro remove os integrantes que não estão mais na lista
            var integrantesParaRemover = existingChapa.Integrantes
                .Where(ei => !chapa.Integrantes.Any(i => i.Id == ei.Id && i.Id != Guid.Empty))
                .ToList();

            foreach (var integrante in integrantesParaRemover)
            {
                _context.Remove(integrante);
            }

            // Salva as remoções imediatamente para evitar conflitos de FK
            await _context.SaveChangesAsync();

            // Atualiza os existentes
            foreach (var integrante in chapa.Integrantes.Where(i => i.Id != Guid.Empty))
            {
                var existingIntegrante = existingChapa.Integrantes
                    .FirstOrDefault(i => i.Id == integrante.Id);

                if (existingIntegrante != null && !IntegrantesSaoIguais(existingIntegrante, integrante))
                {
                    existingIntegrante.Nome = integrante.Nome;
                    existingIntegrante.ChapaId = integrante.ChapaId;
                    existingIntegrante.Cargo = integrante.Cargo;
                    existingIntegrante.DataNascimento = integrante.DataNascimento;
                    existingIntegrante.CPF = integrante.CPF;
                    existingIntegrante.InscricaoEstadual = integrante.InscricaoEstadual;
                    existingIntegrante.DataAtualizacao = DateTime.Now;
                }
            }

            // Adiciona novos integrantes
            foreach (var integrante in chapa.Integrantes.Where(i => i.Id == Guid.Empty))
            {
                if (!string.IsNullOrWhiteSpace(integrante.Nome))
                {
                    integrante.Id = Guid.NewGuid();
                    integrante.ChapaId = existingChapa.Id;
                    integrante.DataCriacao = DateTime.Now;
                    existingChapa.Integrantes.Add(integrante);
                }
            }
        }

        private bool IntegrantesSaoIguais(Integrante a, Integrante b)
        {
            return a.Nome == b.Nome &&
                   a.Cargo == b.Cargo &&
                   a.DataNascimento == b.DataNascimento &&
                   a.CPF == b.CPF &&
                   a.InscricaoEstadual == b.InscricaoEstadual;
        }
    }
}
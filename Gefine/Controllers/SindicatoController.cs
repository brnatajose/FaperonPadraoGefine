using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Core.Entities;
using Core.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace Web.Controllers
{
    public class SindicatoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Usuario> _userManager;


        public SindicatoController(ApplicationDbContext context, UserManager<Usuario> userManager)
        {
            _context = context;
            _userManager = userManager;

        }

        // GET: Sindicato
        public async Task<IActionResult> Index()
        {
            // Obtém o usuário logado
            var user = await _userManager.GetUserAsync(User);

            // Verifica se o usuário é da Federação
            bool isFederacao = await _userManager.IsInRoleAsync(user, "Federacao");

            // Primeiro filtra os sindicatos
            IQueryable<Sindicato> sindicatosQuery = _context.Sindicatos
                .Include(s => s.ChapaEleita)
                .Include(s => s.Endereco);

            // Aplica filtro se não for Federação
            if (!isFederacao && user?.SindicatoId != null)
            {
                sindicatosQuery = sindicatosQuery.Where(s => s.Id == user.SindicatoId);
            }

            // Executa a query principal
            var sindicatos = await sindicatosQuery.ToListAsync();

            // Carrega os contatos separadamente (client-side)
            foreach (var sindicato in sindicatos)
            {
                await _context.Entry(sindicato)
                    .Collection(s => s.Contatos)
                    .Query()
                    .Where(c => c.TipoEntidade == TipoEntidade.Sindicato && c.EntidadeId == sindicato.Id)
                    .LoadAsync();
            }

            ViewData["IsFederacao"] = isFederacao;
            return View(sindicatos);
        }

        // GET: Sindicato/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sindicato = await _context.Sindicatos
                .Include(s => s.ChapaEleita)
                .Include(s => s.Endereco)
                .Include(s => s.Contatos.Where(c => c.TipoEntidade == TipoEntidade.Sindicato && c.SindicatoId == id))
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sindicato == null)
            {
                return NotFound();
            }

            return View(sindicato);
        }

        // GET: Sindicato/Create
        [Authorize(Roles = "Faperon")]

        public IActionResult Create()
        {
            var model = new Sindicato
            {
                Contatos = new List<Contato> { new Contato() },
                Endereco = new Endereco()
            };

            ViewBag.ChapaId = new SelectList(_context.Chapas, "Id", "NomeChapa");
            return View(model);
        }
        [Authorize(Roles = "Faperon")]

        // POST: Sindicato/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Sindicato sindicato, IFormFile logoFile)
        {
            if (ModelState.IsValid)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    // Salva o endereço primeiro
                    _context.Enderecos.Add(sindicato.Endereco);
                    await _context.SaveChangesAsync();

                    // Associa o ID do endereço ao sindicato
                    sindicato.EnderecoId = sindicato.Endereco.Id;

                    // Processa a logo se foi enviada
                    if (logoFile != null && logoFile.Length > 0)
                    {
                        sindicato.Logo = await UploadLogo(logoFile);
                    }

                    // Gera novo ID para o sindicato
                    sindicato.Id = Guid.NewGuid();
                    _context.Add(sindicato);

                    // Processa os contatos
                    if (sindicato.Contatos != null && sindicato.Contatos.Any())
                    {
                        foreach (var contato in sindicato.Contatos)
                        {
                            if (!string.IsNullOrEmpty(contato.Valor))
                            {
                                contato.Id = Guid.NewGuid();
                                contato.SindicatoId = sindicato.Id;
                                contato.EntidadeId = sindicato.Id;
                                contato.TipoEntidade = TipoEntidade.Sindicato;

                                if (string.IsNullOrEmpty(contato.Descricao))
                                {
                                    contato.Descricao = $"{contato.Tipo} do {sindicato.Nome}";
                                }

                                _context.Contatos.Add(contato);
                            }
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }

            ViewBag.ChapaId = new SelectList(_context.Chapas, "Id", "NomeChapa", sindicato.ChapaId);
            return View(sindicato);
        }
                [HttpGet]
        public IActionResult GetContatoTemplate(int index)
        {
            ViewData["Index"] = index;
            return PartialView("_ContatoTemplate", new Contato());
        }

        // GET: Sindicato/Edit/5
        [Authorize(Policy = "AdminOrFaperon")]

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sindicato = await _context.Sindicatos
                .Include(s => s.Endereco)
                .Include(s => s.Contatos.Where(c => c.SindicatoId == id))
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sindicato == null)
            {
                return NotFound();
            }

            sindicato.Contatos ??= new List<Contato>();

            // Mantém os valores do TempData para mostrar mensagens
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"];
            }
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"];
            }

            ViewBag.ChapaId = new SelectList(_context.Chapas, "Id", "NomeChapa", sindicato.ChapaId);
            return View(sindicato);
        }
        [Authorize(Policy = "AdminOrFaperon")]

        // POST: Sindicato/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Sindicato sindicato, IFormFile logoFile, List<Contato> contatos)
        {
            if (id != sindicato.Id)
                return NotFound();

            var contatosRecebidos = contatos;

            ModelState.Remove("LogoFile");
            ModelState.Remove("contatosRecebidos"); // Remove a validação automática da lista de contatos

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Por favor, corrija os erros no formulário.";
                ViewBag.ChapaId = new SelectList(_context.Chapas, "Id", "NomeChapa", sindicato.ChapaId);

                // Recarrega os contatos para mostrar na view
                sindicato.Contatos = await _context.Contatos
                    .Where(c => c.SindicatoId == sindicato.Id && c.TipoEntidade == TipoEntidade.Sindicato)
                    .ToListAsync();

                return View(sindicato);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Atualiza endereço
                _context.Update(sindicato.Endereco);

                // Processa logo
                if (logoFile != null && logoFile.Length > 0)
                {
                    sindicato.Logo = await UploadLogo(logoFile);
                }
                else if (Request.Form["removeLogo"] == "true")
                {
                    sindicato.Logo = null;
                }

                // Atualiza sindicato
                _context.Update(sindicato);

                // Obtém todos os contatos existentes no banco
                var contatosNoBanco = await _context.Contatos
                    .Where(c => c.SindicatoId == sindicato.Id && c.TipoEntidade == TipoEntidade.Sindicato)
                    .ToListAsync();

                // Processa contatos recebidos
                if (contatosRecebidos != null && contatosRecebidos.Any())
                {
                    // 1. Remove duplicatas nos contatos recebidos (mesmo Tipo e Valor)
                    contatosRecebidos = contatosRecebidos
                        .Where(c => !string.IsNullOrWhiteSpace(c.Valor))
                        .GroupBy(c => new { c.Tipo, c.Valor })
                        .Select(g => g.First())
                        .ToList();

                    // 2. Identifica contatos para remover (existem no banco mas não foram enviados)
                    var idsRecebidos = contatosRecebidos
                        .Where(c => c.Id != Guid.Empty)
                        .Select(c => c.Id)
                        .ToList();

                    var contatosParaRemover = contatosNoBanco
                        .Where(c => !idsRecebidos.Contains(c.Id))
                        .ToList();

                    _context.Contatos.RemoveRange(contatosParaRemover);

                    // 3. Processa cada contato recebido
                    foreach (var contato in contatosRecebidos)
                    {
                        

                        if (contato.Id == Guid.Empty)
                        {
                            // Verifica se já existe no banco OU já foi adicionado no contexto
                            var existeNoBancoOuContexto = contatosNoBanco.Any(c =>
                                c.Tipo == contato.Tipo &&
                                c.Valor == contato.Valor) ||
                                _context.ChangeTracker.Entries<Contato>()
                                    .Any(e => e.State == EntityState.Added &&
                                             e.Entity.Tipo == contato.Tipo &&
                                             e.Entity.Valor == contato.Valor);

                            if (!existeNoBancoOuContexto)
                            {
                                contato.Id = Guid.NewGuid();
                                contato.EntidadeId = id;
                                contato.TipoEntidade = TipoEntidade.Sindicato;
                                contato.SindicatoId = id;
                                contato.Descricao = string.IsNullOrWhiteSpace(contato.Descricao)
                                    ? $"{contato.Tipo} do {sindicato.Nome}"
                                    : contato.Descricao;
                                _context.Contatos.Add(contato);
                            }
                        }
                        else
                        {
                            // Contato existente - atualiza
                            var contatoExistente = contatosNoBanco.FirstOrDefault(c => c.Id == contato.Id);
                            if (contatoExistente != null)
                            {
                                contatoExistente.Tipo = contato.Tipo;
                                contatoExistente.Valor = contato.Valor;
                                contatoExistente.Descricao = string.IsNullOrWhiteSpace(contato.Descricao)
                                    ? $"{contato.Tipo} do {sindicato.Nome}"
                                    : contato.Descricao;
                                _context.Update(contatoExistente);
                            }
                        }
                    }
                }
                else
                {
                    // Se nenhum contato foi recebido, remove todos existentes
                    _context.Contatos.RemoveRange(contatosNoBanco);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Recarrega os contatos atualizados para mostrar na view
                sindicato.Contatos = await _context.Contatos
                    .Where(c => c.SindicatoId == sindicato.Id && c.TipoEntidade == TipoEntidade.Sindicato)
                    .ToListAsync();

                TempData["SuccessMessage"] = "Sindicato atualizado com sucesso!";
                return View(sindicato);
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                if (!SindicatoExists(sindicato.Id))
                {
                    return NotFound();
                }

                // Recarrega os contatos em caso de erro
                sindicato.Contatos = await _context.Contatos
                    .Where(c => c.SindicatoId == sindicato.Id && c.TipoEntidade == TipoEntidade.Sindicato)
                    .ToListAsync();

                TempData["ErrorMessage"] = "Ocorreu um erro ao salvar. O registro foi modificado por outro usuário.";
                return View(sindicato);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                // Recarrega os contatos em caso de erro
                sindicato.Contatos = await _context.Contatos
                    .Where(c => c.SindicatoId == sindicato.Id && c.TipoEntidade == TipoEntidade.Sindicato)
                    .ToListAsync();

                TempData["ErrorMessage"] = $"Ocorreu um erro: {ex.Message}";
                return View(sindicato);
            }
        }
        [Authorize(Policy = "AdminOrFaperon")]

        // POST: Sindicato/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                var sindicato = await _context.Sindicatos
                    .Include(s => s.Endereco)
                    .Include(s => s.Contatos)
                    .Include(s => s.ContasBancarias)
                    .Include(s => s.Associados)
                    .Include(s => s.Colaboradores)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (sindicato == null)
                {
                    return NotFound();
                }

                // Check for critical dependencies first
                if (sindicato.Associados?.Any(a => a.Ativo) == true)
                {
                    TempData["ErrorMessage"] = "Não é possível excluir o sindicato pois existem associados ativos vinculados.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                // Remove related entities in proper order
                if (sindicato.ContasBancarias?.Any() == true)
                {
                    _context.ContasBancarias.RemoveRange(sindicato.ContasBancarias);
                }

                if (sindicato.Colaboradores?.Any() == true)
                {
                    _context.Colaboradores.RemoveRange(sindicato.Colaboradores);
                }

                if (sindicato.Contatos?.Any() == true)
                {
                    _context.Contatos.RemoveRange(sindicato.Contatos);
                }

                if (sindicato.Endereco != null)
                {
                    _context.Enderecos.Remove(sindicato.Endereco);
                }

                _context.Sindicatos.Remove(sindicato);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Sindicato excluído com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ocorreu um erro ao tentar excluir o sindicato.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }
        private bool SindicatoExists(Guid id)
        {
            return _context.Sindicatos.Any(e => e.Id == id);
        }

        private async Task<string> UploadLogo(IFormFile logoFile)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "sindicatos");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(logoFile.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await logoFile.CopyToAsync(fileStream);
            }

            return $"/uploads/sindicatos/{uniqueFileName}";
        }
    }
}
using Application.Contracts.Auth;
using Application.Services;
using Core.Entities;
using Core.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Web.Controllers
{
    [Authorize(Policy = "PodeEditar")]

    public class AssociadoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAssociadoService _associadoService;


        public AssociadoController(ApplicationDbContext context, IAssociadoService associadoService)
        {
            _context = context;
            _associadoService = associadoService;

        }

        #region Actions Principais
        public async Task<IActionResult> Index()
        {
            var associados = await _context.Associados
                .Include(a => a.Sindicato)
                .Include(a => a.Endereco)
                .ToListAsync();
            return View(associados);
        }

        public async Task<IActionResult> Create()
        {
            await CarregarDadosView();
            return View(new Associado());
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();

            var associado = await ObterAssociadoCompleto(id.Value);
            if (associado == null) return NotFound();

            return View(associado);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var associado = await ObterAssociadoCompleto(id);
            if (associado == null) return NotFound();

            await CarregarDadosView(associado.SindicatoId);
            return View(associado);
        }
        [Authorize(Policy = "AdminOrFaperon")]

        public async Task<IActionResult> Delete(Guid id)
        {
            var associado = await _context.Associados.FindAsync(id);
            if (associado == null) return NotFound();

            return View(associado);
        }

        [HttpPost]
        public IActionResult GetContatoTemplate(int index)
        {
            ViewData["Index"] = index;
            return PartialView("_ContatoTemplate", new Contato());
        }

        #endregion

        #region Métodos HTTP Post

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Associado associado, IFormFile? fotoFile)
        {

            if (associado.NumeroFiliacao == null)
            {
                associado.NumeroFiliacao = await _associadoService.GerarNumeroFiliacaoAsync(associado.SindicatoId);

            }


            if (!ModelState.IsValid)
            {
                await CarregarDadosView();
                return View(associado);
            }

            if (await CpfExistente(associado.Cpf))
            {
                ModelState.AddModelError("Cpf", "Já existe um associado com este CPF");
                await CarregarDadosView();
                return View(associado);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {

                associado.Id = Guid.NewGuid();
                await ProcessarFoto(associado, fotoFile);

                _context.Associados.Add(associado);
                await ProcessarContatos(associado.Id, associado.Contatos?.ToList());
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                TempData["SuccessMessage"] = "Associado cadastrado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["ErrorMessage"] = "Erro ao cadastrar associado.";
                await CarregarDadosView();
                return View(associado);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Associado associado,
            IFormFile fotoFile, List<Contato> contatos,
            List<Dependente> dependentes, List<PropriedadeRural> propriedades)
        {
            if (id != associado.Id) return NotFound();

            ModelState.Remove("fotoFile");
            ModelState.Remove("contatos");
            ModelState.Remove("dependentes");
            ModelState.Remove("propriedades");

            if (!ModelState.IsValid)
            {
                await CarregarViewDataParaEdicao(id, associado);
                return View(associado);
            }

            if (await CpfExistente(associado.Cpf, id))
            {
                ModelState.AddModelError("Cpf", "Já existe um associado com este CPF");
                await CarregarViewDataParaEdicao(id, associado);
                return View(associado);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var associadoExistente = await _context.Associados
                    .Include(a => a.Endereco)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (associadoExistente == null) return NotFound();

                _context.Entry(associadoExistente).CurrentValues.SetValues(associado);
                await ProcessarEndereco(associadoExistente, associado.Endereco);
                await ProcessarFoto(associadoExistente, fotoFile);

                await ProcessarContatos(id, contatos);
                await ProcessarDependentes(id, dependentes);
                await ProcessarPropriedades(id, propriedades);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Associado atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await transaction.RollbackAsync();
                return await TratarConcorrencia(ex, id, associado);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["ErrorMessage"] = $"Erro ao atualizar associado: {ex.Message}";
                await CarregarViewDataParaEdicao(id, associado);
                return View(associado);
            }
        }
        [Authorize(Policy = "AdminOrFaperon")]

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var associado = await _context.Associados.FindAsync(id);
            if (associado == null) return NotFound();

            try
            {
                _context.Associados.Remove(associado);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Associado removido com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["ErrorMessage"] = "Erro ao remover associado.";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }

        #endregion

        #region Métodos Privados - Processamento de Dados

        private async Task<Associado> ObterAssociadoCompleto(Guid id)
        {
            return await _context.Associados
                .Include(a => a.Sindicato)
                .Include(a => a.Endereco)
                .Include(a => a.Contatos.Where(c => c.TipoEntidade == TipoEntidade.Associado))
                .Include(a => a.Dependentes)
                .Include(a => a.Propriedades)
                    .ThenInclude(p => p.Endereco)
                .Include(a => a.Propriedades)
                    .ThenInclude(p => p.ProdutosCultivados)
                        .ThenInclude(pp => pp.Produto)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        private async Task ProcessarEndereco(Associado associado, Endereco enderecoRecebido)
        {
            if (enderecoRecebido != null)
            {
                if (associado.Endereco == null)
                {
                    // Novo endereço - criar com novo ID
                    enderecoRecebido.Id = Guid.NewGuid();
                    _context.Enderecos.Add(enderecoRecebido);
                    associado.Endereco = enderecoRecebido;
                }
                else
                {
                    // Atualizar endereço existente apenas se houver modificações
                    var enderecoExistente = await _context.Enderecos.FindAsync(associado.Endereco.Id);
                    if (enderecoExistente != null)
                    {
                        // Verificar se houve alterações
                        if (EnderecoFoiModificado(enderecoExistente, enderecoRecebido))
                        {
                            // Copiar apenas as propriedades modificadas (exceto ID)
                            _context.Entry(enderecoExistente).CurrentValues.SetValues(enderecoRecebido);
                            // Garantir que o ID original seja mantido
                            enderecoExistente.Id = associado.Endereco.Id;
                        }
                        // Se não houve modificações, não faz nada
                    }
                }
            }
            else if (associado.Endereco != null)
            {
                // Remover endereço existente
                var enderecoParaRemover = await _context.Enderecos.FindAsync(associado.Endereco.Id);
                if (enderecoParaRemover != null)
                {
                    _context.Enderecos.Remove(enderecoParaRemover);
                }
                associado.Endereco = null;
            }
        }

        // Método auxiliar para verificar se o endereço foi modificado
        private bool EnderecoFoiModificado(Endereco existente, Endereco recebido)
        {
            bool teste = existente.Logradouro != recebido.Logradouro ||
                   existente.Numero != recebido.Numero ||
                   existente.Complemento != recebido.Complemento ||
                   existente.Bairro != recebido.Bairro ||
                   existente.Cidade != recebido.Cidade ||
                   existente.Estado != recebido.Estado ||
                   existente.Cep.Trim() != recebido.Cep.Trim();

            return teste;
        }
        private async Task ProcessarFoto(Associado associado, IFormFile fotoFile)
        {
            if (fotoFile != null && fotoFile.Length > 0)
            {
                associado.Foto = await UploadArquivo(fotoFile, "associados");
            }
            else if (Request.Form["removeFoto"] == "true")
            {
                associado.Foto = null;
            }
        }

        private async Task ProcessarContatos(Guid associadoId, List<Contato> contatosRecebidos)
        {
            if (contatosRecebidos == null) return;

            var contatosNoBanco = await _context.Contatos
                .Where(c => c.AssociadoId == associadoId && c.TipoEntidade == TipoEntidade.Associado)
                .ToListAsync();

            // Remover contatos excluídos
            var contatosParaRemover = contatosNoBanco
                .Where(c => !contatosRecebidos.Any(r => r.Id == c.Id && r.Id != Guid.Empty))
                .ToList();
            _context.Contatos.RemoveRange(contatosParaRemover);

            foreach (var contato in contatosRecebidos)
            {
                contato.AssociadoId = associadoId;
                contato.TipoEntidade = TipoEntidade.Associado;

                if (contato.Id == Guid.Empty)
                {
                    if (!await ContatoExistente(associadoId, contato.Tipo, contato.Valor))
                    {
                        contato.Id = Guid.NewGuid();
                        _context.Contatos.Add(contato);
                    }
                }
                else
                {
                    var contatoExistente = contatosNoBanco.FirstOrDefault(c => c.Id == contato.Id);
                    if (contatoExistente != null)
                    {
                        _context.Entry(contatoExistente).CurrentValues.SetValues(contato);
                    }
                }
            }
        }

        private async Task ProcessarDependentes(Guid associadoId, List<Dependente> dependentesRecebidos)
        {
            if (dependentesRecebidos == null)
            {
                await _context.Dependentes
                    .Where(d => d.AssociadoId == associadoId)
                    .ExecuteDeleteAsync();
                return;
            }

            var dependentesNoBanco = await _context.Dependentes
                .Where(d => d.AssociadoId == associadoId)
                .ToListAsync();

            // Remover dependentes excluídos
            var dependentesParaRemover = dependentesNoBanco
                .Where(d => !dependentesRecebidos.Any(r => r.Id == d.Id && r.Id != Guid.Empty))
                .ToList();
            _context.Dependentes.RemoveRange(dependentesParaRemover);

            // Adicionar/atualizar dependentes
            foreach (var dependente in dependentesRecebidos)
            {
                dependente.AssociadoId = associadoId;

                if (dependente.Id == Guid.Empty)
                {
                    dependente.Id = Guid.NewGuid();
                    _context.Dependentes.Add(dependente);
                }
                else
                {
                    _context.Update(dependente);
                }
            }
        }

        private async Task ProcessarPropriedades(Guid associadoId, List<PropriedadeRural> propriedadesRecebidas)
        {
            if (propriedadesRecebidas == null)
            {
                await RemoverTodasPropriedades(associadoId);
                return;
            }

            var propriedadesNoBanco = await _context.PropriedadesRurais
                .Include(p => p.Endereco)
                .Include(p => p.ProdutosCultivados)
                .Where(p => p.AssociadoId == associadoId)
                .ToListAsync();

            // Remover propriedades excluídas
            var propriedadesParaRemover = propriedadesNoBanco
                .Where(p => !propriedadesRecebidas.Any(r => r.Id == p.Id && r.Id != Guid.Empty))
                .ToList();
            await RemoverPropriedades(propriedadesParaRemover);

            // Adicionar/atualizar propriedades
            foreach (var propriedade in propriedadesRecebidas)
            {
                propriedade.AssociadoId = associadoId;

                if (propriedade.Id == Guid.Empty)
                {
                    propriedade.Id = Guid.NewGuid();
                    if (propriedade.Endereco != null)
                    {
                        propriedade.Endereco.Id = Guid.NewGuid();
                    }
                    _context.PropriedadesRurais.Add(propriedade);
                }
                else
                {
                    var propriedadeExistente = propriedadesNoBanco.FirstOrDefault(p => p.Id == propriedade.Id);
                    if (propriedadeExistente != null)
                    {
                        _context.Entry(propriedadeExistente).CurrentValues.SetValues(propriedade);
                        await ProcessarEnderecoPropriedade(propriedadeExistente, propriedade.Endereco);
                        await ProcessarProdutosCultivados(propriedadeExistente, propriedade.ProdutosCultivados?.ToList());
                    }
                }
            }
        }

        private async Task ProcessarProdutosCultivados(PropriedadeRural propriedade, List<PropriedadeProduto> produtosRecebidos)
        {
            if (produtosRecebidos == null)
            {
                await _context.ProdutosCultivados
                    .Where(pp => pp.PropriedadeRuralId == propriedade.Id)
                    .ExecuteDeleteAsync();
                return;
            }

            var produtosExistentes = await _context.ProdutosCultivados
                .Where(pp => pp.PropriedadeRuralId == propriedade.Id)
                .ToListAsync();

            // Remover produtos não mais associados
            var produtosParaRemover = produtosExistentes
                .Where(p => !produtosRecebidos.Any(r => r.ProdutoId == p.ProdutoId))
                .ToList();
            _context.ProdutosCultivados.RemoveRange(produtosParaRemover);

            // Adicionar novos produtos
            var produtosParaAdicionar = produtosRecebidos
                .Where(r => !produtosExistentes.Any(p => p.ProdutoId == r.ProdutoId))
                .ToList();

            foreach (var produto in produtosParaAdicionar)
            {
                produto.PropriedadeRuralId = propriedade.Id;
                _context.ProdutosCultivados.Add(produto);
            }
        }

        #endregion

        #region Métodos Privados - Auxiliares

        private async Task<bool> CpfExistente(string cpf, Guid? idExcluir = null)
        {
            return await _context.Associados
                .AnyAsync(a => a.Cpf == cpf && (idExcluir == null || a.Id != idExcluir.Value));
        }

        private async Task<bool> ContatoExistente(Guid associadoId, TipoContato tipo, string valor)
        {
            return await _context.Contatos
                .AnyAsync(c => c.AssociadoId == associadoId &&
                             c.Tipo == tipo &&
                             c.Valor == valor);
        }

        private async Task<string> UploadArquivo(IFormFile arquivo, string pasta)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", pasta);
            Directory.CreateDirectory(uploadsFolder);

            var nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(arquivo.FileName)}";
            var caminhoCompleto = Path.Combine(uploadsFolder, nomeArquivo);

            using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
            {
                await arquivo.CopyToAsync(stream);
            }

            return $"/uploads/{pasta}/{nomeArquivo}";
        }

        private async Task CarregarDadosView(Guid? sindicatoIdSelecionado = null)
        {
            ViewBag.Sindicatos = await _context.Sindicatos
                .OrderBy(s => s.Nome)
                .Select(s => new SelectListItem(s.Nome, s.Id.ToString()))
                .ToListAsync();

            ViewBag.RelacaoParentalList = Enum.GetValues<RelacaoParental>()
                .Select(e => new SelectListItem(e.ToString(), e.ToString()))
                .ToList();

            ViewBag.Produtos = await _context.Produtos
                .OrderBy(p => p.Nome)
                .ToListAsync();

            ViewData["SindicatoId"] = new SelectList(ViewBag.Sindicatos, "Value", "Text", sindicatoIdSelecionado);
        }

        private async Task CarregarViewDataParaEdicao(Guid id, Associado associado)
        {
            await CarregarDadosView(associado.SindicatoId);
            associado.Contatos = await _context.Contatos
                .Where(c => c.AssociadoId == id && c.TipoEntidade == TipoEntidade.Associado)
                .ToListAsync();
        }

        private async Task<IActionResult> TratarConcorrencia(DbUpdateConcurrencyException ex, Guid id, Associado associado)
        {
            var entry = ex.Entries.Single();
            var databaseValues = await entry.GetDatabaseValuesAsync();

            if (databaseValues == null)
            {
                TempData["ErrorMessage"] = "O associado foi deletado por outro usuário.";
                return RedirectToAction(nameof(Index));
            }

            var associadoBanco = await ObterAssociadoCompleto(id);
            if (associadoBanco != null)
            {
                associado.Contatos = associadoBanco.Contatos.ToList();
            }

            TempData["ErrorMessage"] = "O registro foi modificado por outro usuário. Por favor, recarregue a página e tente novamente.";
            await CarregarDadosView(associado.SindicatoId);
            return View(associado);
        }

        private async Task RemoverTodasPropriedades(Guid associadoId)
        {
            var propriedades = await _context.PropriedadesRurais
                .Include(p => p.Endereco)
                .Where(p => p.AssociadoId == associadoId)
                .ToListAsync();

            await RemoverPropriedades(propriedades);
        }

        private async Task RemoverPropriedades(List<PropriedadeRural> propriedades)
        {
            foreach (var propriedade in propriedades)
            {
                await _context.ProdutosCultivados
                    .Where(pp => pp.PropriedadeRuralId == propriedade.Id)
                    .ExecuteDeleteAsync();

                if (propriedade.Endereco != null)
                {
                    _context.Enderecos.Remove(propriedade.Endereco);
                }
                _context.PropriedadesRurais.Remove(propriedade);
            }
        }

        private async Task ProcessarEnderecoPropriedade(PropriedadeRural propriedade, Endereco enderecoRecebido)
        {
            if (enderecoRecebido != null)
            {
                if (propriedade.Endereco == null)
                {
                    // Novo endereço
                    enderecoRecebido.Id = Guid.NewGuid();
                    _context.Enderecos.Add(enderecoRecebido);
                    propriedade.Endereco = enderecoRecebido;
                }
                else
                {
                    // Verificar se há mudanças antes de atualizar
                    var enderecoExistente = await _context.Enderecos.FindAsync(propriedade.Endereco.Id);
                    if (enderecoExistente != null && EnderecoFoiModificado(enderecoExistente, enderecoRecebido))
                    {
                        _context.Entry(enderecoExistente).CurrentValues.SetValues(enderecoRecebido);
                        enderecoExistente.Id = propriedade.Endereco.Id; // Mantém o ID original
                    }
                }
            }
            else if (propriedade.Endereco != null)
            {
                // Remoção do endereço
                var enderecoParaRemover = await _context.Enderecos.FindAsync(propriedade.Endereco.Id);
                if (enderecoParaRemover != null)
                {
                    _context.Enderecos.Remove(enderecoParaRemover);
                }
                propriedade.Endereco = null;
            }
        }
        #endregion
    }
}
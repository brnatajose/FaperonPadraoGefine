    // Enumeração para Relação Parental (como definido no C#)
    const RelacaoParental = {
        Filho: 0,
        Conjuge: 1,
        Pai: 2,
        Mae: 3,
        Outro: 4
    };

    // Template para estado vazio
    const emptyStateHtml = `
        <div class="text-center py-4 empty-state">
            <i class="bi bi-people-fill text-muted" style="font-size: 2.5rem;"></i>
            <h5 class="mt-3 text-muted">Nenhum dependente cadastrado</h5>
            <p class="text-muted">Adicione um dependente para começar</p>
            <button type="button" class="btn btn-primary mt-2 btn-adicionar-dependente">
                <i class="bi bi-plus-circle"></i> Adicionar Dependente
            </button>
        </div>`;

    // Template para um item de dependente
    const dependenteTemplate = (index, associadoId = '') => `
        <div class="dependente-item border rounded p-3 mb-3 bg-light-subtle">
            <h5 class="mb-3">Dependente ${index + 1}</h5>
            
            <input type="hidden" name="Dependentes[${index}].Id" value="00000000-0000-0000-0000-000000000000" />
            <input type="hidden" name="Dependentes[${index}].AssociadoId" value="${associadoId}" />
            
            <div class="row">
                <div class="col-md-4 mb-3">
                    <label class="form-label required-field">Nome Completo</label>
                    <input name="Dependentes[${index}].Nome" class="form-control" placeholder="Nome completo" required />
                    <div class="invalid-feedback">Por favor, informe o nome do dependente.</div>
                </div>

                <div class="col-md-3 mb-3">
                    <label class="form-label required-field">Data de Nascimento</label>
                    <input type="date" name="Dependentes[${index}].DataNascimento" class="form-control" required />
                    <div class="invalid-feedback">Por favor, informe a data de nascimento.</div>
                </div>

                <div class="col-md-3 mb-3">
                    <label class="form-label required-field">Relação Parental</label>
                    <select name="Dependentes[${index}].RelacaoParental" class="form-select" required>
                        <option value="">Selecione...</option>
                        ${Object.entries(RelacaoParental).map(([key, value]) => 
                            `<option value="${value}">${key}</option>`).join('')}
                    </select>
                    <div class="invalid-feedback">Por favor, selecione a relação parental.</div>
                </div>

                <div class="col-md-2 mb-3 d-flex align-items-end">
                    <div class="form-check">
                        <input type="checkbox" name="Dependentes[${index}].TrabalhaNaPropriedade" 
                            class="form-check-input" />
                        <label class="form-check-label">Trabalha na propriedade?</label>
                    </div>
                </div>
            </div>
            
            <div class="text-end">
                <button type="button" class="btn btn-outline-danger btn-remover-dependente">
                    <i class="bi bi-trash"></i> Remover Dependente
                </button>
            </div>
        </div>`;

    // Função para inicializar o gerenciamento de dependentes
    function setupDependenteManagement(containerId = 'dependentes-container') {
        const $container = $(`#${containerId}`);

        // Se não foi fornecido um ID, tenta obter do primeiro campo encontrado

        // Manipulador para adicionar dependente
        $(document).on('click', '.btn-adicionar-dependente', function () {
            const index = $container.find('.dependente-item').length;
            $container.append(dependenteTemplate(index));
            updateDependenteInterface();
        });

        // Manipulador para remover dependente
        $(document).on('click', '.btn-remover-dependente', function () {
            $(this).closest('.dependente-item').remove();
            reindexDependentes();
            updateDependenteInterface();
        });

        // Reindexa todos os dependentes após remoção
        function reindexDependentes() {
            $container.find('.dependente-item').each(function (index) {
                // Atualiza o título
                $(this).find('h5').text(`Dependente ${index + 1}`);
                
                // Atualiza os índices nos names
                $(this).find('[name]').each(function () {
                    const name = $(this).attr('name');
                    if (name) {
                        const newName = name.replace(/Dependentes\[\d+\]/, `Dependentes[${index}]`);
                        $(this).attr('name', newName);
                    }
                });
            });
        }

        // Atualizar a interface
        function updateDependenteInterface() {
            const $dependentes = $container.find('.dependente-item');
            
            // Remove qualquer estado vazio existente
            $container.find('.empty-state').remove();
            
            // Remove o botão de adicionar anterior (se existir)
            $('#dependentes-actions').empty();
            
            if ($dependentes.length === 0) {
                $container.html(emptyStateHtml);
            } else {
                // Adiciona o botão de adicionar no container de ações
                $('#dependentes-actions').html(`
                    <button type="button" class="btn btn-outline-primary btn-adicionar-dependente">
                        <i class="bi bi-plus-circle"></i> Adicionar Dependente
                    </button>
                `);
            }
        }

        // Inicializa a interface
        updateDependenteInterface();
    }

    // Inicializa o gerenciamento de dependentes quando o documento estiver pronto
        
        // Adiciona validação de formulário
        $('form').on('submit', function(e) {
            let isValid = true;
            const $dependentes = $('#dependentes-container').find('.dependente-item');
            
            // Valida cada dependente
            $dependentes.each(function() {
                const $nome = $(this).find('input[name$=".Nome"]');
                const $dataNascimento = $(this).find('input[name$=".DataNascimento"]');
                const $relacaoParental = $(this).find('select[name$=".RelacaoParental"]');
                
                if (!$nome.val().trim()) {
                    $nome.addClass('is-invalid');
                    isValid = false;
                } else {
                    $nome.removeClass('is-invalid');
                }
                
                if (!$dataNascimento.val()) {
                    $dataNascimento.addClass('is-invalid');
                    isValid = false;
                } else {
                    $dataNascimento.removeClass('is-invalid');
                }
                
                if (!$relacaoParental.val()) {
                    $relacaoParental.addClass('is-invalid');
                    isValid = false;
                } else {
                    $relacaoParental.removeClass('is-invalid');
                }
            });
            
            if (!isValid) {
                e.preventDefault();
                // Scroll para o primeiro erro
                $('.is-invalid').first().focus();
            }
        });
    });
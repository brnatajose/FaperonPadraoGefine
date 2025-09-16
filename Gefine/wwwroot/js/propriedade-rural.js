// wwwroot/js/propriedade-rural.js

function setupPropriedadeRuralManagement(containerId = 'propriedades-container') {
    const $container = $(`#${containerId}`);

    // Adicionar propriedade
    $(document).on('click', '.btn-adicionar-propriedade', function () {
        const $existingPropriedade = $container.find('.propriedade-item').first();
        let $newPropriedade;

        if ($existingPropriedade.length) {
            // Clona o primeiro item de propriedade existente
            $newPropriedade = $existingPropriedade.clone();

            // Limpa os valores
            $newPropriedade.find('input:not([type="hidden"]), select').val('');
            $newPropriedade.find('input[type="checkbox"]').prop('checked', false);
            $newPropriedade.find('.is-invalid').removeClass('is-invalid');
            $newPropriedade.find('.is-valid').removeClass('is-valid');
            $newPropriedade.find('.text-danger').html('');

            // Atualiza os índices
            const newIndex = $container.find('.propriedade-item').length;
            updateElementIndexes($newPropriedade, newIndex);

            // Limpa e prepara o container de produtos
            $newPropriedade.find('.produtos-container').html(`
                <div class="text-center py-2">
                    <p class="text-muted">Nenhum produto cadastrado</p>
                </div>
                <div class="text-end mt-3">
                    <button type="button" class="btn btn-outline-primary btn-adicionar-produto"
                            data-propriedade-index="${newIndex}">
                        <i class="bi bi-plus-circle"></i> Adicionar Produto
                    </button>
                </div>
            `);
        } else {
            // Usa o template oculto quando não há propriedades existentes
            $newPropriedade = $('#propriedade-template').children().first().clone();
            $newPropriedade.find('.produtos-container').attr('data-index', '0');
            $newPropriedade.find('.btn-adicionar-produto').attr('data-propriedade-index', '0');
        }

        $container.append($newPropriedade);
        updatePropriedadeInterface(containerId);
    });

    // Atualiza índices dos elementos name, id e data attributes
    function updateElementIndexes($element, newIndex) {
        // Atualiza names
        $element.find('[name]').each(function () {
            const name = $(this).attr('name')
                .replace(/Propriedades\[\d+\]/g, `Propriedades[${newIndex}]`)
                .replace(/ProdutosCultivados\[\d+\]/g, `ProdutosCultivados[0]`);
            $(this).attr('name', name);
        });

        // Atualiza ids e for attributes
        $element.find('[id]').each(function () {
            const oldId = $(this).attr('id');
            const newId = oldId.replace(/Propriedades_\d+__/g, `Propriedades_${newIndex}__`)
                .replace(/ProdutosCultivados_\d+__/g, `ProdutosCultivados_0__`);
            $(this).attr('id', newId);

            // Atualiza labels correspondentes
            if (oldId.startsWith('Propriedades_')) {
                $element.find(`label[for="${oldId}"]`).attr('for', newId);
            }
        });

        // Atualiza data attributes
        $element.find('[data-propriedade-index]').attr('data-propriedade-index', newIndex);
        $element.find('.produtos-container').attr('data-index', newIndex);

        // Atualiza validações
        $element.find('[data-valmsg-for]').each(function () {
            const forAttr = $(this).attr('data-valmsg-for')
                .replace(/Propriedades\[\d+\]/g, `Propriedades[${newIndex}]`)
                .replace(/ProdutosCultivados\[\d+\]/g, `ProdutosCultivados[0]`);
            $(this).attr('data-valmsg-for', forAttr);
        });
    }

    // Remover propriedade
    $(document).on('click', '.btn-remover-propriedade', function () {
        $(this).closest('.propriedade-item').remove();
        updatePropriedadeInterface(containerId);
    });

    // Adicionar produto cultivado
    $(document).on('click', '.btn-adicionar-produto', function () {
        const propriedadeIndex = $(this).data('propriedade-index');
        const $produtosContainer = $(this).closest('.produtos-container');
        const $existingProduto = $produtosContainer.find('.produto-item').first();

        let $newProduto;
        if ($existingProduto.length) {
            $newProduto = $existingProduto.clone();
        } else {
            // Usa o template oculto quando não há produtos existentes
            $newProduto = $('#produto-template').children().first().clone();
        }

        const produtoIndex = $produtosContainer.find('.produto-item').length;

        // Atualiza índices do produto
        $newProduto.find('[name]').each(function () {
            const name = $(this).attr('name')
                .replace(/Propriedades\[\d+\]\.ProdutosCultivados\[\d+\]/g,
                    `Propriedades[${propriedadeIndex}].ProdutosCultivados[${produtoIndex}]`);
            $(this).attr('name', name);
        });

        // Atualiza ids e validações do produto
        $newProduto.find('[id]').each(function () {
            const oldId = $(this).attr('id');
            const newId = oldId.replace(/Propriedades_\d+__ProdutosCultivados_\d+__/g,
                `Propriedades_${propriedadeIndex}__ProdutosCultivados_${produtoIndex}__`);
            $(this).attr('id', newId);

            // Atualiza labels correspondentes
            if (oldId.startsWith('Propriedades_')) {
                $newProduto.find(`label[for="${oldId}"]`).attr('for', newId);
            }
        });

        $newProduto.find('[data-valmsg-for]').each(function () {
            const forAttr = $(this).attr('data-valmsg-for')
                .replace(/Propriedades\[\d+\]\.ProdutosCultivados\[\d+\]/g,
                    `Propriedades[${propriedadeIndex}].ProdutosCultivados[${produtoIndex}]`);
            $(this).attr('data-valmsg-for', forAttr);
        });

        // Limpa valores
        $newProduto.find('input:not([type="hidden"]), select').val('');
        $newProduto.find('.is-invalid').removeClass('is-invalid');
        $newProduto.find('.is-valid').removeClass('is-valid');
        $newProduto.find('.text-danger').html('');

        // Remove mensagem de nenhum produto se existir
        $produtosContainer.find('p.text-muted').parent().remove();

        $produtosContainer.prepend($newProduto);
    });

    // Remover produto cultivado
    $(document).on('click', '.btn-remover-produto', function () {
        const $produtosContainer = $(this).closest('.produtos-container');
        $(this).closest('.produto-item').remove();

        if ($produtosContainer.find('.produto-item').length === 0) {
            $produtosContainer.prepend(`
                <div class="text-center py-2">
                    <p class="text-muted">Nenhum produto cadastrado</p>
                </div>
            `);
        }
    });

    // Buscar CEP
    $(document).on('click', '.btn-buscar-cep-propriedade', function () {
        const $input = $(this).prev('input');
        const cep = $input.val().replace(/\D/g, '');
        const $propriedadeItem = $(this).closest('.propriedade-item');

        if (cep.length !== 8) {
            showAlert('CEP inválido. Deve conter 8 dígitos.', 'danger');
            $input.addClass('is-invalid');
            return;
        }

        $(this).html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>');
        $(this).prop('disabled', true);

        fetch(`https://viacep.com.br/ws/${cep}/json/`)
            .then(response => response.json())
            .then(data => {
                if (data.erro) {
                    throw new Error('CEP não encontrado');
                }

                $propriedadeItem.find('[name$=".Endereco.Logradouro"]').val(data.logradouro || '');
                $propriedadeItem.find('[name$=".Endereco.Bairro"]').val(data.bairro || '');
                $propriedadeItem.find('[name$=".Endereco.Cidade"]').val(data.localidade || '');
                $propriedadeItem.find('[name$=".Endereco.Estado"]').val(data.uf || '');

                $input.removeClass('is-invalid').addClass('is-valid');
                $propriedadeItem.find('[name$=".Endereco.Numero"]').focus();
            })
            .catch(error => {
                console.error('Erro ao buscar CEP:', error);
                $input.addClass('is-invalid');
                showAlert(error.message || 'Erro ao buscar CEP', 'danger');
            })
            .finally(() => {
                $(this).html('<i class="bi bi-search"></i>');
                $(this).prop('disabled', false);
            });
    });

    updatePropriedadeInterface(containerId);
}

function updatePropriedadeInterface(containerId) {
    const $container = $(`#${containerId}`);
    const $propriedades = $container.find('.propriedade-item');

    $container.find('.empty-state').remove();
    $container.next('.text-end').remove();

    if ($propriedades.length === 0) {
        $container.html(`
            <div class="text-center py-4 empty-state">
                <i class="bi bi-house-fill text-muted" style="font-size: 2.5rem;"></i>
                <h5 class="mt-3 text-muted">Nenhuma propriedade cadastrada</h5>
                <p class="text-muted">Adicione uma propriedade para começar</p>
                <button type="button" class="btn btn-primary mt-2 btn-adicionar-propriedade">
                    <i class="bi bi-plus-circle"></i> Adicionar Propriedade
                </button>
            </div>
        `);
    } else {
        $('<div class="text-end mt-3">' +
            '<button type="button" class="btn btn-outline-primary btn-adicionar-propriedade">' +
            '<i class="bi bi-plus-circle"></i> Adicionar Propriedade</button></div>')
            .insertAfter($container);
    }
}

function showAlert(message, type) {
    const alert = `<div class="alert alert-${type} alert-dismissible fade show" role="alert">
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </div>`;

    $('#alert-container').html(alert);
    setTimeout(() => $('.alert').alert('close'), 5000);
}
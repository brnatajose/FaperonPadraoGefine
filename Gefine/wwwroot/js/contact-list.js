const emptyStateHtml = `
    <div class="text-center py-4 empty-state">
        <i class="bi bi-person-lines-fill text-muted" style="font-size: 2.5rem;"></i>
        <h5 class="mt-3 text-muted">Nenhum contato cadastrado</h5>
        <p class="text-muted">Adicione um contato para começar</p>
        <button type="button" class="btn btn-primary mt-2 btn-adicionar-contato">
            <i class="bi bi-plus-circle"></i> Adicionar Contato
        </button>
    </div>`;

const contactTemplate = (index, tipoEntidade) => `
    <div class="contato-item row mb-3 g-3 align-items-end">
        <input type="hidden" name="Contatos[${index}].Id" value="00000000-0000-0000-0000-000000000000" />
        <input type="hidden" name="Contatos[${index}].TipoEntidade" value="${tipoEntidade}" />

        <div class="col-md-3">
            <label class="form-label">Tipo de Contato</label>
            <select name="Contatos[${index}].Tipo" class="form-select">
                ${Object.entries(TipoContato).map(([key, value]) =>
    `<option value="${value}">${key}</option>`).join('')}
            </select>
        </div>

        <div class="col-md-3">
            <label class="form-label">Valor</label>
            <input name="Contatos[${index}].Valor" class="form-control" required />
        </div>

        <div class="col-md-3">
            <label class="form-label">Descrição</label>
            <input name="Contatos[${index}].Descricao" class="form-control" />
        </div>

        <div class="col-md-2">
            <button type="button" class="btn btn-outline-danger btn-remover-contato">
                <i class="bi bi-trash"></i> Remover
            </button>
        </div>
    </div>`;

function setupContactManagement(containerId = 'contatos-container') {
    const $container = $(`#${containerId}`);

    $(document).on('click', '.btn-adicionar-contato', function () {
        const index = $container.find('.contato-item').length;
        const tipoEntidade = $container.find('input[name$=".TipoEntidade"]').first().val();
        $container.append(contactTemplate(index, tipoEntidade));
        updateContactInterface();
    });

    $(document).on('click', '.btn-remover-contato', function () {
        $(this).closest('.contato-item').remove();
        updateContactInterface();
    });

    // Inicializa a interface
    updateContactInterface();
}

function updateContactInterface() {
    const $container = $('#contatos-container');
    const $contacts = $container.find('.contato-item');

    // Remove qualquer conteúdo vazio ou botão anterior
    $container.find('.empty-state').remove();
    $container.next('.text-end').remove();

    if ($contacts.length === 0) {
        $container.html(emptyStateHtml);
    } else {
        // Adiciona o botão no final do fieldset, fora do #contatos-container
        $('<div class="text-end mt-3">' +
            '<button type="button" class="btn btn-outline-primary btn-adicionar-contato">' +
            '<i class="bi bi-plus-circle"></i> Adicionar Contato</button></div>')
            .insertAfter($container);
    }
}




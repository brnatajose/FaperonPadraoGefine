$(document).ready(function () {
    setupFormValidation();
    applyMasks();
    const produtosDisponiveis = window.produtosDisponiveis || [];
    setupPropriedadeRuralManagement('propriedades-container', produtosDisponiveis);
    updatePropriedadeInterface('propriedades-container');


    setupContactManagement('contatos-container');
    setupDependenteManagement('');
    setupAddressManagement();
});

function setupFormValidation() {

    let forms = document.querySelectorAll('.needs-validation');
    Array.prototype.slice.call(forms).forEach(function (form) {
        form.addEventListener('submit', function (event) {
            if (!form.checkValidity()) {
                event.preventDefault();
                event.stopPropagation();
            }
            form.classList.add('was-validated');
        }, false);
    });

    // Validação dinâmica para novos campos
    $(document).on('input', '[required]', function () {
        const $el = $(this);
        $el.removeClass('is-invalid');
        $el.toggleClass('is-valid', $el.val().trim() !== '');
    });
}

function applyMasks() {
    $('.cpf-mask').mask('000.000.000-00');
    $('.cep-mask').mask('00000-000');
    $('.phone-mask').mask('(00) 00000-0000');
}
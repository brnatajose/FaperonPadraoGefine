function setupAddressComponent(containerSelector = 'fieldset') {
    const $container = $(containerSelector);

    // Busca CEP
    $container.on('click', '.btn-buscar-cep', handleCEP);
    $container.on('blur', '[data-address-cep]', handleCEP);
    $container.on('input', '[data-address-cep]', function () {
        $(this).removeClass('is-invalid is-valid');
    });

    function handleCEP() {
        const $cepInput = $container.find('[data-address-cep]');
        const $btnBuscar = $container.find('.btn-buscar-cep');
        const cep = $cepInput.val().replace(/\D/g, '');

        if (cep.length !== 8) {
            showAlert('CEP inválido. Deve conter 8 dígitos.', 'danger', $container);
            $cepInput.addClass('is-invalid');
            return;
        }

        // Show loading state
        $btnBuscar.html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Buscando...');
        $btnBuscar.prop('disabled', true);

        fetch(`https://viacep.com.br/ws/${cep}/json/`)
            .then(response => {
                if (!response.ok) throw new Error('Erro na requisição');
                return response.json();
            })
            .then(data => {
                if (data.erro) {
                    throw new Error('CEP não encontrado');
                }

                // Preenche os campos
                $container.find('[data-address-logradouro]').val(data.logradouro || '').trigger('change');
                $container.find('[data-address-bairro]').val(data.bairro || '').trigger('change');
                $container.find('[data-address-cidade]').val(data.localidade || '').trigger('change');
                $container.find('[data-address-estado]').val(data.uf || '').trigger('change');

                $cepInput.removeClass('is-invalid').addClass('is-valid');
                $container.find('[data-address-numero]').focus();

                showAlert('CEP encontrado com sucesso!', 'success', $container);
            })
            .catch(error => {
                console.error('Erro ao buscar CEP:', error);
                $cepInput.addClass('is-invalid');
                showAlert(error.message || 'Erro ao buscar CEP', 'danger', $container);
            })
            .finally(() => {
                $btnBuscar.html('<i class="bi bi-search"></i>');
                $btnBuscar.prop('disabled', false);
            });
    }

    function showAlert(message, type, $context) {
        $context.find('.address-alert').remove();

        const alertHtml = `
            <div class="alert alert-${type} mt-2 address-alert alert-dismissible fade show">
                ${message}
                <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
            </div>`;

        $context.find('[data-address-cep]').closest('.row').after(alertHtml);

        setTimeout(() => {
            $context.find('.address-alert').alert('close');
        }, 5000);
    }
}
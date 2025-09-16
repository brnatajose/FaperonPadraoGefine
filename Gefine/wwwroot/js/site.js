document.addEventListener('DOMContentLoaded', function () {
    // Verifica se existe sidebar na página
    const sidebar = document.querySelector('.sidebar');
    if (sidebar) {
        // Fechar menu ao clicar em um link (para mobile)
        document.querySelectorAll('.sidebar a').forEach(link => {
            link.addEventListener('click', function () {
                if (window.innerWidth < 768) {
                    sidebar.classList.remove('show');
                }
            });
        });

        // Fechar menu ao tocar fora da sidebar
        document.addEventListener('click', function (event) {
            if (window.innerWidth < 768 && !sidebar.contains(event.target)) {
                sidebar.classList.remove('show');
            }
        });

        // Ajustar sidebar ao redimensionar
        window.addEventListener('resize', function () {
            if (window.innerWidth >= 768) {
                sidebar.classList.add('show');
            } else {
                sidebar.classList.remove('show');
            }
        });
    }

    // Inicializa máscaras se jQuery estiver disponível
    if (typeof $ !== 'undefined' && $.fn.inputmask) {
        $("[data-mask='cpf']").inputmask("999.999.999-99");
        $("[data-mask='rg']").inputmask("9999999[9]");
        $("[data-mask='telefone']").inputmask("(99) 9999-9999[9]");
        $("[data-mask='numero-filiacao']").inputmask("999999");
        $("[data-mask='cep']").inputmask("99999-999");
    }

    // Configuração do input monetário se existir
    const moneyInput = document.querySelector('.money-input');
    if (moneyInput && typeof SimpleMaskMoney !== 'undefined') {
        const options = {
            suffix: '',
            fixed: true,
            fractionDigits: 2,
            decimalSeparator: ',',
            thousandsSeparator: '.',
            cursor: 'end',
            beforeFormat: function (value) {
                updateNumericValue();
                return value;
            }
        };

        SimpleMaskMoney.setMask(moneyInput, options);

        function updateNumericValue() {
            // Remove todos os caracteres não numéricos exceto vírgula
            let rawValue = moneyInput.value.replace(/[^\d,]/g, '');

            // Remove todos os pontos (separadores de milhar)
            rawValue = rawValue.replace(/\./g, '');

            // Substitui vírgula por ponto para o formato numérico
            const numericString = rawValue.replace(',', '.');

            // Converte para número para validação
            const numericValue = parseFloat(numericString) || 0;

            // Envia o valor COM VÍRGULA (formato pt-BR)
            const hiddenInput = document.getElementById('valorNumerico');
            if (hiddenInput) {
                hiddenInput.value = rawValue;
            }

            console.log('Valor enviado:', rawValue, 'Valor numérico:', numericValue);
        }

        // Atualiza em vários eventos
        ['blur', 'change', 'keyup', 'input'].forEach(event => {
            moneyInput.addEventListener(event, updateNumericValue);
        });

        // Garante atualização no submit
        const form = document.querySelector('form');
        if (form) {
            form.addEventListener('submit', function (e) {
                updateNumericValue();
            });
        }
    }

    // Fecha alertas após 5 segundos
    const alerts = document.querySelectorAll('.alert');
    if (alerts.length > 0 && typeof $ !== 'undefined' && $.fn.alert) {
        setTimeout(function () {
            $('.alert').alert('close');
        }, 5000);
    }
});
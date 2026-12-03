// Mensajes por defecto de jQuery Validation en español
(function ($) {
    if (!$ || !$.validator) return;
    $.extend($.validator.messages, {
        required: 'Este campo es obligatorio.',
        email: 'Escribe un correo válido (debe llevar @).',
        url: 'Escribe un enlace válido.',
        date: 'Escribe una fecha válida.',
        number: 'Escribe un número válido.',
        digits: 'Escribe solo dígitos.',
        maxlength: $.validator.format('No escribas más de {0} caracteres.'),
        minlength: $.validator.format('Escribe al menos {0} caracteres.'),
        range: $.validator.format('Escribe un valor entre {0} y {1}.'),
        max: $.validator.format('Escribe un valor menor o igual a {0}.'),
        min: $.validator.format('Escribe un valor mayor o igual a {0}.')
    });
})(window.jQuery);

// ASP.NET genera en inglés el mensaje "obligatorio" de los campos numéricos
// ("The X field is required."). Se traduce antes de activar la validación.
(function ($) {
    if (!$ || !$.validator || !$.validator.unobtrusive) return;
    var parseOriginal = $.validator.unobtrusive.parse;
    $.validator.unobtrusive.parse = function (selector) {
        $(selector).find('[data-val-required]').addBack('[data-val-required]').each(function () {
            var m = /^The (.+) field is required\.$/.exec(this.getAttribute('data-val-required'));
            if (m) this.setAttribute('data-val-required', 'El campo ' + m[1] + ' es obligatorio.');
        });
        return parseOriginal.apply(this, arguments);
    };
})(window.jQuery);

// Revalida al escribir o cambiar un campo que tenía error. Así el mensaje desaparece en cuanto
// el dato es correcto, y no al pulsar "Guardar" (lo que movía el botón y se perdía el clic).
(function ($) {
    if (!$ || !$.validator) return;
    $(document).on('input change', 'form input, form select, form textarea', function () {
        var validador = this.form && $(this.form).data('validator');
        if (validador && this.name && (this.name in validador.invalid || this.name in validador.submitted)) {
            $(this).valid();
        }
    });
})(window.jQuery);

// =====================================================================
// Ecosistema Académico - comportamiento común de la interfaz
//  - Menú lateral: contraer (escritorio) / abrir (móvil), recordado en el navegador
//  - [data-form-url]      abre el formulario (crear/editar) en un modal
//  - [data-eliminar-id]   abre el modal de confirmación de borrado
//  - form[data-ajax]      se envía sin recargar; si hay errores, se muestran en el modal
//  - form[data-confirmar] pide confirmación en un modal antes de enviarse
//  - table[data-paginar]  paginación en el navegador, integrada con el buscador [data-filtro]
//  - Notificaciones flotantes, barra de carga y botones con estado "cargando"
// =====================================================================
(function () {
    'use strict';

    var doc = document.documentElement;

    function guardar(clave, valor) { try { localStorage.setItem(clave, valor); } catch (e) { /* sin almacenamiento */ } }
    function normalizar(s) { return (s || '').normalize('NFD').replace(/[̀-ͯ]/g, '').toLowerCase(); }
    function modal(id) { var el = document.getElementById(id); return el && window.bootstrap ? bootstrap.Modal.getOrCreateInstance(el) : null; }

    // ---------- Barra de carga ----------
    var barra = document.getElementById('barraCarga');
    function mostrarCarga() { if (barra) barra.classList.add('activa'); }
    function ocultarCarga() { if (barra) barra.classList.remove('activa'); }
    window.addEventListener('pageshow', function () {
        ocultarCarga();
        document.querySelectorAll('.btn.cargando').forEach(function (b) { b.classList.remove('cargando'); b.disabled = false; });
    });

    // ---------- Menú lateral ----------
    requestAnimationFrame(function () { doc.classList.remove('sin-transicion'); });
    var botonMenu = document.getElementById('botonMenu');
    function esEscritorio() { return window.matchMedia('(min-width: 992px)').matches; }
    if (botonMenu) {
        botonMenu.addEventListener('click', function () {
            if (esEscritorio()) {
                var contraido = doc.classList.toggle('menu-contraido');
                guardar('menu-contraido', contraido ? '1' : '0');
            } else {
                doc.classList.toggle('menu-abierto');
            }
        });
    }
    var fondoMenu = document.getElementById('fondoMenu');
    if (fondoMenu) fondoMenu.addEventListener('click', function () { doc.classList.remove('menu-abierto'); });
    document.addEventListener('keydown', function (e) { if (e.key === 'Escape') doc.classList.remove('menu-abierto'); });

    // ---------- Notificaciones ----------
    function cerrarNotificacion(n) {
        if (!n || n.classList.contains('saliendo')) return;
        n.classList.add('saliendo');
        n.addEventListener('animationend', function () { n.remove(); }, { once: true });
    }
    document.querySelectorAll('.notificacion').forEach(function (n) {
        var duracion = parseInt(n.dataset.duracion, 10) || 7000;
        var tiempo = n.querySelector('.tiempo');
        if (tiempo) {
            tiempo.style.animation = 'ea-tiempo ' + duracion + 'ms linear forwards';
            tiempo.addEventListener('animationend', function () { cerrarNotificacion(n); });
        }
        var cerrar = n.querySelector('.cerrar');
        if (cerrar) cerrar.addEventListener('click', function () { cerrarNotificacion(n); });
    });

    // ---------- Ver / ocultar contraseña ----------
    document.addEventListener('click', function (e) {
        var boton = e.target.closest('.ver-clave');
        if (!boton) return;
        var input = boton.parentElement.querySelector('input');
        var visible = input.type === 'text';
        input.type = visible ? 'password' : 'text';
        boton.setAttribute('aria-label', visible ? 'Mostrar contraseña' : 'Ocultar contraseña');
        boton.querySelector('i').className = visible ? 'bi bi-eye' : 'bi bi-eye-slash';
    });

    // ---------- Validación dentro de los modales ----------
    function activarValidacion(contenedor) {
        if (!window.jQuery || !jQuery.validator || !jQuery.validator.unobtrusive) return;
        var $forms = jQuery(contenedor).find('form');
        $forms.removeData('validator').removeData('unobtrusiveValidation');
        jQuery.validator.unobtrusive.parse($forms);
    }

    // ---------- Formularios en modal ----------
    function pintarFormulario(html) {
        var body = document.getElementById('modalBody');
        body.innerHTML = html;
        activarValidacion(body);
        var primero = body.querySelector('input:not([type=hidden]), select, textarea');
        if (primero && esEscritorio()) setTimeout(function () { primero.focus(); }, 250);
    }

    function mostrarErrorModal(texto) {
        var body = document.getElementById('modalBody');
        body.innerHTML = '';
        var div = document.createElement('div');
        div.className = 'alert alert-danger mb-0';
        div.innerHTML = '<i class="bi bi-exclamation-triangle"></i><span></span>';
        div.querySelector('span').textContent = texto;
        body.appendChild(div);
    }

    async function abrirFormulario(url, titulo) {
        var body = document.getElementById('modalBody');
        document.getElementById('modalFormTitulo').textContent = titulo || 'Formulario';
        body.innerHTML = '<div class="modal-cargando"><div class="spinner"></div>Cargando formulario...</div>';
        var m = modal('modalForm');
        if (m) m.show();
        try {
            var r = await fetch(url, { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
            if (!r.ok) mostrarErrorModal('No se pudo cargar el formulario (código ' + r.status + ').');
            else pintarFormulario(await r.text());
        } catch (e) {
            mostrarErrorModal('No hay conexión con el servidor. Intenta de nuevo.');
        }
    }
    window.abrirFormulario = abrirFormulario;

    document.addEventListener('click', function (e) {
        var abrir = e.target.closest('[data-form-url]');
        if (abrir) {
            e.preventDefault();
            abrirFormulario(abrir.dataset.formUrl, abrir.dataset.titulo);
            return;
        }
        var borrar = e.target.closest('[data-eliminar-id]');
        if (borrar) {
            e.preventDefault();
            document.getElementById('idEliminar').value = borrar.dataset.eliminarId;
            document.getElementById('nombreEliminar').textContent = borrar.dataset.eliminarNombre || '';
            var m = modal('modalEliminar');
            if (m) m.show();
        }
    });

    // ---------- Confirmación moderna ----------
    var formPorConfirmar = null;
    var aceptar = document.getElementById('confirmarAceptar');
    if (aceptar) {
        aceptar.addEventListener('click', function () {
            if (!formPorConfirmar) return;
            var f = formPorConfirmar;
            formPorConfirmar = null;
            f.dataset.confirmado = '1';
            var m = modal('modalConfirmar');
            if (m) m.hide();
            if (f.requestSubmit) f.requestSubmit(); else f.submit();
        });
    }

    // ---------- Envío de formularios ----------
    document.addEventListener('submit', async function (e) {
        var form = e.target;

        if (form.dataset.confirmar && form.dataset.confirmado !== '1') {
            e.preventDefault();
            var m = modal('modalConfirmar');
            if (!m) { if (window.confirm(form.dataset.confirmar)) { form.dataset.confirmado = '1'; form.submit(); } return; }
            formPorConfirmar = form;
            document.getElementById('confirmarMensaje').textContent = form.dataset.confirmar;
            m.show();
            return;
        }
        delete form.dataset.confirmado;

        if (!form.matches('form[data-ajax]')) {
            // Envío normal: barra de carga y botón ocupado
            if (e.defaultPrevented) return;
            var principal = e.submitter || form.querySelector('[type=submit]');
            if (principal && principal.classList.contains('btn')) principal.classList.add('cargando');
            mostrarCarga();
            return;
        }

        e.preventDefault();
        if (window.jQuery && jQuery.fn.valid && !jQuery(form).valid()) return;

        var boton = form.querySelector('[type=submit]');
        if (boton) { boton.disabled = true; boton.classList.add('cargando'); }
        try {
            var r = await fetch(form.action, {
                method: 'POST',
                body: new FormData(form),
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });
            if (!r.ok) {
                mostrarErrorModal('No se pudo guardar (código ' + r.status + '). Recarga la página e intenta de nuevo.');
                return;
            }
            if ((r.headers.get('content-type') || '').indexOf('json') >= 0) {
                mostrarCarga();
                location.reload();
                return;
            }
            pintarFormulario(await r.text()); // vuelve el formulario con los errores marcados
        } catch (err) {
            mostrarErrorModal('No hay conexión con el servidor. Intenta de nuevo.');
        } finally {
            if (boton) { boton.disabled = false; boton.classList.remove('cargando'); }
        }
    });

    // Navegación: barra de carga al cambiar de página
    document.addEventListener('click', function (e) {
        var a = e.target.closest('a[href]');
        if (!a || e.defaultPrevented || e.button !== 0 || e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) return;
        if (a.target === '_blank' || a.hasAttribute('download') || a.getAttribute('href').charAt(0) === '#') return;
        if (a.origin !== location.origin || a.hasAttribute('data-bs-toggle')) return;
        mostrarCarga();
        doc.classList.remove('menu-abierto');
    });

    // ---------- Tablas: buscador + paginación ----------
    function filasDe(tabla) {
        return tabla.tBodies.length ? Array.prototype.filter.call(tabla.tBodies[0].rows, function (r) { return !r.classList.contains('sin-resultados'); }) : [];
    }

    function boton(texto, pagina, actual, deshabilitado, etiqueta) {
        var b = document.createElement('button');
        b.type = 'button';
        if (texto.indexOf('bi-') === 0) b.innerHTML = '<i class="bi ' + texto + '"></i>';
        else b.textContent = texto;
        if (etiqueta) b.setAttribute('aria-label', etiqueta);
        if (pagina === actual) { b.classList.add('activa'); b.setAttribute('aria-current', 'page'); }
        b.disabled = !!deshabilitado;
        b.dataset.pagina = pagina;
        return b;
    }

    function pintarTabla(tabla) {
        var todas = filasDe(tabla);
        var q = normalizar(tabla._consulta || '');
        var coinciden = todas.filter(function (tr) { return !q || normalizar(tr.textContent).indexOf(q) >= 0; });
        var tam = parseInt(tabla.dataset.paginar, 10) || 0;
        var paginas = tam ? Math.max(1, Math.ceil(coinciden.length / tam)) : 1;
        tabla._pagina = Math.min(Math.max(1, tabla._pagina || 1), paginas);
        var desde = tam ? (tabla._pagina - 1) * tam : 0;
        var hasta = tam ? desde + tam : coinciden.length;

        todas.forEach(function (tr) { tr.style.display = 'none'; });
        coinciden.slice(desde, hasta).forEach(function (tr) { tr.style.display = ''; });

        // Fila "sin resultados"
        var vacia = tabla.querySelector('tr.sin-resultados');
        if (q && coinciden.length === 0 && todas.length) {
            if (!vacia) {
                vacia = document.createElement('tr');
                vacia.className = 'sin-resultados';
                var td = document.createElement('td');
                td.colSpan = tabla.tHead ? tabla.tHead.rows[0].cells.length : 1;
                vacia.appendChild(td);
                tabla.tBodies[0].appendChild(vacia);
            }
            vacia.firstChild.innerHTML = '<i class="bi bi-search me-2"></i>';
            vacia.firstChild.appendChild(document.createTextNode('No hay resultados para "' + tabla._consulta.trim() + '"'));
            vacia.style.display = '';
        } else if (vacia) {
            vacia.style.display = 'none';
        }

        var id = '#' + tabla.id;
        var contador = document.querySelector('[data-contador-de="' + id + '"]');
        if (contador) {
            contador.innerHTML = '';
            var fuerte = document.createElement('strong');
            fuerte.textContent = q ? coinciden.length : todas.length;
            contador.appendChild(fuerte);
            contador.appendChild(document.createTextNode(q
                ? ' de ' + todas.length + ' registros'
                : (todas.length === 1 ? ' registro' : ' registros')));
        }

        var pie = document.querySelector('[data-paginacion-de="' + id + '"]');
        if (!pie) return;
        pie.innerHTML = '';
        if (!tam || coinciden.length <= tam) return;

        var info = document.createElement('span');
        info.textContent = 'Mostrando ' + (desde + 1) + '–' + Math.min(hasta, coinciden.length) + ' de ' + coinciden.length;
        var nav = document.createElement('nav');
        nav.className = 'paginacion';
        nav.setAttribute('aria-label', 'Paginación');
        var p = tabla._pagina;
        nav.appendChild(boton('bi-chevron-left', p - 1, p, p === 1, 'Página anterior'));
        for (var i = 1; i <= paginas; i++) {
            if (i === 1 || i === paginas || Math.abs(i - p) <= 1) {
                nav.appendChild(boton(String(i), i, p));
            } else if (Math.abs(i - p) === 2) {
                var puntos = document.createElement('span');
                puntos.className = 'puntos';
                puntos.textContent = '…';
                nav.appendChild(puntos);
            }
        }
        nav.appendChild(boton('bi-chevron-right', p + 1, p, p === paginas, 'Página siguiente'));
        pie.appendChild(info);
        pie.appendChild(nav);
    }

    document.querySelectorAll('table[data-paginar], table#tabla').forEach(function (t) { pintarTabla(t); });

    document.addEventListener('click', function (e) {
        var b = e.target.closest('.paginacion button[data-pagina]');
        if (!b || b.disabled) return;
        var pie = b.closest('[data-paginacion-de]');
        var tabla = document.querySelector(pie.dataset.paginacionDe);
        tabla._pagina = parseInt(b.dataset.pagina, 10);
        pintarTabla(tabla);
        var tarjeta = tabla.closest('.card');
        if (tarjeta && tarjeta.getBoundingClientRect().top < 0) tarjeta.scrollIntoView({ behavior: 'smooth', block: 'start' });
    });

    // ---------- Semestres según la carrera ----------
    function actualizarSemestres(selCarrera) {
        var form = selCarrera.form;
        var destino = form && form.querySelector('select[name="' + selCarrera.dataset.semestresPara + '"]');
        if (!destino) return;
        var opcion = selCarrera.options[selCarrera.selectedIndex];
        var duracion = parseInt(opcion && opcion.getAttribute('data-semestres'), 10) || 0;
        var actual = parseInt(destino.value, 10) || 1;
        destino.innerHTML = '';
        if (!duracion) {
            destino.add(new Option('Elige la carrera', ''));
            return;
        }
        for (var i = 1; i <= duracion; i++) {
            var sel = i === Math.min(actual, duracion);
            destino.add(new Option(i + '.º', String(i), sel, sel));
        }
    }

    document.addEventListener('change', function (e) {
        var carrera = e.target.closest('select[data-semestres-para]');
        if (carrera) actualizarSemestres(carrera);
    });

    // ---------- Buscador y contador de caracteres ----------
    document.addEventListener('input', function (e) {
        var campo = e.target.closest('[data-filtro]');
        if (campo) {
            var tabla = document.querySelector(campo.dataset.filtro);
            if (tabla) {
                tabla._consulta = campo.value;
                tabla._pagina = 1;
                pintarTabla(tabla);
            }
        }

        var limitado = e.target.closest('input[maxlength][data-contador]');
        if (limitado) actualizarContador(limitado);
    });

    function actualizarContador(input) {
        var columna = input.closest('[class*="col-"]') || input.parentElement;
        var aviso = columna.querySelector('.contador');
        if (!aviso) return;
        aviso.textContent = input.value.length + ' / ' + input.maxLength;
    }
    document.addEventListener('focusin', function (e) {
        var limitado = e.target.closest('input[maxlength][data-contador]');
        if (limitado) actualizarContador(limitado);
    });
})();

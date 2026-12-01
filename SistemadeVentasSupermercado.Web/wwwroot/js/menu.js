// Menú lateral: abrir y cerrar, y resaltar la opción de la pantalla actual.
(function () {
    'use strict';

    const body = document.body;
    const boton = document.querySelector('[data-sv-boton-menu]');
    const fondo = document.querySelector('[data-sv-menu-fondo]');
    const esComputador = () => window.matchMedia('(min-width: 1200px)').matches;

    // En el computador se recuerda si el menú quedó oculto (solo es una comodidad: si falla, no pasa nada).
    try {
        if (localStorage.getItem('sv-menu-oculto') === '1') body.classList.add('sv-menu-oculto');
    } catch { }

    if (boton) {
        // Estado inicial para lectores de pantalla: en el celular el menú empieza cerrado.
        boton.setAttribute('aria-expanded', String(esComputador() && !body.classList.contains('sv-menu-oculto')));

        boton.addEventListener('click', function () {
            if (esComputador()) {
                const oculto = body.classList.toggle('sv-menu-oculto');
                try { localStorage.setItem('sv-menu-oculto', oculto ? '1' : '0'); } catch { }
                boton.setAttribute('aria-expanded', String(!oculto));
            } else {
                const abierto = body.classList.toggle('sv-menu-abierto');
                boton.setAttribute('aria-expanded', String(abierto));
            }
        });
    }

    if (fondo) {
        fondo.addEventListener('click', function () {
            body.classList.remove('sv-menu-abierto');
            if (boton) boton.setAttribute('aria-expanded', 'false');
        });
    }

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape' && body.classList.contains('sv-menu-abierto')) {
            body.classList.remove('sv-menu-abierto');
            if (boton) boton.setAttribute('aria-expanded', 'false');
        }
    });

    // Opción activa: la que coincide con el controlador de la dirección actual.
    // Si hay varias del mismo controlador (Ventas: "Punto de venta" y "Ventas"), gana la que coincide entera.
    const ruta = window.location.pathname.toLowerCase().replace(/\/+$/, '') || '/';
    const enlaces = Array.from(document.querySelectorAll('.sv-menu a[href]'));
    const partes = (href) => new URL(href, window.location.origin).pathname.toLowerCase().replace(/\/+$/, '') || '/';

    let elegido = enlaces.find(a => partes(a.getAttribute('href')) === ruta);
    if (!elegido) {
        const controlador = ruta.split('/')[1] || '';
        if (controlador) {
            elegido = enlaces.find(a => {
                const p = partes(a.getAttribute('href'));
                return p.split('/')[1] === controlador && (p.split('/')[2] || 'index') === 'index';
            }) || enlaces.find(a => partes(a.getAttribute('href')).split('/')[1] === controlador);
        }
    }

    if (elegido) {
        elegido.classList.add('active');
        elegido.setAttribute('aria-current', 'page');
    }
})();

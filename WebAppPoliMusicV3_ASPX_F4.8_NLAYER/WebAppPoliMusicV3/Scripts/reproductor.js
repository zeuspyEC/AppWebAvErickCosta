// PoliMusic V3 - barra de reproducción única para la tabla de canciones.
// Cada botón de la tabla carga su canción en el mismo <audio>; la primera vez que
// empieza a sonar se avisa a Play.ashx para sumar la reproducción en la base.
(function () {
    'use strict';

    var barra = document.getElementById('reproductor');
    var audio = document.getElementById('reproductor-audio');
    var titulo = document.getElementById('reproductor-titulo');
    if (!barra || !audio) return;

    var urlPlay = barra.getAttribute('data-play-url');
    var botonActual = null;
    var contada = false; // la canción cargada ya sumó su reproducción

    function marcar(boton, estado) {
        if (!boton) return;
        boton.classList.toggle('sonando', estado === 'sonando');
        boton.setAttribute('aria-label', (estado === 'sonando' ? 'Pausar ' : 'Reproducir ') + boton.getAttribute('data-nombre'));
        var fila = boton.closest('tr');
        if (fila) fila.classList.toggle('fila-activa', estado !== 'inactivo');
    }

    function sumarReproduccion(id) {
        var xhr = new XMLHttpRequest();
        xhr.open('POST', urlPlay);
        xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
        xhr.onload = function () {
            if (xhr.status !== 204) return;
            var contador = document.getElementById('plays-' + id);
            if (contador) contador.textContent = Number(contador.textContent) + 1;
        };
        xhr.send('id=' + encodeURIComponent(id));
    }

    document.addEventListener('click', function (e) {
        var boton = e.target.closest('.btn-play');
        if (!boton) return;

        if (boton === botonActual) {
            if (audio.paused) audio.play(); else audio.pause();
            return;
        }

        marcar(botonActual, 'inactivo');
        botonActual = boton;
        contada = false;
        audio.src = boton.getAttribute('data-src');
        titulo.textContent = boton.getAttribute('data-nombre');
        barra.hidden = false;
        document.body.classList.add('con-reproductor');
        audio.play();
    });

    audio.addEventListener('play', function () {
        marcar(botonActual, 'sonando');
        if (!contada && botonActual) {
            contada = true;
            sumarReproduccion(botonActual.getAttribute('data-id'));
        }
    });
    audio.addEventListener('pause', function () { marcar(botonActual, 'pausado'); });
    // Al terminar, escucharla de nuevo cuenta como otra reproducción
    audio.addEventListener('ended', function () { contada = false; });
})();

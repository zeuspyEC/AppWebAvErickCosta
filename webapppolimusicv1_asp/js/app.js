// PoliMusic v1 - comportamiento del lado del cliente
(function () {
    'use strict';

    // Solo suena una canción a la vez y cada reproducción nueva suma +1 en la base de datos
    var reproductores = document.querySelectorAll('audio[data-id]');
    Array.prototype.forEach.call(reproductores, function (audio) {
        var contado = false;
        audio.addEventListener('play', function () {
            Array.prototype.forEach.call(reproductores, function (otro) {
                if (otro !== audio) otro.pause();
            });
            if (contado) return;
            contado = true;
            var datos = new URLSearchParams({ accion: 'play', id: audio.dataset.id });
            fetch('canciones.asp', { method: 'POST', body: datos, credentials: 'same-origin' })
                .then(function (r) {
                    if (!r.ok) return;
                    var contador = document.getElementById('plays-' + audio.dataset.id);
                    if (contador) contador.textContent = Number(contador.textContent) + 1;
                });
        });
        audio.addEventListener('ended', function () { contado = false; });
    });

    // Confirmación antes de eliminar
    Array.prototype.forEach.call(document.querySelectorAll('.form-eliminar'), function (form) {
        form.addEventListener('submit', function (e) {
            if (!confirm('¿Eliminar la canción "' + form.dataset.nombre + '"? Esta acción no se puede deshacer.')) {
                e.preventDefault();
            }
        });
    });

    // Validación previa del archivo (el servidor vuelve a validar todo)
    var formCancion = document.getElementById('formCancion');
    if (formCancion) {
        formCancion.addEventListener('submit', function (e) {
            var archivo = document.getElementById('archivo').files[0];
            if (!archivo) return;
            var extension = archivo.name.split('.').pop().toLowerCase();
            var mensaje = '';
            if (['mp3', 'wav', 'ogg'].indexOf(extension) === -1) mensaje = 'Solo se permiten archivos .mp3, .wav u .ogg.';
            else if (archivo.size > 15 * 1024 * 1024) mensaje = 'El archivo supera los 15 MB.';
            if (mensaje) {
                e.preventDefault();
                alert(mensaje);
            }
        });
    }
})();

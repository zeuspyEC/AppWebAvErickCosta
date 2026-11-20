// PoliMusic V2 - reproductor: una canción a la vez y conteo de reproducciones
(function () {
    'use strict';
    var reproductores = document.querySelectorAll('audio[data-id]');

    Array.prototype.forEach.call(reproductores, function (audio) {
        var contado = false;

        audio.addEventListener('play', function () {
            Array.prototype.forEach.call(reproductores, function (otro) {
                if (otro !== audio) otro.pause();
            });
            if (contado) return;
            contado = true;

            var xhr = new XMLHttpRequest();
            xhr.open('POST', 'Play.ashx');
            xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
            xhr.onload = function () {
                if (xhr.status !== 204) return;
                var contador = document.getElementById('plays-' + audio.getAttribute('data-id'));
                if (contador) contador.textContent = Number(contador.textContent) + 1;
            };
            xhr.send('id=' + encodeURIComponent(audio.getAttribute('data-id')));
        });

        // Al terminar, la siguiente vez que se reproduzca vuelve a contar
        audio.addEventListener('ended', function () { contado = false; });
    });
})();

// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
let palabra;
let letrasEncontradas;
let intentos;
finJuego = document.getElementById('FIN'); 
const pantalla = document.getElementById('pantalla')
const intentos2 = document.getElementById('intentos')
function iniciar(nuevaPalabra)
{
    letrasEncontradas = [];
    palabra = nuevaPalabra;
    intentos = 0;
    
    for (let i = 0; i < palabra.length; i++) {
        letrasEncontradas.push("_");
    }
    actualizarPantalla();
    intentos2.textContent = intentos;
    finJuego.style.display = "none";
}
function hacerIntento()
{
    let letraInput = document.getElementById("letra");
    let letra = letraInput.value.trim().toLowerCase();
    if(letra.length === 1)
    {
        let encontradas = buscarPosiciones(letra);
        if(encontradas.length > 0){
            for(let i = 0; i <encontradas.length; i++)
            {
            letrasEncontradas[encontradas[i]] = letra;
            }
        }else{
            intentos++;
        }
    }
    letraInput.value = "";
    intentos2.textContent = intentos;
    actualizarPantalla();
}

function buscarPosiciones(letraBuscada) {
    let letras = palabra.split('');

    let indicesConNull = letras.map((letra, indice) => {
        if (letra === letraBuscada) {
            return indice;
        } else {
            return null;
        }
    });
    let indices = indicesConNull.filter(indice => indice !== null);
    return indices;
}

function arriesgarPalabra() {
    let palabraInput = document.getElementById("letra");
    let palabraEnviada = palabraInput.value.trim().toLowerCase();
    
    if (palabra == palabraEnviada) {
        finJuego.style.display = "inline";
    }
    
    palabraInput.value = "";
}
function actualizarPantalla() {
    pantalla.textContent = letrasEncontradas.join(" ");
}



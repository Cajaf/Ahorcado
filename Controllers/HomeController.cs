using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AhorcadoORT.Models;

namespace AhorcadoORT.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }
        //Juego Juegos = new Juego();
        //HttpContext.Session.SetString("juego",Objeto.convertirObjetoAString(Juegos));

        //string Juegostring  = HttpContext.Session.GetString("juego");  
        //Juego Juegos2 = Objeto.convertirStringAObjeto<Juego>(Juegostring);
    public IActionResult Index()
    {
        if(HttpContext.Session.GetString("juego") != null)
        {
        string Juegostring  = HttpContext.Session.GetString("juego");  
        Juego Juegos = Objeto.convertirStringAObjeto<Juego>(Juegostring);
        ViewBag.jugadores = Juegos.Jugadores;
        }
        else{
            ViewBag.jugadores = "no hay jugadores registrados";
        }
        
        return View();
    }
        public IActionResult Comenzar(string username, int dificultad)
    {
        if(HttpContext.Session.GetString("juego") == null)
        {
        Juego Juegos = new Juego();
        Juegos.InicializarJuego(username, dificultad);
        HttpContext.Session.SetString("juego",Objeto.convertirObjetoAString(Juegos));
        }
        return RedirectToAction("comenzar2");
    }
    public IActionResult Comenzar2(string username, int dificultad)
    {
    string Juegostring  = HttpContext.Session.GetString("juego");  
    Juego Juegos2 = Objeto.convertirStringAObjeto<Juego>(Juegostring);
     ViewBag.Nombre = Juegos2.JugadorActual.Nombre;
     ViewBag.Palabra = Juegos2.PalabraActual;
     return View("juego");
    }

    public IActionResult FinJuego(int intentos)
    {
    string Juegostring  = HttpContext.Session.GetString("juego");  
    Juego Juegos2 = Objeto.convertirStringAObjeto<Juego>(Juegostring);
    Juegos2.FinJuego(intentos);
    HttpContext.Session.SetString("juego",Objeto.convertirObjetoAString(Juegos2));
    return View("index");
    }


}

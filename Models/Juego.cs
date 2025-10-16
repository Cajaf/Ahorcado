using Newtonsoft.Json;
public class Juego
{
[JsonProperty]
public List<Palabra> ListaPalabras{get;private set;}
[JsonProperty]
public List<Usuario> Jugadores{get;private set;}
[JsonProperty]
public Usuario JugadorActual{get;private set;}
[JsonProperty]
public string PalabraActual{get;private set;}


private void llenarListaPalabras()
{
        ListaPalabras = new List<Palabra>();
        ListaPalabras.Add(new Palabra("cielo", 1));
        ListaPalabras.Add(new Palabra("agua", 1));
        ListaPalabras.Add(new Palabra("luz", 1));
        ListaPalabras.Add(new Palabra("sol", 1));
        ListaPalabras.Add(new Palabra("pan", 1));
        ListaPalabras.Add(new Palabra("flor", 1));
        ListaPalabras.Add(new Palabra("viento", 1));
        ListaPalabras.Add(new Palabra("piedra", 1));
        ListaPalabras.Add(new Palabra("luna", 1));
        ListaPalabras.Add(new Palabra("mesa", 1));       
        ListaPalabras.Add(new Palabra("espejo", 2));
        ListaPalabras.Add(new Palabra("cuerpo", 2));
        ListaPalabras.Add(new Palabra("teatro", 2));
        ListaPalabras.Add(new Palabra("libro", 2));
        ListaPalabras.Add(new Palabra("camino", 2));
        ListaPalabras.Add(new Palabra("puerta", 2));
        ListaPalabras.Add(new Palabra("esquina", 2));
        ListaPalabras.Add(new Palabra("puente", 2));
        ListaPalabras.Add(new Palabra("reloj", 2));
        ListaPalabras.Add(new Palabra("montaña", 2));
        ListaPalabras.Add(new Palabra("acantilado", 3));
        ListaPalabras.Add(new Palabra("examen", 3));
        ListaPalabras.Add(new Palabra("revolución", 3));
        ListaPalabras.Add(new Palabra("fórmula", 3));
        ListaPalabras.Add(new Palabra("catedral", 3));
        ListaPalabras.Add(new Palabra("ciencia", 3));
        ListaPalabras.Add(new Palabra("invierno", 3));
        ListaPalabras.Add(new Palabra("fortaleza", 3));
        ListaPalabras.Add(new Palabra("biblioteca", 3));
        ListaPalabras.Add(new Palabra("relámpago", 3));
        ListaPalabras.Add(new Palabra("reconstrucción", 4));
        ListaPalabras.Add(new Palabra("psicología", 4));
        ListaPalabras.Add(new Palabra("ontología", 4));
        ListaPalabras.Add(new Palabra("anticonstitucionalmente", 4));
        ListaPalabras.Add(new Palabra("hipotético", 4));
        ListaPalabras.Add(new Palabra("paradigma", 4));
        ListaPalabras.Add(new Palabra("metamúsica", 4));
        ListaPalabras.Add(new Palabra("agazapado", 4));
        ListaPalabras.Add(new Palabra("psiquiatra", 4));
        ListaPalabras.Add(new Palabra("quimioterapia", 4));
}
public void InicializarJuego(string usuario,int dificultad)
{
JugadorActual = new Usuario(usuario);
Jugadores = new List<Usuario>();
llenarListaPalabras();
PalabraActual = CargarPalabra(dificultad);
}
public string CargarPalabra(int dificultad)
{
Palabra palabraCargada = null;
int numeroAleatorio;
Random random = new Random();

 if (dificultad == 1)
        {
        numeroAleatorio = random.Next(0, 10);
        palabraCargada = ListaPalabras[numeroAleatorio];
        }
        else if(dificultad == 2)
                {
                numeroAleatorio = random.Next(10,20);
                palabraCargada = ListaPalabras[numeroAleatorio];
                }else if(dificultad == 3)
                        {               
                        numeroAleatorio = random.Next(20,30);
                        palabraCargada = ListaPalabras[numeroAleatorio];

                        }else if(dificultad == 4)
                                {
                                numeroAleatorio = random.Next(30,40);
                                palabraCargada = ListaPalabras[numeroAleatorio];
                                }

return palabraCargada.Texto;
}
public void FinJuego(int Intentos)
{
JugadorActual.aumentarIntentos(Intentos);
Jugadores.Add(JugadorActual);
JugadorActual = null;

}
public List<Usuario> DevolverListaUsuarios()
{

List<Usuario> listaOrdenada = Jugadores;
listaOrdenada = listaOrdenada.OrderBy(u => u.CantidadIntentos).ToList();
return listaOrdenada;
}


        }


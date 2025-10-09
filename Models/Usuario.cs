using Newtonsoft.Json;
public class Usuario
{
[JsonProperty]
public string Nombre{get;private set;}
[JsonProperty]
public int CantidadIntentos{get;private set;}

public Usuario(string Nombre)
{
this.Nombre=Nombre;
this.CantidadIntentos= 0;
}
public void aumentarIntentos(int Intentos)
{

this.CantidadIntentos = Intentos;

}
}
using PonchadoRRHH.Persistencia;
using PonchadoRRHH.Presentacion;
using PonchadoRRHH.Datos;

class Program
{
    static void Main(string[] args)
    {
        var factory = new RepositorioFactory();
        var repos = factory.SeleccionarRepositorio();

        var menu = new MenuPrincipal(repos);
        menu.Mostrar();
    }
}
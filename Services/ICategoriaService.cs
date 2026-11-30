using Proyecto_Final_CapyGames_Back.Models;

public interface ICategoriaService
{
    List<Categoria> ObtenerTodas();

    List<Categoria> ObtenerTodasAdmin();

    Categoria? ObtenerPorId(int id);
    Categoria Agregar(Categoria nuevaCategoria);
    bool Actualizar(int id, Categoria categoria);
    bool Eliminar(int id);
}
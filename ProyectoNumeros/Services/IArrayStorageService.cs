using ProyectoNumeros.Models;

namespace ProyectoNumeros.Services
{
    public interface IArrayStorageService
    {

        int AddArray(List<int> numbers);

        IReadOnlyList<List<int>> GetArrays();

        DuplaResult ProcessDupla(int numero1, int numero2);
    }
}

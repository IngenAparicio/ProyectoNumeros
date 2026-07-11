using ProyectoNumeros.Models;

namespace ProyectoNumeros.Services
{

    public class ArrayStorageService : IArrayStorageService
    {
        private readonly List<List<int>> _arrays = new();
        private readonly object _lock = new();

        public int AddArray(List<int> numbers)
        {
            lock (_lock)
            {
                _arrays.Add(numbers);
                return _arrays.Count - 1; 
            }
        }

        public IReadOnlyList<List<int>> GetArrays()
        {
            lock (_lock)
            {
                
                return _arrays.Select(a => new List<int>(a)).ToList();
            }
        }

        public DuplaResult ProcessDupla(int numero1, int numero2)
        {
            List<int>? arr1;
            List<int>? arr2;

            lock (_lock)
            {
                arr1 = _arrays.FirstOrDefault(a => a.Contains(numero1));
                arr2 = _arrays.FirstOrDefault(a => a.Contains(numero2));
            }

            if (arr1 is null || arr2 is null)
            {
                var faltante = arr1 is null ? numero1 : numero2;
                return new DuplaResult
                {
                    Found = false,
                    Message = $"No se encontró ningún array guardado que contenga el número {faltante}."
                };
            }

            
            var comunes = new List<int>();
            int minLen = Math.Min(arr1.Count, arr2.Count);

            for (int i = 0; i < minLen; i++)
            {
                if (arr1[i] == arr2[i])
                {
                    comunes.Add(arr1[i]);
                }
                else
                {
                    break;
                }
            }

            if (comunes.Count == 0)
            {
                return new DuplaResult
                {
                    Found = false,
                    Message = "Los arrays no comparten números consecutivos desde la posición 0.",
                    Array1 = arr1,
                    Array2 = arr2
                };
            }

            return new DuplaResult
            {
                Found = true,
                Resultado = comunes[^1], // último número de la secuencia común
                Array1 = arr1,
                Array2 = arr2,
                SecuenciaComun = comunes,                
            };
        }
    }
}

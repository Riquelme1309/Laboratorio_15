using Laboratorio_15.Models;

namespace Laboratorio_15.Services
{
    public class ZooService
    {
        public List<Animal> Animales { get; private set; } = new();

        public void Agregar(Animal animal)
        {
            Animales.Add(animal);
        }
    }
}

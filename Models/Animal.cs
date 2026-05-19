namespace Laboratorio_15.Models
{
    public abstract class Animal
    {
        public string NombrePropio { get; set; } = "";
        public string Especie { get; set; } = "";
        public string TipoAlimentacion { get; set; } = "";
        public int TiempoMaximoVida { get; set; }

        // Para saber qué tipo es al mostrar en lista
        public abstract string TipoAnimal { get; }
    }
}

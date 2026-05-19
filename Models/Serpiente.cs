namespace Laboratorio_15.Models
{
    public class Serpiente : Animal
    {
        public bool EsVenenosa { get; set; }
        public double LongitudMaxima { get; set; } // en metros

        public override string TipoAnimal => "Serpiente";
    }
}

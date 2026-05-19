namespace Laboratorio_15.Models
{
    public class Ave : Animal
    {
        public bool Vuela { get; set; }
        public int PeriodoIncubacion { get; set; } // en días

        public override string TipoAnimal => "Ave";
    }
}

namespace WebAppVeterinaria.Models
{
    public class Mascotas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string NombreDueño { get; set; }

        public int idEspecie { get; set; }
        public Especie? Especie { get; set; }

    }
}

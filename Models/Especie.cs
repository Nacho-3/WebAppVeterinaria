namespace WebAppVeterinaria.Models
{
    public class Especie
    {
        public int Id { get; set; }
        public string NombreEspecie { get; set; }

        public List<Mascotas> Mascotas { get; set; }
    }
}

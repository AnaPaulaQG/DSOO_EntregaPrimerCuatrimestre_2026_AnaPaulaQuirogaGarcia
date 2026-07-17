using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SistemaVeterinaria
{
    public class MascotaDuenio
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string NombreDuenio { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }

        public string NombreMascota { get; set; }
        public string Raza { get; set; }
        public string Peso { get; set; }
        public string Especie { get; set; }
        public string Edad { get; set; }
    }
}
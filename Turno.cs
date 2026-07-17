using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SistemaVeterinaria
{
    public class Turno
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Mascota { get; set; }
        public string Veterinario { get; set; } // Acá irá "Dr. Ibañez", "Dra. Garcia", etc.
        public string Fecha { get; set; }
        public string Hora { get; set; }
        public string Motivo { get; set; }
        public string Estado { get; set; } // "Pendiente", "Confirmado", "Cancelado"
    }
}
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SistemaVeterinaria
{
    public class Usuario
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("nombreUsuario")]
        public string NombreUsuario { get; set; }

        [BsonElement("contrasenia")]
        public string Contrasenia { get; set; }

        [BsonElement("rol")]
        public string Rol { get; set; } // "Admin", "Recepcionista", "Veterinario"

        [BsonElement("habilitado")]
        public bool Habilitado { get; set; }

        // Propiedad global en memoria para saber quién inició sesión
        public static Usuario SesionActiva { get; set; }
    }
}

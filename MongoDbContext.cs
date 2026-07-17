using DSOO_EntregaPrimerCuatrimestre_2026;
using MongoDB.Driver;

namespace SistemaVeterinaria
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext()
        {
            // Se conecta a la URI local que configuraste en Compass
            var client = new MongoClient("mongodb://localhost:27017");
            // Apuesta a la base de datos que creaste en la captura anterior
            _database = client.GetDatabase("VeterinariaDB");
        }

        // Estas propiedades mapean tus 3 colecciones de Compass con C#
        public IMongoCollection<Usuario> Usuarios => _database.GetCollection<Usuario>("Usuarios");
        public IMongoCollection<MascotaDuenio> MascotasDuenios => _database.GetCollection<MascotaDuenio>("MascotaDuenios");
        public IMongoCollection<Turno> Turnos => _database.GetCollection<Turno>("Turnos");
    }
}
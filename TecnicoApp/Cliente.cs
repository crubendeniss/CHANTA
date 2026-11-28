namespace TecnicoApp
{
    // Clase entidad: representa una fila de la tabla CLIENTE
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; }
        public string Dni { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public int IdDistrito { get; set; }
    }
}

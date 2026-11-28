namespace TecnicoApp
{
    // Guarda quien inicio sesion mientras el programa esta abierto
    public static class Sesion
    {
        public const string ADMINISTRADOR = "ADMINISTRADOR";
        public const string RECEPCIONISTA = "RECEPCIONISTA";
        public const string TECNICO = "TECNICO";

        public static int IdUsuario { get; set; }
        public static string Usuario { get; set; }
        public static string Rol { get; set; }
        public static int IdTecnico { get; set; }   // 0 si no es tecnico
        public static int IdSede { get; set; }      // distrito de la sede (0 si no tiene)
        public static string Sede { get; set; }

        public static void Cerrar()
        {
            IdUsuario = 0;
            Usuario = "";
            Rol = "";
            IdTecnico = 0;
            IdSede = 0;
            Sede = "";
        }
    }
}

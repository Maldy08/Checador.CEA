using System;

namespace Checador.CEA
{
    public class RelojChecador
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Ip { get; set; }
        public string Puerto { get; set; }
        public string Modelo { get; set; }
        public string Serie { get; set; }
        public string Estatus { get; set; } // 'A' o 'C'

        // Propiedad auxiliar para mostrar "Activo/Inactivo" en lugar de A/C en el grid
        public string EstatusDescripcion => Estatus == "A" ? "ACTIVO" : "INACTIVO";
    }
}
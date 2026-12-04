using System;
using System.Collections.Generic;

namespace RestoOS.Models
{
    public class Category
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        /// <summary>Id en la tabla Categoria (0 = aún no guardada).</summary>
        public int DbId { get; set; }
        public string Name { get; set; }
        public int Position { get; set; } = 0;
        /// <summary>Estación de cocina que recibe sus platos (null = no se envían al KDS).</summary>
        public int? EstacionId { get; set; }
        /// <summary>Nombre de la estación (solo para mostrar).</summary>
        public string EstacionNombre { get; set; }
        public List<Guid> ItemIds { get; set; } = new List<Guid>();
    }
}

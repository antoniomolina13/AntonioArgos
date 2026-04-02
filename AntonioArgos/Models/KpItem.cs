using System;
using System.Collections.Generic;
using System.Text;

namespace AntonioArgos.Models
{
    public class KpItem
    {
        public int Value { get; set; }          // El número Kp
        public string Description { get; set; } // Texto: Tranquilo, Inestable, Tormenta
        public Color Color { get; set; }        // Color de la tarjeta
    }
}


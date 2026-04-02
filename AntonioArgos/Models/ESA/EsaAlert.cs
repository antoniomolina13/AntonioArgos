using System;
using System.Collections.Generic;
using System.Text;

namespace AntonioArgos.Models.ESA
{
    public class EsaAlert
    {
        public string issued { get; set; }   // Fecha/hora del aviso
        public string type { get; set; }     // Tipo de alerta (G1, G2, R1, S1, etc.)
        public string message { get; set; }  // Descripción del evento
    }
}


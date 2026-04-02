using System;
using System.Collections.Generic;
using System.Text;

namespace AntonioArgos.Models.NASA
{
    public class NasaNeo
    {
        public string id { get; set; }
        public string name { get; set; }
        public EstimatedDiameter estimated_diameter { get; set; }
        public List<CloseApproachData> close_approach_data { get; set; }
    }

}

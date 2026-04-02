using System;
using System.Collections.Generic;
using System.Text;

namespace AntonioArgos.Models.NASA
{
    public class CloseApproachData
    {
        public string close_approach_date { get; set; }
        public RelativeVelocity relative_velocity { get; set; }
        public MissDistance miss_distance { get; set; }
    }

}

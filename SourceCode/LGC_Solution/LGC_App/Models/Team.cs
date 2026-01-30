using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace LGC_App.Models
{
    public class Team
    {
        public int Id { get; set; }
        public string TeamName { get; set; }
        public string Coach { get; set; }
        public string Stadium { get; set; }
        public string LogoPath { get; set; } // Đường dẫn đến ảnh trong folder Assets
    }
}

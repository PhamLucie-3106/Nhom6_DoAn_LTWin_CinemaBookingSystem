using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

using System.ComponentModel.DataAnnotations;

namespace CinemaBookingSystem.DAL.Models
{
    public class VaiTro
    {
        public int VaiTroId { get; set; }
        public string TenVaiTro { get; set; } = "";
        public string? MoTa { get; set; }
    }
}

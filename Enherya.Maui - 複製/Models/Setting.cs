using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enherya.Maui.Models
{
    public class Setting
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string? AppLocation { get; set; }

        public string? ExecLocation { get; set; }

        public string? UserName { get; set; }
        
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostelMngmt.Models
{
    internal class Student
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public int RoomNumber { get; set; }

        public string Department { get; set; }

        public DateTime AdmissionDate { get; set; }
    }

}

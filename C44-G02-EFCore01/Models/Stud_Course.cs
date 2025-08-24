using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EFCore01.Models
{
    [PrimaryKey(nameof(stud_id) , nameof(course_id))]
    internal class Stud_Course
    {
        public int stud_id { get; set; }

        public int course_id { get; set; }

        public int Grade { get; set; }

    }
}

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EFCore01.Models
{
    [PrimaryKey(nameof(Ins_id) , nameof(Coursee_id))]
    internal class Course_Ins
    {
        public int Ins_id { get; set; }
        public int Coursee_id { get; set; }
        public int evaluate { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EFCore01.Models
{
    internal class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        [Required]
        [Column(TypeName ="VarChar")]
        [MaxLength(20)]
        public string FName { get; set; }
        public string LName { get; set; }
        public string Address { get; set; }   

        public int Age { get; set; }
        [NotMapped]
        public int MyProperty { get; set; }
        public int Dept_id { get; set; }
    }
}

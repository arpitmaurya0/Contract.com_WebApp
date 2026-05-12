using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class User_Details
    {
        [Key]
        public int User_ID { get; set; }
        [Required]
        public string User_First_Name { get; set; }
        [Required]
        public string User_Last_Name { get; set; }
        [Required]
        [EmailAddress]
        public string User_EmailId { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string User_Password { get; set; }
    }
}

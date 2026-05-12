using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class Employee_Details
    {
        [Key]
        public int Employee_ID { get; set; }
        [Required]
        public string Employee_Full_Name { get; set; }
        [Required]
        public string Employee_Address { get; set; }
        [Required]
        public string Employee_Phone {  get; set; }
        [Required]
        public string Employee_Company { get; set; }
        [Required]
        public DateTime Employee_Join_Date {  get; set; }
        [Required]
        [Range(1,50)]
        public Decimal Employee_Experience { get; set; }
        [Required]
        public string Employee_Career_Level {  get; set; }
        [Required]
        public string Employee_Skill {  get; set; }
        [Required]
        public DateTime Off_Shore_Start_Date {  get; set; }
        [Required]
        public DateTime Off_Shore_End_Date {  get; set; }

    }
}

using OnlineLectureManagement.Model.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OnlineLectureManagement.Model.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string FullName { get; set; }

        [StringLength(200)]
        public string Description { get; set; }

        public UserRole Role { get; set; }

        public ICollection<ProgramUser>? ProgramUsers { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace TermProject.Models
{
    public class SportsActivities
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200, ErrorMessage = "Please enter your activity sport in less than 200 letters. ")]
        public String? SportActivity { get; set; }

       
        [StringLength(300, ErrorMessage = "[Please describe your equipment in 300 letters or shorter.")]
        public String? EquipmentType { get; set; }

        public double? EquipmentAmount { get; set; }

        public int? NumberOfPlayers { get; set; }

        public int? NumberOfTeams { get; set; }

        public string? Organizations { get; set; }

        public decimal? PracticeTime { get; set; }
    }
}

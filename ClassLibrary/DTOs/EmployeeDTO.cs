using System;
using System.ComponentModel.DataAnnotations;
using Npgsql;

namespace ClassLibrary.DTOs
{
    public class EmployeeDTO(int id = default, string name = "", DateOnly bday = default, string ssn = "", DateOnly hdate = default, DateOnly? tdate = null)
    {
        [Required]
        public int Id { get; set; } = id;

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = name;

        [Required]
        public DateOnly Birthdate { get; set; } = bday;

        [Required]
        [StringLength(11)]
        public string Ssn { get; set; } = ssn;

        [Required]
        public DateOnly Hiredate { get; set; } = hdate;

        public DateOnly? Terminationdate { get; set; } = tdate;
    }
}
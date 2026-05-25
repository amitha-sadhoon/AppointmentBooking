using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AppointmentBooking.Data.Models
{
    public class Appointment
    {
        [Required]
        public int Id { get; set; }
        [Required]
        [MaxLength(30)]

        public string PatientName { get; set; }
        [Required]
        

        public string Email { get; set; }
        [Required]
        

        public DateTime AppointmentDate { get; set; }
        [Required]

        public string Reason { get; set; }
        [Required]

        public string Status { get; set; }
        
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedTrackApp.Models
{
    public class Appointment
    {
        public string Id { get; set; }
        public string PatientId { get; set; }
        public string? PatientName { get; set; }
        public string DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public string Result { get; set; }
    }
}

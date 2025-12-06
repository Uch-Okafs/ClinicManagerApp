using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagerApp.Core.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int PractitionerId { get; set; }
        public DateTime StartTime { get; set; }
        public int Duration { get; set; }
        public string ClinicalIndication { get; set; } = "";

        public DateTime EndTime { get { return StartTime + TimeSpan.FromMinutes(Duration); } }
        // readonly property computed from appointment start time and duration

        
    }
}

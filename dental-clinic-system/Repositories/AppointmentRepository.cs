using System;
using System.Collections.Generic;
using System.Linq;
using Dclinic__system.Data;
using Dclinic__system.Models;

namespace Dclinic__system.Repositories
{
    public class AppointmentRepository : Repository<Appointment>
    {
        public AppointmentRepository(DentalClinicContext context) : base(context)
        {
        }

        // Check if appointment already exists for the same doctor at the same time
        public bool IsAppointmentConflict(string doctorName, DateTime date, string time, int? excludeAppointmentId = null)
        {
            var query = _dbSet.Where(a => 
                a.DoctorName == doctorName && 
                a.ApDate == date && 
                a.ApTime == time);

            // Exclude current appointment when updating
            if (excludeAppointmentId.HasValue)
            {
                query = query.Where(a => a.ApId != excludeAppointmentId.Value);
            }

            return query.Any();
        }

        // Get appointments by doctor name
        public IEnumerable<Appointment> GetByDoctor(string doctorName)
        {
            return _dbSet.Where(a => a.DoctorName == doctorName).ToList();
        }

        // Get appointments by patient name
        public IEnumerable<Appointment> GetByPatient(string patientName)
        {
            return _dbSet.Where(a => a.PatientName == patientName).ToList();
        }

        // Get appointments by date
        public IEnumerable<Appointment> GetByDate(DateTime date)
        {
            return _dbSet.Where(a => a.ApDate == date).ToList();
        }

        // Get upcoming appointments
        public IEnumerable<Appointment> GetUpcomingAppointments()
        {
            var today = DateTime.Today;
            return _dbSet.Where(a => a.ApDate >= today)
                        .OrderBy(a => a.ApDate)
                        .ThenBy(a => a.ApTime)
                        .ToList();
        }
    }
}

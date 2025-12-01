using System;
using System.Collections.Generic;
using System.Linq;
using Dclinic__system.Data;
using Dclinic__system.Models;

namespace Dclinic__system.Repositories
{
    public class PrescriptionRepository : Repository<Prescription>
    {
        public PrescriptionRepository(DentalClinicContext context) : base(context)
        {
        }

        // Get prescriptions by patient name
        public IEnumerable<Prescription> GetByPatient(string patientName)
        {
            return _dbSet.Where(p => p.PatName == patientName).ToList();
        }
    }
}

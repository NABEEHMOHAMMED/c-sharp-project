using System.Collections.Generic;
using System.Linq;
using Dclinic__system.Data;
using Dclinic__system.Models;

namespace Dclinic__system.Repositories
{
    public class DoctorRepository : Repository<Doctor>
    {
        public DoctorRepository(DentalClinicContext context) : base(context)
        {
        }

        // Get doctor by phone number
        public Doctor GetByPhone(string phone)
        {
            return _dbSet.FirstOrDefault(d => d.DocPhone == phone);
        }

        // Search doctors by name
        public IEnumerable<Doctor> SearchByName(string name)
        {
            return _dbSet.Where(d => d.DocName.Contains(name)).ToList();
        }
    }
}

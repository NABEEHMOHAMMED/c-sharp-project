using Dclinic__system.Data;
using Dclinic__system.Models;

namespace Dclinic__system.Repositories
{
    /// <summary>
    /// Repository for Patient entity operations
    /// </summary>
    public class PatientRepository : Repository<Patient>
    {
        public PatientRepository(DentalClinicContext context) : base(context)
        {
        }

        // Custom methods can be added here if needed
        // For example: GetPatientsByGender, SearchPatients, etc.
    }
}

using Dclinic__system.Data;

namespace Dclinic__system.Repositories
{
    /// <summary>
    /// Repository for Treatment entity operations
    /// </summary>
    public class TreatmentRepository : Repository<Models.Treatment>
    {
        public TreatmentRepository(DentalClinicContext context) : base(context)
        {
        }

        // Custom methods can be added here if needed
        // For example: GetTreatmentsByCost, SearchTreatments, etc.
    }
}

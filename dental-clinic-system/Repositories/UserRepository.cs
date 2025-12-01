using System.Linq;
using Dclinic__system.Data;
using Dclinic__system.Models;

namespace Dclinic__system.Repositories
{
    /// <summary>
    /// Repository for User entity operations
    /// </summary>
    public class UserRepository : Repository<User>
    {
        public UserRepository(DentalClinicContext context) : base(context)
        {
        }

        /// <summary>
        /// Get user by username
        /// </summary>
        public User GetByUsername(string username)
        {
            return _dbSet.FirstOrDefault(u => u.UserName == username);
        }

        /// <summary>
        /// Validate user credentials for login
        /// </summary>
        public User ValidateUser(string username, string password)
        {
            return _dbSet.FirstOrDefault(u => 
                u.UserName == username && 
                u.UserPassword == password);
        }
    }
}

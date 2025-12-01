using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Dclinic__system.Repositories
{
    public interface IRepository<T> where T : class
    {
        // Get all entities
        IEnumerable<T> GetAll();

        // Get entity by ID
        T GetById(int id);

        // Find entities by condition
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);

        // Add new entity
        void Add(T entity);

        // Add multiple entities
        void AddRange(IEnumerable<T> entities);

        // Update entity
        void Update(T entity);

        // Delete entity
        void Delete(T entity);

        // Delete entity by ID
        void Delete(int id);

        // Delete multiple entities
        void DeleteRange(IEnumerable<T> entities);

        // Get count
        int Count();

        // Get count with condition
        int Count(Expression<Func<T, bool>> predicate);

        // Save changes
        void Save();
    }
}

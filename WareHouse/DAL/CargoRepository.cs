using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DAL
{
    public class CargoRepository : RepositoryBase, IRepository<Cargo>
    {
        public int Delete(Cargo entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Deleted;
            return db.SaveChanges();
        }

        public List<Cargo> FindAll(string keyword)
        {
            return db.Cargo.Where(c => c.Name.Contains(keyword)).ToList();
        }

        public Cargo GetEntity(int id)
        {
            return db.Cargo.FirstOrDefault(c => c.Id == id);
        }

        public List<Cargo> GetList()
        {
            return db.Cargo.ToList();
        }

        public int Insert(Cargo entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Added;
            return db.SaveChanges();
        
        }

        public int Update(Cargo entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Modified;
            return db.SaveChanges();
        }
    }
}

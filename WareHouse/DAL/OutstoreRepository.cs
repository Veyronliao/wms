using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DAL
{
    internal class OutstoreRepository : RepositoryBase, IRepository<Entities.Outstore>
    {
        public int Delete(Outstore entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Deleted;
            return db.SaveChanges();
        }

        public List<Outstore> FindAll(string keyword)
        {
            throw new NotImplementedException();
        }

        public Outstore GetEntity(int id)
        {
            return db.Outstore.FirstOrDefault(c => c.Id == id);
        }

        public List<Outstore> GetList()
        {
            return db.Outstore.ToList();
        }

        public int Insert(Outstore entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Added;
            return db.SaveChanges();
        }

        public int Update(Outstore entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Modified;
            return db.SaveChanges();
        }
    }
}

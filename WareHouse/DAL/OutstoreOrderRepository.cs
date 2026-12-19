using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WareHouseManagerSystem.DAL
{
    internal class OutstoreOrderRepository:RepositoryBase,IRepository<Entities.OutstoreOrder>
    {
        public int Delete(Entities.OutstoreOrder entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Deleted;
            return db.SaveChanges();
        }
        public List<Entities.OutstoreOrder> FindAll(string keyword)
        {
            throw new NotImplementedException();
        }
        public Entities.OutstoreOrder GetEntity(int id)
        {
            return db.OutstoreOrder.FirstOrDefault(c => c.Id == id);
        }
        public List<Entities.OutstoreOrder> GetList()
        {
            return db.OutstoreOrder.ToList();
        }
        public int Insert(Entities.OutstoreOrder entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Added;
            return db.SaveChanges();
        }
        public int Update(Entities.OutstoreOrder entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Modified;
            return db.SaveChanges();
        }
    
    }
}

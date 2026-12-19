using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DAL
{
    public class SupplierRepository:RepositoryBase,IRepository<Supplier>
    {
        public int Insert(Supplier entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Added;
            return db.SaveChanges();
        }
        public int Update(Supplier entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Modified;
            return db.SaveChanges();
        }
        public int Delete(Supplier entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Deleted;
            return db.SaveChanges();
        }
        public Supplier GetEntity(int id)
        {
            return db.Supplier.FirstOrDefault(c => c.Id == id);
        }
        public List<Supplier> GetList()
        {
            return db.Supplier.ToList();
        }
        public List<Supplier> FindAll(string keyword)
        {
            return db.Supplier.Where(c => c.Name.Contains(keyword)).ToList();
        }
    
    }
}

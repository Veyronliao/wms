using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DAL
{
    public  class WarehouseRepository:RepositoryBase,IRepository<Warehouse>
    {
        public int Insert(Warehouse entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Added;
            return db.SaveChanges();
        }
        public int Update(Warehouse entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Modified;
            return db.SaveChanges();
        }
        public int Delete(Warehouse entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Deleted;
            return db.SaveChanges();
        }
        public Warehouse GetEntity(int id)
        {
            return db.Warehouse.FirstOrDefault(c => c.Id == id);
        }
        public List<Warehouse> GetList()
        {
            return db.Warehouse.ToList();
        }
        public List<Warehouse> FindAll(string keyword)
        {
            return db.Warehouse.Where(c => c.Name.Contains(keyword)).ToList();
        }
    
    }
}

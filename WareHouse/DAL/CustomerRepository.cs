using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DAL
{
    public class CustomerRepository:RepositoryBase, IRepository<Customer>
    {
        public int Delete(Customer entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Deleted;
            return db.SaveChanges();
        }
        public List<Customer> FindAll(string keyword)
        {
            return db.Customer.Where(c => c.Name.Contains(keyword)).ToList();
        }
        public Customer GetEntity(int id)
        {
            return db.Customer.FirstOrDefault(c => c.Id == id);
        }
        public List<Customer> GetList()
        {
            return db.Customer.ToList();
        }
        public int Insert(Customer entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Added;
            return db.SaveChanges();
        }
        public int Update(Customer entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Modified;
            return db.SaveChanges();
        }   
    
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DAL
{
    public class MemberRepository:RepositoryBase,IRepository<Member>
    {
       public int Delete(Member entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Deleted;
            return db.SaveChanges();
        }

        public List<Member> FindAll(string keyword)
        {
            return db.Member.Where(m=>m.Name.Contains(keyword)).ToList();
        }

        public Member GetEntity(int id)
        {
            return db.Member.FirstOrDefault(m => m.Id == id);
        }

        public List<Member> GetList()
        {
            return db.Member.ToList();
        }

        public int Insert(Member entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Added;
            return db.SaveChanges();
        }

        public  int Update(Member entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Modified;
            return db.SaveChanges();
        }
    }
}

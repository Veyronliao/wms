using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.DTO;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DAL
{
    public  class InstoreOrderRepository:RepositoryBase, IRepository<InstoreOrder>
    {
        public int Insert(InstoreOrder entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Added;
            return db.SaveChanges();
        }
        public int Update(InstoreOrder entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Modified;
            return db.SaveChanges();
        }
        public int Delete(InstoreOrder entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Deleted;
            return db.SaveChanges();
        }
        public InstoreOrder GetEntity(int id)
        {
            return db.InstoreOrder.FirstOrDefault(c => c.Id == id);
        }
        public List<InstoreOrder> GetList()
        {
            return db.InstoreOrder.ToList();
        }
        public List<InstoreOrder> FindAll(string keyword)
        {
            throw new NotImplementedException();
        }
        public List<TResult> Search<TResult>(string sql,params SqlParameter[] parameters)
        {
            return db.Database
                .SqlQuery<TResult>(sql, parameters)
                .ToList();
        }
        // 查询单条记录
        public TResult FirstOrDefault<TResult>(
            string sql,
            params SqlParameter[] parameters)
        {
            return db.Database
                .SqlQuery<TResult>(sql, parameters)
                .FirstOrDefault();
        }
        public List<InstoreOrderDto> GetInstoreOrderQuerryData()
        {
            string sql = @"SELECT s.Name as suppliername,io.Name,ROW_NUMBER() OVER (ORDER BY io.Id DESC) AS Number,io.Id,io.InsertDate as InstoreTime
  FROM InstoreOrder io
  left join Supplier s on s.Id=io.SupplierId";
            return Search<InstoreOrderDto>(sql);
        }
    }
}

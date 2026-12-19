using ControlzEx.Standard;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.DTO;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DAL
{
    public class InstoreRepository:RepositoryBase, IRepository<Instore>
    {
        public int Delete(Instore entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Deleted;
            return db.SaveChanges();
        }
        public List<Instore> FindAll(string keyword)
        {
            throw new NotImplementedException();
        }
        public Instore GetEntity(int id)
        {
            return db.Instore.FirstOrDefault(c => c.Id == id);
        }
        public List<Instore> GetList()
        {
            return db.Instore.ToList();
        }
        public int Insert(Instore entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Added;
            return db.SaveChanges();
        }
        public int Update(Instore entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Modified;
            return db.SaveChanges();
        }
        public List<TResult> Search<TResult>(string sql, params SqlParameter[] parameters)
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
        public List<InstoreQueryDto> GetInstoresByOrderId(long orderId) 
        {
            string sql = @"SELECT i.Number as Quantity,i.Number*i.Price as TotalPrice,i.Price,i.InsertDate InsoreTime,w.Name as Warehousename,l.Name as LocationName,c.Name as Cargoname,s.Name Suppliername,ROW_NUMBER() OVER (ORDER BY i.Id DESC) AS RowNumber
  FROM [WarehouseDB].[dbo].[Instore] i left join InstoreOrder io on i.InstoreOrderId=io.Id
  left join Cargo c on i.CargoId=c.Id left join Location l on i.LocationId=l.Id 
  left join Warehouse w on w.Id=l.WarehouseId
  left join Supplier s on s.Id=io.SupplierId
  where io.Id=@Id";
            SqlParameter[] parameters ={new SqlParameter("@Id", SqlDbType.Int){Value = orderId } };
            return Search<InstoreQueryDto>(sql, parameters);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using WareHouseManagerSystem.DTO;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DAL
{
    public class LocationRepository : RepositoryBase, IRepository<Location>
    {
        public int Delete(Location entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Deleted;
            return db.SaveChanges();
        }

        public List<Location> FindAll(string keyword)
        {
            return db.Location.Where(c => c.Name.Contains(keyword)).ToList();
        }

        public Location GetEntity(int id)
        {
            return db.Location.FirstOrDefault(c => c.Id == id);
        }

        public List<Location> GetList()
        {
            return db.Location.ToList();
        }

        public int Insert(Location entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Added;
            return db.SaveChanges();
        }

        public int Update(Location entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Modified;
            return db.SaveChanges();
        }
        public List<TResult> Search<TResult>(
        string sql,
        params SqlParameter[] parameters)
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
        public List<LocationDto> SearchLocation(string sql, params SqlParameter[] parameters)
        {
            return db.Database
                .SqlQuery<LocationDto>(sql, parameters)
                .ToList();
        }

        public List<LocationDto> GetLocationList()
        {
            string sql = @"select l.*,w.Name as WarehouseName from Location l left join Warehouse w on l.WarehouseId=w.Id";
            return SearchLocation(sql);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WareHouseManagerSystem.DAL
{
    public  interface IRepository<T>  where T:class
    {
        int Insert(T entity);
        int Update(T entity);
        int Delete(T entity);
        T GetEntity(int id);
        List<T> GetList();
        List<T> FindAll(string keyword);
    }
}

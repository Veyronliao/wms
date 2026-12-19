using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DAL
{
    public abstract  class RepositoryBase
    {
        protected WarehouseDBEntities db=new WarehouseDBEntities();
    }
}

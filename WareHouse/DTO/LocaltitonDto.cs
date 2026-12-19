using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DTO
{
    public class LocationDto
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public string Name { get; set; }
        public Nullable<System.DateTime> InsertDate { get; set; }

        public string WarehouseName { get; set; }
    }
}

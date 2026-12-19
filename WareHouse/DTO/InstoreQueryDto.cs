using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WareHouseManagerSystem.DTO
{
    public class InstoreQueryDto
    {
        public long RowNumber { get; set; }
        public string CargoName { get; set; }
        public string WarehouseName { get; set; }
        public string SupplierName { get; set; }
        public string LocationName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public DateTime InsoreTime { get; set; }
    }
}

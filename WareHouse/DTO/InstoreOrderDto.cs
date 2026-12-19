using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WareHouseManagerSystem.DTO
{
    public class InstoreOrderDto
    {
        public long Number { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public string SupplierName { get; set; }

        public DateTime InstoreTime { get; set; }
    }
}

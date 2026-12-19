using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DTO
{
    public class InstoreDto:ObservableObject
    {
        public int Id { get; set; }
        public int InstoreOrderId { get; set; }
        public int CargoId { get; set; }
        public int LocationId { get; set; }
        public int Number { get; set; }
        public double Price { get; set; }
        public string Tag { get; set; }
        public Nullable<System.DateTime> InsertDate { get; set; }

        private Cargo seletedCargo = new Cargo();

        public Cargo SeletedCargo {
            get => seletedCargo;
            set => SetProperty(ref seletedCargo, value);
        }
        private Location selectedlocation = new Location();
        public Location SelectedLocation
        {
            get => selectedlocation;
            set { SetProperty(ref selectedlocation, value); }
        }
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.DTO
{
    public class OutStoreDto:ObservableObject
    {
        public int Id { get; set; }
        public int OutstoreOrderId { get; set; }
        public int CargoId { get; set; }
        public int LocationId { get; set; }
        public int Number { get; set; }
        public double Price { get; set; }
        public string Tag { get; set; }
        public Nullable<System.DateTime> InsertDate { get; set; }

        private Cargo selectedCargo = new Cargo();
        public Cargo SelectedCargo {
            get => selectedCargo;
            set => SetProperty(ref selectedCargo,value);
        }

        private Location selectedLocation = new Location();
        public Location SelectedLocation
        {
            get => selectedLocation;
            set => SetProperty(ref selectedLocation, value);
        }
    }
}

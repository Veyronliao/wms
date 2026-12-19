using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MahApps.Metro.Controls.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WareHouseManagerSystem.DAL;
using WareHouseManagerSystem.DTO;
using WareHouseManagerSystem.Entities;
using WareHouseManagerSystem.Views;

namespace WareHouseManagerSystem.ViewModels
{
    internal class OutStoreViewModel:ObservableObject
    {
        private IDialogCoordinator _dialogCoordinator;
        private CustomerRepository customerRepository = new CustomerRepository();
        private LocationRepository locationRepository = new LocationRepository();
        private WarehouseRepository warehouseRepository = new WarehouseRepository();
        private CargoRepository cargoRepository = new CargoRepository();
        //出库单
        private OutstoreOrder outstoreOrder = new OutstoreOrder();
        public OutstoreOrder OutstoreOrder {
            get => outstoreOrder;
            set => SetProperty(ref outstoreOrder,value);
        }
        //客户选中
        private Customer selectedCustomer = new Customer();
        public Customer SelectedCustomer
        {
            get => selectedCustomer;
            set => SetProperty(ref selectedCustomer, value);
        }
        //客户数据源
        private List<Customer> customers = new List<Customer>();
        public List<Customer> Customers
        {
            get => customers;
            set => SetProperty(ref customers, value);
        }

        //仓库选中
        private Warehouse selectedwarehouse = new Warehouse();
        public Warehouse SelectedWarehouse {
            get => selectedwarehouse;
            set => SetProperty(ref selectedwarehouse, value);
        }
        //仓库数据源
        private List<Warehouse> warehouses = new List<Warehouse>();
        public List<Warehouse> Warehouses
        {
            get => warehouses;
            set => SetProperty(ref warehouses, value);
        }
        //库位选中
        private List<Location> locations = new List<Location>();
        public List<Location> Locations {
            get => locations;
            set => SetProperty(ref locations, value);
        }
        //库位数据源
        private Location selectedlocation = new Location();
        public Location SelectLocation
        {
            get => selectedlocation;
            set => SetProperty(ref selectedlocation, value);
        }
        //物资数据源
        private List<Cargo> cargos = new List<Cargo>();
        public List<Cargo> Cargos {
            get => cargos;
            set => SetProperty(ref cargos,value);
        }
        //明细
        private OutStoreDto outstore = new OutStoreDto();
        public OutStoreDto Outstore
        {
            get => outstore;
            set => SetProperty(ref outstore, value);
        }
        private ObservableCollection<Outstore> outstores = new ObservableCollection<Outstore>();

        public ObservableCollection<Outstore> Outstores {
            get => outstores;
            set => SetProperty(ref outstores,value);
        }

        public ICommand WarehouseSelectionChangedCommand { get; }
        public ICommand LoadedOutStoreCommand { get; }
        public ICommand AddOutstoreCommand { get; }
        
        public ICommand CustomerSelectionChangedCommand { get; }

        public OutStoreViewModel() 
        {
            _dialogCoordinator = DialogCoordinator.Instance;
            LoadedOutStoreCommand = new RelayCommand(OnLoadedOutStoreCommand);
            AddOutstoreCommand=new RelayCommand(OnAddOutstoreCommand);
            WarehouseSelectionChangedCommand = new RelayCommand<Warehouse>(OnWarehouseSelectionChangedCommand);
            CustomerSelectionChangedCommand = new RelayCommand<Customer>(OnCustomerSelectionChangedCommand);
        }

        public void OnWarehouseSelectionChangedCommand(Warehouse warehouse) 
        {
            outstoreOrder.WarehouseId = warehouse.Id;
            Locations = locationRepository.GetList().Where(S => S.WarehouseId == warehouse.Id).ToList();
        }
        public void OnLoadedOutStoreCommand()
        {
            //初始化赋值
            OutstoreOrder.Name = UtilityHelper.GenerateInstoreNo();
            OnPropertyChanged(nameof(OutstoreOrder));
            Warehouses = warehouseRepository.GetList();
            Customers = customerRepository.GetList();
            Locations = locationRepository.GetList();
            Cargos = cargoRepository.GetList();
            if (Warehouses.Any())
            {
                SelectedWarehouse = Warehouses[0];
            }
            if (Customers.Any())
            {
                SelectedCustomer = Customers[0];
            }
           
        }
        public void OnAddOutstoreCommand()
        {
            Outstores.Add(new Outstore());
        }

        public void OnCustomerSelectionChangedCommand(Customer customer) {
            OutstoreOrder.CustmoerId = customer.Id;
        }
    }
}

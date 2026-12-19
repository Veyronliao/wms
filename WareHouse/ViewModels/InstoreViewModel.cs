using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MahApps.Metro.Controls.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WareHouseManagerSystem.DAL;
using WareHouseManagerSystem.DTO;
using WareHouseManagerSystem.Entities;
using WareHouseManagerSystem.Mapping;

namespace WareHouseManagerSystem.ViewModels
{
    internal class InstoreViewModel:ObservableObject
    {
        private readonly IDialogCoordinator _dialogCoordinator;
        private LocationRepository locationRepository = new LocationRepository();
        private WarehouseRepository warehouseRepository = new WarehouseRepository();
        private SupplierRepository supplierRepository = new SupplierRepository();
        private CargoRepository cargoRepository = new CargoRepository();
        private InstoreRepository instoreRepository = new InstoreRepository();
        private InstoreOrderRepository instoreOrderRepository = new InstoreOrderRepository();
        //当前入库单
        private InstoreOrder instoreOrder = new InstoreOrder();
        public InstoreOrder InstoreOrder {
            get => instoreOrder;
            set => SetProperty(ref instoreOrder, value);
        }
        //物资下拉框
        private List<Cargo> cargos = new List<Cargo>();

        public List<Cargo> Cargos
        {
            get => cargos;
            set => SetProperty(ref cargos, value);
        }

        private Cargo selectedcargo = new Cargo();

        public Cargo SelectedCargo
        {
            get => selectedcargo;
            set => SetProperty(ref selectedcargo, value);
        }
        //供应商下拉框
        private List<Supplier> suppliers = new List<Supplier>();

        public List<Supplier> Suppliers
        {
            get => suppliers;
            set => SetProperty(ref suppliers, value);
        }

        private Supplier selectedsupplier = new Supplier();

        public Supplier SelectedSupplier
        {
            get => selectedsupplier;
            set => SetProperty(ref selectedsupplier, value);
        }
        //仓库下拉框
        private List<Warehouse> warehouses = new List<Warehouse>();

        public List<Warehouse> Warehouses
        {
            get => warehouses;
            set => SetProperty(ref warehouses, value);
        }
       
        private Warehouse selectedwarehouse = new Warehouse();

        public Warehouse SelectedWarehouse
        {
            get => selectedwarehouse;
            set => SetProperty(ref selectedwarehouse, value);
        }
        //库位下拉框
        private List<Location> locations = new List<Location>();
        public List<Location> Locations
        {
            get => locations;
            set => SetProperty(ref locations, value);
        }
        private Location selectedLocation = new Location();

        public Location SelectedLocation
        {
            get => selectedLocation;
            set => SetProperty(ref selectedLocation, value);
        }
        private InstoreDto instore = new InstoreDto();
        public InstoreDto Instore {
            get => instore;
            set => SetProperty(ref instore,value);
        }
        private ObservableCollection<InstoreDto> instores ;

        public ObservableCollection<InstoreDto> Instores
        {
            get => instores;
            set => SetProperty(ref instores, value);
        }
        public ICommand AddInstoreCommand { get; }
        public ICommand LoadedInstoreCommand { get; }
        public ICommand SipplierSelectionChangedCommand { get; }
        //仓库下拉框改变粗发库位下拉框重新加载数据
        public ICommand WarehouseSelectionChangedCommand { get; }
        public ICommand SaveInstoreCommand { get; }
        public InstoreViewModel() {
            _dialogCoordinator= DialogCoordinator.Instance;
            AddInstoreCommand = new RelayCommand(OnAddInstoreCommand);
            LoadedInstoreCommand = new RelayCommand(OnLoadedInstoreCommand);
            WarehouseSelectionChangedCommand = new RelayCommand<Warehouse>(OnWarehouseSelectionChangedCommand);
            SipplierSelectionChangedCommand = new RelayCommand<Supplier>(OnSipplierSelectionChangedCommand);
            SaveInstoreCommand = new RelayCommand(OnSaveInstoreCommand);
        }
        public async void OnSaveInstoreCommand()
        {
            if (InstoreOrder == null)
            {
                await _dialogCoordinator.ShowMessageAsync(
                   this, "提示", "入库单对象为空！！",
                   MessageDialogStyle.Affirmative,
                   new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (InstoreOrder==null||SelectedWarehouse.Id == 0)
            {
                await _dialogCoordinator.ShowMessageAsync(
                  this, "提示", "请选择仓库！",
                  MessageDialogStyle.Affirmative,
                  new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (SelectedSupplier==null||SelectedSupplier.Id == 0)
            {
                await _dialogCoordinator.ShowMessageAsync(
                  this, "提示", "请选择供应商！",
                  MessageDialogStyle.Affirmative,
                  new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (Instores == null|| Instores.Count == 0)
            {
                await _dialogCoordinator.ShowMessageAsync(
                  this, "提示", "请添加入库明细！",
                  MessageDialogStyle.Affirmative,
                  new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            //先保存InstoreOrder
            InstoreOrder.SupplierId = SelectedSupplier.Id;
            InstoreOrder.WarehouseId = SelectedWarehouse.Id;
            InstoreOrder.MemberId = ApplicationData.CurrentUser.Id;
            InstoreOrder.InsertDate = DateTime.Now;
            var insertInstoreOrderResult=instoreOrderRepository.Insert(InstoreOrder); //保存成功InstoreOrder对象Id会有值
            if (insertInstoreOrderResult>0)
            {
                //2、在保存Instores明细
                foreach (var item in Instores)
                {
                    if (item.SeletedCargo == null || item.SeletedCargo.Id == 0)
                    {
                        continue;
                    }
                    else {
                        item.CargoId = item.SeletedCargo.Id;
                    }
                    if (item.SelectedLocation==null||item.SelectedLocation.Id == 0)
                    {
                        continue;
                    }
                    else
                    {
                        item.LocationId = item.SelectedLocation.Id;
                    }
                   
                    var instore = AutoMapperHelper.Mapper.Map<Instore>(item);
                    instore.InsertDate = DateTime.Now;
                    instore.InstoreOrderId = InstoreOrder.Id;
                    instoreRepository.Insert(instore);
                }
            }
            if (insertInstoreOrderResult > 0)
            {
                await _dialogCoordinator.ShowMessageAsync(
                this, "提示", "添加入库单成功！",
                MessageDialogStyle.Affirmative,
                new MetroDialogSettings { AffirmativeButtonText = "确定" });
                InstoreOrder = new InstoreOrder();//重置InstoreOrder
                Instores.Clear();
            }
            else {
                await _dialogCoordinator.ShowMessageAsync(
                this, "提示", "添加入库单失败！",
                MessageDialogStyle.Affirmative,
                new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
           
        }
        public void OnSipplierSelectionChangedCommand(Supplier supplier)
        {
            InstoreOrder.SupplierId = supplier.Id;
        }
        public void OnAddInstoreCommand() {

            Instores.Add(new InstoreDto());
        }

        public void OnLoadedInstoreCommand() {
            Instores = new ObservableCollection<InstoreDto>();
            Suppliers = supplierRepository.GetList();
            Cargos = cargoRepository.GetList();
            Warehouses = warehouseRepository.GetList();
            Locations = locationRepository.GetList();
            if (SelectedWarehouse.Id>0)
            {
                Locations = locationRepository.GetList().Where(s => s.WarehouseId == SelectedWarehouse.Id).ToList();
            }
            
            if (Suppliers.Any())
                SelectedSupplier = Suppliers[0];
            if (Warehouses.Any())
                SelectedWarehouse = Warehouses[0];
            //入库单号生成
            InstoreOrder.Name = UtilityHelper.GenerateInstoreNo();
            OnPropertyChanged(nameof(InstoreOrder));
        }
        public void OnWarehouseSelectionChangedCommand(Warehouse warehouse) {
            Locations = locationRepository.GetList().Where(s=>s.WarehouseId==warehouse.Id).ToList();
            InstoreOrder.WarehouseId = warehouse.Id;
        }
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MahApps.Metro.Controls.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WareHouseManagerSystem.DAL;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.ViewModels
{
    internal class WareHouseViewModel:ObservableObject
    {
        private readonly WarehouseRepository warehouseRepository = new WarehouseRepository();
        private readonly IDialogCoordinator _dialogCoordinator;
        private Warehouse warehouse = new Warehouse();
        public Warehouse Warehouse
        {
            get => warehouse;
            set { SetProperty(ref warehouse, value); }
        }
        private List<Warehouse> warehouses = new List<Warehouse>();
        public List<Warehouse> Warehouses
        {
            get => warehouses;
            set { SetProperty(ref warehouses, value); }
        }
        public ICommand LoadedWarehousesCommand { get; }
        public ICommand CreateWarehouseCommand { get; }
        public ICommand DeleteWarehouseCommand { get; }
        public ICommand AddOrUpdateWareHouseCommand { get; }
        public WareHouseViewModel()
        {
            _dialogCoordinator = DialogCoordinator.Instance;
            LoadedWarehousesCommand = new RelayCommand(OnLoadedWarehousesCommand);
            CreateWarehouseCommand = new RelayCommand(OnCreateWarehouseCommand);
            DeleteWarehouseCommand = new RelayCommand(OnDeleteWarehouseCommand);
            AddOrUpdateWareHouseCommand = new RelayCommand<Warehouse>(OnAddOrUpdateWareHouseCommand);
        }

        public async void OnLoadedWarehousesCommand() {
            LoadedWarehouses();
        }

        public async void OnCreateWarehouseCommand (){
            Warehouse = new Warehouse();
        }
        public async void OnDeleteWarehouseCommand()
        {
            var selectResult = await _dialogCoordinator.ShowMessageAsync(
           this,
               "确认删除",
               "确定要删除选中的客户吗？",
               MessageDialogStyle.AffirmativeAndNegative,
               new MetroDialogSettings
               {
                   AffirmativeButtonText = "删除",
                   NegativeButtonText = "取消"
               });
            if (selectResult == MessageDialogResult.Affirmative)
            {
                warehouseRepository.Delete(Warehouse);
                LoadedWarehouses();
            }
        }
        public async void OnAddOrUpdateWareHouseCommand(Warehouse warehouse)
        {
            if (Warehouse==null)
            {
                await _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "请选择仓库对象！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (string.IsNullOrEmpty(Warehouse.Name))
            {
                await _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "请输入仓库名称！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (string.IsNullOrEmpty(Warehouse.Telephone))
            {
                await _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "请输入仓库联系电话！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (Warehouse.Id == 0)
            {
                var insertReult = warehouseRepository.Insert(Warehouse);
                if (insertReult > 0)
                {
                    await _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "添加仓库成功！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
                else
                {
                    await _dialogCoordinator.ShowMessageAsync(
                    this, "提示", "添加仓库失败！",
                    MessageDialogStyle.Affirmative,
                    new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
            }
            else {
                var updateReult = warehouseRepository.Update(Warehouse);
                if (updateReult > 0)
                {
                    await _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "更新仓库成功！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
                else
                {
                    await _dialogCoordinator.ShowMessageAsync(
                    this, "提示", "更新仓库失败！",
                    MessageDialogStyle.Affirmative,
                    new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
            }
            LoadedWarehouses();
        }

        public void LoadedWarehouses() {
            Warehouses = warehouseRepository.GetList();
        }
    }
}

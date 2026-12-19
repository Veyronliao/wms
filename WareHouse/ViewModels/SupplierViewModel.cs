using CommunityToolkit.Mvvm.ComponentModel;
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
    internal class SupplierViewModel:ObservableObject
    {
        private readonly SupplierRepository _supplierRepository = new SupplierRepository();
        private Supplier supplier = new Supplier();
        public Supplier Supplier
        {
            get => supplier;
            set { SetProperty(ref supplier, value); }
        }

        private List<Supplier> suppliers = new List<Supplier>();
        public List<Supplier> Suppliers
        {
            get => suppliers;
            set { SetProperty(ref suppliers, value); }
        }
        private readonly IDialogCoordinator _dialogCoordinator;
        public ICommand LoadSuppliersCommand { get; }
        public ICommand CreateSupplierCommand { get; }
        public ICommand DeleteSupplierCommand { get; }
        public ICommand AddOrUpdateSupplierCommand { get; }
        public SupplierViewModel()
        {
            _dialogCoordinator = DialogCoordinator.Instance;
            LoadSuppliersCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(OnLoadSuppliersCommand);
            CreateSupplierCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(OnCreateSupplierCommand);
            DeleteSupplierCommand = new CommunityToolkit.Mvvm.Input.RelayCommand<Supplier>(OnDeleteSupplierCommand);
            AddOrUpdateSupplierCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(OnAddOrUpdateSupplierCommand);
        }

        public async void OnLoadSuppliersCommand()
        {
            LoadedSuppliers();
        }
        public async void OnCreateSupplierCommand()
        {
            Supplier = new Supplier();
        }
        public async void OnDeleteSupplierCommand(Supplier supplier)
        {
            var selectResult = await _dialogCoordinator.ShowMessageAsync(
            this,
                "确认删除",
                "确定要删除选中的供应商吗？",
                MessageDialogStyle.AffirmativeAndNegative,
                new MetroDialogSettings
                {
                    AffirmativeButtonText = "删除",
                    NegativeButtonText = "取消"
                });
            if (selectResult == MessageDialogResult.Affirmative)
            {
                if (supplier != null)
                {
                    _supplierRepository.Delete(supplier);
                    LoadedSuppliers();
                }
            }
        }
        public async void OnAddOrUpdateSupplierCommand()
        {
            if (Supplier == null)
            {
                await _dialogCoordinator.ShowMessageAsync(
                    this, "提示", "请选择要添加或修改的供应商！",
                    MessageDialogStyle.Affirmative,
                    new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if ( string.IsNullOrEmpty(Supplier.Name))
            {
                await _dialogCoordinator.ShowMessageAsync(
                    this, "提示", "请输入供应商联系人名称！",
                    MessageDialogStyle.Affirmative,
                    new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (string.IsNullOrEmpty(Supplier.Company))
            {
                await _dialogCoordinator.ShowMessageAsync(
                    this, "提示", "请输入公司名称！",
                    MessageDialogStyle.Affirmative,
                    new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (Supplier.Id == 0)
            {
                var insertresult=_supplierRepository.Insert(Supplier);
                if (insertresult > 0)
                {
                    await _dialogCoordinator.ShowMessageAsync(
                    this, "提示", "添加供应商成功！",
                    MessageDialogStyle.Affirmative,
                    new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
                else {
                    await _dialogCoordinator.ShowMessageAsync(
                  this, "提示", "添加供应商失败！",
                  MessageDialogStyle.Affirmative,
                  new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
            }
            else
            {
                var updateResult = _supplierRepository.Update(supplier);
                if (updateResult > 0)
                {
                    await _dialogCoordinator.ShowMessageAsync(
                        this, "提示", "更新供应商成功！",
                        MessageDialogStyle.Affirmative,
                        new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
                else
                {
                    await _dialogCoordinator.ShowMessageAsync(
                        this, "提示", "更新供应商失败！",
                        MessageDialogStyle.Affirmative,
                        new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
            }
            LoadedSuppliers();
        }
        public void LoadedSuppliers() {
            Suppliers=_supplierRepository.GetList();
        }
    }
}

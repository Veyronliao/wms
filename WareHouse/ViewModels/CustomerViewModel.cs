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
    internal class CustomerViewModel:ObservableObject
    {
        private readonly CustomerRepository _customerRepository = new CustomerRepository();
        //message dialog
        private readonly IDialogCoordinator _dialogCoordinator;
        private Customer customer  = new Customer();
        public Customer Customer
        {
            get => customer;
            set { SetProperty(ref customer, value); }
        }
        private List<Customer> customers =new List<Customer>();

        public List<Customer> Customers
        {
            get => customers;
            set { SetProperty(ref customers, value); }
        }
        public ICommand LoadedCustomerCommand { get; }
        public ICommand CreateCustomerCommand { get; }
        public ICommand DeleteCustomerCommand { get; }
        public ICommand AddOrUpdateCustomerCommand { get; }
        public CustomerViewModel()
        {
            _dialogCoordinator = DialogCoordinator.Instance;
            LoadedCustomerCommand=new CommunityToolkit.Mvvm.Input.RelayCommand(OnLoadedCustomerCommand);
            CreateCustomerCommand=new CommunityToolkit.Mvvm.Input.RelayCommand(OnCreateCustomerCommand);
            DeleteCustomerCommand=new CommunityToolkit.Mvvm.Input.RelayCommand(OnDeleteCustomerCommand);
            AddOrUpdateCustomerCommand=new CommunityToolkit.Mvvm.Input.RelayCommand<Customer>(OnAddOrUpdateCustomerCommand);
        }

        public async void OnLoadedCustomerCommand()
        {
            LoadedCustomer();
        }
        public async void OnCreateCustomerCommand()
        {
            Customer = new Customer();
        }
        public async void OnDeleteCustomerCommand()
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
                _customerRepository.Delete(Customer);
                LoadedCustomer();
            }
        }
        public async void OnAddOrUpdateCustomerCommand(Customer customer)
        {
            if (customer == null)
            {
                await _dialogCoordinator.ShowMessageAsync(
                  this, "提示", "客户对象不能为空！",
                  MessageDialogStyle.Affirmative,
                  new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (string.IsNullOrWhiteSpace(customer.Name))
            {
                await _dialogCoordinator.ShowMessageAsync(
                    this, "提示", "客户名称不能为空！",
                    MessageDialogStyle.Affirmative,
                    new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (customer.Id == 0)
            {
                var insertResult = _customerRepository.Insert(customer);
                if (insertResult > 0)
                {
                    await _dialogCoordinator.ShowMessageAsync(
                   this, "提示", "创建客户成功！",
                   MessageDialogStyle.Affirmative,
                   new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
                else
                {
                    await _dialogCoordinator.ShowMessageAsync(
                  this, "提示", "创建客户失败！",
                  MessageDialogStyle.Affirmative,
                  new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
                LoadedCustomer();
            }
            else {
                var updateResult = _customerRepository.Update(customer);
                if (updateResult > 0)
                {
                    await _dialogCoordinator.ShowMessageAsync(
                   this, "提示", "更新客户成功！",
                   MessageDialogStyle.Affirmative,
                   new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
                else
                {
                    await _dialogCoordinator.ShowMessageAsync(
                  this, "提示", "更新客户失败！",
                  MessageDialogStyle.Affirmative,
                  new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
                LoadedCustomer();
            }
           
        }
        private void LoadedCustomer() 
        {
            Customers = _customerRepository.GetList();
        }
    }
}

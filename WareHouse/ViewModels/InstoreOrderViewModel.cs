using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MahApps.Metro.Controls.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Input;
using WareHouseManagerSystem.DAL;
using WareHouseManagerSystem.DTO;
using WareHouseManagerSystem.Entities;

namespace WareHouseManagerSystem.ViewModels
{
    internal class InstoreOrderViewModel:ObservableObject
    {
        private IDialogCoordinator _dialogCoordinator;
        private InstoreOrderRepository instoreOrderRepository = new InstoreOrderRepository();
        private InstoreRepository instoreRepository = new InstoreRepository();

        //入库单列表数据源
        private List<InstoreOrderDto> instoreOrders = new List<InstoreOrderDto>();
        public List<InstoreOrderDto> InstoreOrders {
            get => instoreOrders;
            set => SetProperty(ref instoreOrders,value);
        }
        //入库单明细列表数据源
        private List<InstoreQueryDto> instoreQuerys = new List<InstoreQueryDto>();
        public List<InstoreQueryDto> InstoreQuerys
        {
            get => instoreQuerys;
            set => SetProperty(ref instoreQuerys, value);
        }
        public ICommand LoadedInstoreOrderCommand { get; }

        public ICommand InstoreOrderListViewChangedCommand { get; }
        public InstoreOrderViewModel() 
        {
            _dialogCoordinator = DialogCoordinator.Instance;
            LoadedInstoreOrderCommand = new RelayCommand(OnLoadedInstoreOrderCommand);
            InstoreOrderListViewChangedCommand = new RelayCommand<InstoreOrderDto>(OnInstoreOrderListViewChangedCommand);
        }

        public void OnLoadedInstoreOrderCommand() 
        {
            InstoreOrders = instoreOrderRepository.GetInstoreOrderQuerryData();
            
        }

        public void OnInstoreOrderListViewChangedCommand(InstoreOrderDto instoreOrder) {
            InstoreQuerys = instoreRepository.GetInstoresByOrderId(instoreOrder.Id) ;
        }
    }
}

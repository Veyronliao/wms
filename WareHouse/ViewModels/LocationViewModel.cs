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
using WareHouseManagerSystem.DTO;
using WareHouseManagerSystem.Entities;
using WareHouseManagerSystem.Mapping;

namespace WareHouseManagerSystem.ViewModels
{
    public class LocationViewModel:ObservableObject
    {
        //数据库操作
        private LocationRepository locationRepository=new LocationRepository();
        private WarehouseRepository warehouseRepository = new WarehouseRepository();
        //message dialog
        private readonly IDialogCoordinator _dialogCoordinator;
        //库位编辑
        private LocationDto locationDto = new LocationDto();
        public LocationDto LocationDto { 
            get => locationDto;
            set
            {
                SetProperty(ref locationDto, value);
            }
        }
        //库位列表数据
        private List<LocationDto> locationDtos =new List<LocationDto>();
        public  List<LocationDto> LocationDtos { 
            get => locationDtos;
            set
            {
                SetProperty(ref locationDtos, value);
            }
        }
        //仓库下拉框选中项
        private Warehouse warehouse = new Warehouse();
        public Warehouse Warehouse
        {
            get => warehouse;
            set { SetProperty(ref warehouse, value); }
        }
        //仓库下拉框数据源
        private List<Warehouse> warehouses = new List<Warehouse>();
        public List<Warehouse> Warehouses
        {
            get => warehouses;
            set { SetProperty(ref warehouses, value); }
        }

        public ICommand LoadedLocationCommand { get; }
        public ICommand CreateLocationCommand { get; }
        public ICommand AddOrUpdateLocationCommand { get; }
        public ICommand DeleteLocationCommand { get; }
        public ICommand WarehouseSelectedChangedCommand { get; }
        
        public LocationViewModel()
        {
            _dialogCoordinator = DialogCoordinator.Instance;
            LoadedLocationCommand = new RelayCommand(OnLoadedLacationCommand);
            CreateLocationCommand = new RelayCommand(OnCreateLocationCommand);
            AddOrUpdateLocationCommand = new RelayCommand(OnAddOrUpdateLocationCommand);
            DeleteLocationCommand=new RelayCommand<LocationDto>(OnDeleteLocationCommand);
            WarehouseSelectedChangedCommand = new RelayCommand<Warehouse>(OnWarehouseSelectedChangedCommand);
            
        }

      
        public void OnWarehouseSelectedChangedCommand (Warehouse Warehouse)
        {
            LocationDto.WarehouseId = warehouse.Id;
            locationDto.WarehouseName = warehouse.Name;
        }
        public  void OnLoadedLacationCommand()
        {
            Loaded();
        }
        public  void OnCreateLocationCommand()
        {
            LocationDto = new LocationDto();
            Warehouses = warehouseRepository.GetList();

        }

        public  void OnAddOrUpdateLocationCommand()
        {
            if (LocationDto == null)
            {
                 _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "请选择库位对象！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings
                     {
                         AffirmativeButtonText = "确定"
                     });
                return;
            }
            if (Warehouse == null)
            {
                 _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "请选择仓库对象！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings
                     {
                         AffirmativeButtonText = "确定"
                     });
                return;
            }
            if (string.IsNullOrEmpty(Warehouse.Name))
            {
                 _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "请选择仓库！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings
                     {
                         AffirmativeButtonText = "确定"
                     });
                return;
            }
            if (string.IsNullOrEmpty(LocationDto.Name))
            {
                 _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "请填写库位名称！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings
                     {
                         AffirmativeButtonText = "确定"
                     });
                return;
            }
            var location = AutoMapperHelper.Mapper.Map<Location>(LocationDto);
            if (location.Id == 0)
            {
                location.WarehouseId = Warehouse.Id;
                location.InsertDate = DateTime.Now;
                var insertReult = locationRepository.Insert(location);
                if (insertReult > 0)
                {
                     _dialogCoordinator.ShowMessageAsync(
                    this, "提示", "添加库位成功！",
                    MessageDialogStyle.Affirmative,
                    new MetroDialogSettings
                    {
                        AffirmativeButtonText = "确定"
                    });
                }
                else {
                     _dialogCoordinator.ShowMessageAsync(
                   this, "提示", "添加库位失败！",
                   MessageDialogStyle.Affirmative,
                   new MetroDialogSettings
                   {
                       AffirmativeButtonText = "确定"
                   });
                }
            }
            else {
                var updateReult = locationRepository.Update(location);
                if (updateReult > 0)
                {
                     _dialogCoordinator.ShowMessageAsync(
                    this, "提示", "更新库位成功！",
                    MessageDialogStyle.Affirmative,
                    new MetroDialogSettings
                    {
                        AffirmativeButtonText = "确定"
                    });
                }
                else
                {
                     _dialogCoordinator.ShowMessageAsync(
                   this, "提示", "更新库位失败！",
                   MessageDialogStyle.Affirmative,
                   new MetroDialogSettings
                   {
                       AffirmativeButtonText = "确定"
                   });
                }
            }
            Loaded();
        }
        
        public async void OnDeleteLocationCommand(LocationDto locationDto)
        {
            var selectResult = await _dialogCoordinator.ShowMessageAsync(
           this,
               "确认删除",
               "确定要删除选中的库位吗？",
               MessageDialogStyle.AffirmativeAndNegative,
               new MetroDialogSettings
               {
                   AffirmativeButtonText = "删除",
                   NegativeButtonText = "取消"
               });
            if (selectResult == MessageDialogResult.Affirmative)
            {
                var location = AutoMapperHelper.Mapper.Map<Location>(locationDto);
                locationRepository.Delete(location);
                Loaded();
            }
        }   
        private void Loaded() 
        {
            Warehouses =  warehouseRepository.GetList();
            LocationDtos =locationRepository.GetLocationList();
        }
    }
}

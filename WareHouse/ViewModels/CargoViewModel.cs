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
    internal class CargoViewModel:ObservableObject
    {
        private readonly CargoRepository _cargoRepository=new CargoRepository();
        private Cargo cargo =new Cargo();
        public Cargo Cargo { 
            get => cargo; 
            set { SetProperty(ref cargo, value); }
        }
        private readonly IDialogCoordinator _dialogCoordinator;
        private List<Cargo> cargos = new List<Cargo>();
        public List<Cargo> Cargos { 
            get => cargos; 
            set { SetProperty(ref cargos, value); }
        }
        public ICommand CreateCargoCommand { get; }
        public ICommand DeleteCargoCommand { get; }
        public ICommand AddOrUpdateCargoCommand { get; }
        public ICommand LoadedCargosCommand { get; } 

        public CargoViewModel()
        {
            _dialogCoordinator = DialogCoordinator.Instance;
            CreateCargoCommand =new RelayCommand(OnCreateCargoCommand);
            DeleteCargoCommand = new RelayCommand<Cargo>(OnDeleteCargoCommand);
            AddOrUpdateCargoCommand = new RelayCommand(OnAddOrUpdateCargoCommand);
            LoadedCargosCommand = new RelayCommand(OnLoadedCargosCommand);
        }


        public async void OnCreateCargoCommand()
        {
            Cargo = new Cargo();
        }
        public async void OnDeleteCargoCommand(Cargo cargo)
        {
            var selectResult = await _dialogCoordinator.ShowMessageAsync(
            this,
                "确认删除",
                "确定要删除选中的物资吗？",
                MessageDialogStyle.AffirmativeAndNegative,
                new MetroDialogSettings
            {   
                 AffirmativeButtonText = "删除",
                NegativeButtonText = "取消"
             });

            if (selectResult == MessageDialogResult.Affirmative)
            {
                // 执行删除
                if (cargo == null)
                {
                    await _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "请选择要删除的物资！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings { AffirmativeButtonText = "确定" });
                    return;
                }
                var result = _cargoRepository.Delete(cargo);
                if (result > 0)
                {
                    await _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "物资删除成功！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings { AffirmativeButtonText = "确定" });
                    LoadCargos();
                }
                else
                {
                    await _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "物资删除失败！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
            }
            
        }
        public async void OnAddOrUpdateCargoCommand()
        {
            if (Cargo == null)
            {
                await _dialogCoordinator.ShowMessageAsync(
                 this, "提示", "物资对象不能为空！",
                 MessageDialogStyle.Affirmative,
                 new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (string.IsNullOrEmpty(Cargo.Name))
            {
                await _dialogCoordinator.ShowMessageAsync(
                 this, "提示", "物资名称不能为空！",
                 MessageDialogStyle.Affirmative,
                 new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (Cargo.Id == 0)
            {
                var result = _cargoRepository.Insert(Cargo);
                if (result > 0)
                {
                    await _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "物资添加成功！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings { AffirmativeButtonText = "确定" });
                    LoadCargos();
                }
                else
                {
                    await _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "物资添加失败！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
            }
            else
            {
                var result = _cargoRepository.Update(Cargo);
                if (result > 0)
                {
                    await _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "物资更新成功！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings { AffirmativeButtonText = "确定" });
                    LoadCargos();
                }
                else
                {
                    await _dialogCoordinator.ShowMessageAsync(
                     this, "提示", "物资更新失败！",
                     MessageDialogStyle.Affirmative,
                     new MetroDialogSettings { AffirmativeButtonText = "确定" });
                }
            }
        }
        public async void OnLoadedCargosCommand()
        {
            LoadCargos();
        }

        private void LoadCargos()
        {
            Cargos = _cargoRepository.GetList();
        }   
    }
}

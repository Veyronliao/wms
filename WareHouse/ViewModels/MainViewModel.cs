using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WareHouseManagerSystem.ViewModels
{
    
    internal class MainViewModel
    {
        public ICommand NavigationCommand { get; }
        public MainViewModel()
        {
            NavigationCommand = new RelayCommand<string>(OnNavigationCommand);
        }
        protected async void OnNavigationCommand(string viewName)
        {
            try
            {
                var fullname = $"WareHouseManagerSystem.Views.{viewName}";
                var type = Type.GetType(fullname);
                object view = Activator.CreateInstance(type);
                ApplicationData.MainRegion.Content = view;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}

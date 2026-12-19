using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WareHouseManagerSystem.ViewModels;

namespace WareHouseManagerSystem.Views
{
    /// <summary>
    /// CargoView.xaml 的交互逻辑
    /// </summary>
    public partial class CargoView : UserControl
    {
        private CargoViewModel cargoViewModel=new CargoViewModel();
        public CargoView()
        {
            InitializeComponent();
            this.DataContext = cargoViewModel;
        }
    }
}

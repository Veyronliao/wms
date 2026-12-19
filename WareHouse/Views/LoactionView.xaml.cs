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

namespace WareHouseManagerSystem.Views
{
    /// <summary>
    /// LoactionView.xaml 的交互逻辑
    /// </summary>
    public partial class LoactionView : UserControl
    {
        public LoactionView()
        {
            InitializeComponent();
            this.DataContext = new ViewModels.LocationViewModel();
        }
    }
}

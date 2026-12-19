using MahApps.Metro.Controls;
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
using WareHouseManagerSystem.DAL;
using WareHouseManagerSystem.Views;

namespace WareHouseManagerSystem
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            ApplicationData.MainWindows = this;
            ApplicationData.Container = this.container;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            UserControl userControl = new Views.LoginView();
#if DEBUG
            var mainView = new Views.MainView();
            //userControl = new Views.MainView();
            ApplicationData.MainWindows.Width = 1500;
            ApplicationData.MainWindows.Height = 900;
            ApplicationData.MainWindows.Left = SystemParameters.WorkArea.Width / 2 - ApplicationData.MainWindows.Width / 2;
            ApplicationData.MainWindows.Top = SystemParameters.WorkArea.Height / 2 - ApplicationData.MainWindows.Height / 2;
            MemberRepository memberRepository = new MemberRepository();
            var member = memberRepository.FindAll("admin").FirstOrDefault();
            ApplicationData.CurrentUser = member;
            // 设置 MainView 内部的默认页面
            mainView.Navigate(new Views.IndexView());
            userControl = mainView;
#endif
            container.Content =userControl;
        }
    }
}

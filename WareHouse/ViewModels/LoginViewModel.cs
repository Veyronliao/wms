using CommunityToolkit.Mvvm.Input;
using MahApps.Metro.Controls.Dialogs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WareHouseManagerSystem.DAL;
using WareHouseManagerSystem.Entities;
using WareHouseManagerSystem.Views;

namespace WareHouseManagerSystem.ViewModels
{
    internal class LoginViewModel:INotifyPropertyChanged
    {
        private readonly IDialogCoordinator _dialogCoordinator;

        public Member Member { get; set; } = new Member();
        public ICommand LoginCommand { get; }
        public ICommand ExitCommand { get; }

        public LoginViewModel()
        {
#if DEBUG
            Member.Name = "admin";
            Member.Password = "123456";
#endif


            _dialogCoordinator = DialogCoordinator.Instance;
            LoginCommand = new RelayCommand(LoginAsync);
            ExitCommand = new RelayCommand(ExitAsync);
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string Name
        {
            get => Member.Name;
            set
            {
                if (string.Equals(Member.Name, value))
                    return;

                Member.Name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
        public string Password
        {
            get => Member.Password;
            set
            {
                if (string.Equals(Member.Password, value))
                    return;

                Member.Password = value;
                OnPropertyChanged(nameof(Password));
            }
        }
        private async void LoginAsync()
        {
            await OnLoginAsync();
        }
        private async void ExitAsync()
        {
            await OnExitAsync();
        }
        private async Task OnLoginAsync()
        {
            if (string.IsNullOrEmpty(Member.Name))
            {
                await _dialogCoordinator.ShowMessageAsync(
                 this, "提示", "请输入用户名！",
                 MessageDialogStyle.Affirmative,
                 new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            if (string.IsNullOrEmpty(Member.Password))
            {
                await _dialogCoordinator.ShowMessageAsync(
                 this, "提示", "请输入密码！",
                 MessageDialogStyle.Affirmative,
                 new MetroDialogSettings { AffirmativeButtonText = "确定" });
                return;
            }
            MemberRepository memberRepository=new MemberRepository();
            var member=memberRepository.FindAll(Member.Name).FirstOrDefault();
            if (member == null)
            {
                await _dialogCoordinator.ShowMessageAsync(
                 this, "提示", "用户不存在！",
                 MessageDialogStyle.Affirmative,
                 new MetroDialogSettings { AffirmativeButtonText = "确定" });
                Name = "";
                return;
            }
            if (member.Password!=Member.Password)
            {
                await _dialogCoordinator.ShowMessageAsync(
                 this, "提示", "密码错误！",
                 MessageDialogStyle.Affirmative,
                 new MetroDialogSettings { AffirmativeButtonText = "确定" });
                Password = "";
                return;
            }
            else
            {
                await _dialogCoordinator.ShowMessageAsync(
                 this, "提示", "登录成功！",
                 MessageDialogStyle.Affirmative,
                 new MetroDialogSettings { AffirmativeButtonText = "确定" });
                ApplicationData.CurrentUser = member;
                ApplicationData.Container.Content=new MainView();
                ApplicationData.MainWindows.Width = 1500;
                ApplicationData.MainWindows.Height = 900;
                ApplicationData.MainWindows.Left= SystemParameters.WorkArea.Width / 2 - ApplicationData.MainWindows.Width / 2;
                ApplicationData.MainWindows.Top= SystemParameters.WorkArea.Height / 2 - ApplicationData.MainWindows.Height / 2;
            }

        }
        private async Task OnExitAsync() 
        {
            var result = await _dialogCoordinator.ShowMessageAsync(
                this, "提示", "确定要关闭吗？",
                MessageDialogStyle.AffirmativeAndNegative,
                new MetroDialogSettings { AffirmativeButtonText = "确定", NegativeButtonText = "取消" });
            if (result == MessageDialogResult.Affirmative)
            {
                ApplicationData.MainWindows?.Close();
            }
        }

    }
}

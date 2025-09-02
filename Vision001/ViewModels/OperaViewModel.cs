using Common;
using Vision001.Base;
using Vision001.Helper;
using Vision001.Models;
using Vision001.Procedure;
using Vision001.Views;
using NewDevice.RS232;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml;
using System.Threading;
using VM.Core;

namespace Vision001.ViewModels
{
    //绑定到日志方法
    public delegate void updateHandler(string msg, LogLevel level = LogLevel.Info, [CallerMemberName] string propertyName = null);

    public delegate void updatedataHandler(int num, bool isOK);

    public delegate void StartHandler(object obj);

    public delegate void FocusHandler();

    public delegate void ResetHandler(object obj);

    public delegate void EmsStopHandler(object obj);

    public class OperaViewModel : NotifyPorperChanged
    {
        private OperateView _operateView;
        private StationSatus _stationSatus;
        public static updateHandler updatemessage;
        public static FocusHandler focus;
        public static updatedataHandler updatedata;
        private CancellationTokenSource _commonIoSource;
        public static StartHandler _Start;
        public static EmsStopHandler EmsStop;
        public static ResetHandler _Reset;

        public OperaViewModel(OperateView operateView)
        {
            _stationSatus = StationSatus.空闲;
            _operateView = operateView;
            WorkStationModels = new ObservableCollection<WorkStationModel>();

            WindowLoadedCommand = new Command() { ExeAction = new Action<object>(WindowLoadedcmd) };
            WindowClosingCommand = new Command() { ExeAction = new Action<object>(WindowClosingCmd) };
            StartUpCommand = new Command() { ExeAction = new Action<object>(StartUpCmd) };
            ResetCommand = new Command() { ExeAction = new Action<object>(ResetCmd) };
            OneStepCommand = new Command() { ExeAction = new Action<object>(OneStepCmd) };
            HomeViewModel.UpdateConfigName -= ChangeNowConfigNane;
            HomeViewModel.UpdateConfigName += ChangeNowConfigNane;
            HomeViewModel._Start = StartUpCmd;
            HomeViewModel._Reset = ResetCmd;
            HomeViewModel.EmsStop = EmgStopCmd;
            TestMethod.UpdateWorkStation += UpdateWorkStation;
        }

        #region 初始化命令以及属性

        private Command _changeStatusCommand;

        public Command ChangeStatusCommand
        {
            set
            {
                _changeStatusCommand = value;
            }
            get { return _changeStatusCommand; }
        }

        private Command _startupCommand;

        public Command StartUpCommand
        {
            set
            {
                _startupCommand = value;
            }
            get { return _startupCommand; }
        }

        private Command _resetCommand;

        public Command ResetCommand
        {
            set
            {
                _resetCommand = value;
            }
            get { return _resetCommand; }
        }

        private Command _onestepCommand;

        public Command OneStepCommand
        {
            set
            {
                _onestepCommand = value;
            }
            get { return _onestepCommand; }
        }

        private Command _windowLoadedCommand;

        /// <summary>
        /// 界面加载
        /// </summary>
        public Command WindowLoadedCommand
        {
            set
            {
                _windowLoadedCommand = value;
            }
            get { return _windowLoadedCommand; }
        }

        private Command _windowClosingCommand;

        /// <summary>
        /// 界面退出
        /// </summary>
        public Command WindowClosingCommand
        {
            set
            {
                _windowClosingCommand = value;
            }
            get { return _windowClosingCommand; }
        }

        private ObservableCollection<WorkStationModel> _workStationModels;

        public ObservableCollection<WorkStationModel> WorkStationModels
        {
            set
            {
                _workStationModels = value;
                this.SetProperty();
            }
            get { return _workStationModels; }
        }

        #endregion 初始化命令以及属性

        #region 绑定方法

        /// <summary>
        /// 单步执行方法
        /// </summary>
        /// <param name="obj"></param>
        private async void OneStepCmd(object obj)
        {
        }

        /// <summary>
        /// 急停方法
        /// </summary>
        /// <param name="obj"></param>
        public void EmgStopCmd(object obj)
        {
        }

        /// <summary>
        /// 复位方法
        /// </summary>
        /// <param name="obj"></param>
        public void ResetCmd(object obj)
        {
        }

        /// <summary>
        /// 启动方法
        /// </summary>
        /// <param name="obj"></param>
        public void StartUpCmd(object obj)
        {
            VmSolution.Instance.Run();
        }

        /// <summary>
        /// 更新读取到的值
        /// </summary>
        /// <param name="id"></param>
        /// <param name="v1"></param>
        /// <param name="v2"></param>
        /// <param name="v3"></param>
        public void UpdateWorkStation(int id, string v1, string v2, string v3, bool res)
        {
        }

        /// <summary>
        /// 界面加载的时候使用的方法
        /// </summary>
        /// <param name="obj"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void WindowLoadedcmd(object obj)
        {
            _commonIoSource = new CancellationTokenSource();
            if (Global._Config == null)
            {
            }
            else
            {
            }
        }

        /// <summary>
        /// 界面退出方法
        /// </summary>
        /// <param name="obj"></param>
        private void WindowClosingCmd(object obj)
        {
            _commonIoSource.Cancel();
        }

        /// <summary>
        /// 其他界面修改配置名
        /// </summary>
        /// <param name="name"></param>
        public void ChangeNowConfigNane(string name)
        {
        }

        #endregion 绑定方法

        #region 通用方法

        private void UpdateMessage(string msg, LogLevel logLevel = LogLevel.Info)
        {
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                updatemessage?.Invoke(msg, logLevel);
            }));
        }

        #endregion 通用方法
    }
}
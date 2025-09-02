using Vision001.Base;
using Vision001.Models;
using Vision001.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using Vision001.Helper;
using Common;

namespace Vision001.ViewModels
{
    public class IODebugViewModel : NotifyPorperChanged
    {
        private IODebugView _ioDebugView;
        public static CancellationTokenSource _cancellTask;
        private bool _isCommonIOChange = true;
        private bool _isCommon3Change = true;
        private bool _isCommon24Change = true;
        public static updateHandler updatemessage;

        public IODebugViewModel(IODebugView ioDebugView)
        {
            _ioDebugView = ioDebugView;
            DiDoCommonStatuses = new ObservableCollection<DiDoStatusModel>();
            DiDoThreePointThreeVStatuses = new ObservableCollection<DiDoStatusModel>();
            DiDoTowFourZeroStatuses = new ObservableCollection<DiDoStatusModel>();
            WindowLoadedCommand = new Command() { ExeAction = new Action<object>(WindowLoadedCmd) };
            WindowClosingCommand = new Command() { ExeAction = new Action<object>(WindowClosingCmd) };
        }

        #region 绑定方法

        /// <summary>
        /// 节目退出方法
        /// </summary>
        /// <param name="obj"></param>
        private void WindowClosingCmd(object obj)
        {
            Global._isIOdebug = false;
            _cancellTask.Cancel();
        }

        /// <summary>
        /// 界面加载方法
        /// </summary>
        /// <param name="obj"></param>
        private void WindowLoadedCmd(object obj)
        {
            try
            {
                Global._isIOdebug = true;

                _cancellTask = new CancellationTokenSource();
                DiDoCommonStatuses = new ObservableCollection<DiDoStatusModel>();
                DiDoThreePointThreeVStatuses = new ObservableCollection<DiDoStatusModel>();
                DiDoTowFourZeroStatuses = new ObservableCollection<DiDoStatusModel>();
                foreach (var item in Global._IOconfigs)
                {
                    DiDoStatusModel diDoStatus = new DiDoStatusModel();
                    //默认都是前台修改
                    diDoStatus.IsbackGround = false;
                    diDoStatus.Channel = Convert.ToInt32(item.Value);
                    diDoStatus.DisplayText = item.Key + "[" + item.Value + "]";
                    diDoStatus.Status = false;

                    if (item.Key.Contains("DI"))
                    {
                        diDoStatus.IsDo = false;
                    }
                    else
                    {
                        diDoStatus.IsDo = true;
                    }
                    diDoStatus._action += DiDoCommonStatuseChanged;
                    if (diDoStatus.DisplayText.Contains("通用"))
                    {
                        diDoStatus.Type = DiDoType.Common;
                        DiDoCommonStatuses.Add(diDoStatus);
                    }
                    else if (diDoStatus.DisplayText.Contains("3.3"))
                    {
                        diDoStatus.Type = DiDoType.ThreePointThree;
                        DiDoThreePointThreeVStatuses.Add(diDoStatus);
                    }
                    else if (diDoStatus.DisplayText.Contains("24"))
                    {
                        diDoStatus.Type = DiDoType.TwoFour;
                        DiDoTowFourZeroStatuses.Add(diDoStatus);
                    }
                }

                //轮询读取CommonIO
                Task.Run(async () =>
                {
                    try
                    {
                        Global._PqwIoCommon.GetDI();
                        Global._PqwIoCommon.GetDO();
                        for (int i = 0; i < DiDoCommonStatuses.Count; i++)
                        {
                            if (DiDoCommonStatuses[i].IsDo)
                            {
                                DiDoCommonStatuses[i].IsbackGround = true;
                                DiDoCommonStatuses[i].Status = Global._PqwIoCommon.GetDO(DiDoCommonStatuses[i].Channel);
                            }
                            else
                            {
                                DiDoCommonStatuses[i].IsbackGround = true;
                                DiDoCommonStatuses[i].Status = Global._PqwIoCommon.GetDI(DiDoCommonStatuses[i].Channel);
                            }
                        }
                        await Task.Delay(800);
                        while (!_cancellTask.IsCancellationRequested)
                        {
                            _isCommonIOChange = true;
                            Global._PqwIoCommon.GetDI();
                            for (int i = 0; i < DiDoCommonStatuses.Count; i++)
                            {
                                if (!DiDoCommonStatuses[i].IsDo)
                                {
                                    DiDoCommonStatuses[i].IsbackGround = true;
                                    DiDoCommonStatuses[i].Status = Global._PqwIoCommon.GetDI(DiDoCommonStatuses[i].Channel);
                                }
                            }

                            _isCommonIOChange = false;
                            await Task.Delay(800);
                        }
                    }
                    catch (Exception e)
                    {
                        UpdateMessage(e.Message, LogLevel.Error);
                    }
                    //实时读取
                }, _cancellTask.Token);

                //读取3.3V IO
                Task.Run(() =>
                {
                    try
                    {
                        _isCommon3Change = true;
                        Global._PqwIoThreePointThree.GetDO();
                        // Global._PqwIoThreePointThree.GetDI();
                        for (int i = 0; i < DiDoThreePointThreeVStatuses.Count; i++)
                        {
                            if (DiDoThreePointThreeVStatuses[i].IsDo)
                            {
                                DiDoThreePointThreeVStatuses[i].IsbackGround = true;
                                DiDoThreePointThreeVStatuses[i].Status = Global._PqwIoThreePointThree.GetDO(DiDoThreePointThreeVStatuses[i].Channel);
                            }
                            else
                            {
                                DiDoThreePointThreeVStatuses[i].IsbackGround = true;
                                DiDoThreePointThreeVStatuses[i].Status = Global._PqwIoThreePointThree.GetDI(DiDoThreePointThreeVStatuses[i].Channel);
                            }
                        }
                        _isCommon3Change = false;
                    }
                    catch (Exception e)
                    {
                        UpdateMessage(e.Message, LogLevel.Error);
                    }
                }, _cancellTask.Token);

                //读取24V IO
                Task.Run(() =>
                {
                    try
                    {
                        _isCommon24Change = true;
                        Global._PqwIoTwoFour.GetDO();
                        //  Global._PqwIoTwoFour.GetDI();
                        for (int i = 0; i < DiDoTowFourZeroStatuses.Count; i++)
                        {
                            if (DiDoTowFourZeroStatuses[i].IsDo)
                            {
                                DiDoTowFourZeroStatuses[i].IsbackGround = true;
                                DiDoTowFourZeroStatuses[i].Status = Global._PqwIoTwoFour.GetDO(DiDoTowFourZeroStatuses[i].Channel);
                            }
                            else
                            {
                                DiDoTowFourZeroStatuses[i].IsbackGround = true;
                                DiDoTowFourZeroStatuses[i].Status = Global._PqwIoTwoFour.GetDI(DiDoTowFourZeroStatuses[i].Channel);
                            }
                        }
                        _isCommon24Change = false;
                    }
                    catch (Exception e)
                    {
                        UpdateMessage(e.Message, LogLevel.Error);
                    }
                }, _cancellTask.Token);
            }
            catch (Exception e)
            {
                UpdateMessage(e.Message, LogLevel.Error);
            }
        }

        #endregion 绑定方法

        #region 初始化绑定属性和命令

        //private ObservableCollection<DiDoStatusModel> _diDoCommonStatuses;
        private ObservableCollection<DiDoStatusModel> _diDoCommonStatuses;

        /// <summary>
        /// 通用IO
        /// </summary>
        public ObservableCollection<DiDoStatusModel> DiDoCommonStatuses
        {
            set
            {
                _diDoCommonStatuses = value;
                this.SetProperty();
            }
            get
            {
                return _diDoCommonStatuses;
            }
        }

        private ObservableCollection<DiDoStatusModel> _diDoThreePointThreeVStatuses;

        /// <summary>
        /// 3.3V IO
        /// </summary>
        public ObservableCollection<DiDoStatusModel> DiDoThreePointThreeVStatuses
        {
            set
            {
                _diDoThreePointThreeVStatuses = value;
                this.SetProperty();
            }
            get
            {
                return _diDoThreePointThreeVStatuses;
            }
        }

        private ObservableCollection<DiDoStatusModel> _diDoTowFourZeroStatuses;

        /// <summary>
        /// 24V IO
        /// </summary>
        public ObservableCollection<DiDoStatusModel> DiDoTowFourZeroStatuses
        {
            set
            {
                _diDoTowFourZeroStatuses = value;
                this.SetProperty();
            }
            get
            {
                return _diDoTowFourZeroStatuses;
            }
        }

        private Command _windowLoadedCommand;

        public Command WindowLoadedCommand
        {
            set
            {
                _windowLoadedCommand = value;
            }
            get
            {
                return _windowLoadedCommand;
            }
        }

        private Command _windowClosingCommand;

        public Command WindowClosingCommand
        {
            set
            {
                _windowClosingCommand = value;
            }
            get
            {
                return _windowClosingCommand;
            }
        }

        #endregion 初始化绑定属性和命令

        #region 普通方法

        /// <summary>
        /// IO写入方法
        /// </summary>
        private void DiDoCommonStatuseChanged(DiDoStatusModel obj, bool value)
        {
            int index = obj.Channel;

            switch (obj.Type)
            {
                case DiDoType.Common:
                    if (!_isCommonIOChange)
                    {
                        Global._PqwIoCommon.SetDO(index, value);
                        Global._PqwIoCommon.GetDO();
                        DiDoCommonStatuses[index + 6].IsbackGround = true;
                        DiDoCommonStatuses[index + 6].Status = Global._PqwIoCommon.GetDO(DiDoCommonStatuses[index + 6].Channel);
                    }
                    break;

                case DiDoType.ThreePointThree:
                    if (!_isCommon3Change)
                    {
                        Global._PqwIoThreePointThree.SetDO(index, value);
                        Global._PqwIoThreePointThree.GetDO();
                        DiDoThreePointThreeVStatuses[index].IsbackGround = true;
                        DiDoThreePointThreeVStatuses[index].Status = Global._PqwIoThreePointThree.GetDO(DiDoThreePointThreeVStatuses[index].Channel);
                    }

                    break;

                case DiDoType.TwoFour:
                    if (!_isCommon24Change)
                    {
                        Global._PqwIoTwoFour.SetDO(index, value);
                        Global._PqwIoTwoFour.GetDO();
                        DiDoTowFourZeroStatuses[index].IsbackGround = true;
                        DiDoTowFourZeroStatuses[index].Status = Global._PqwIoTwoFour.GetDO(DiDoTowFourZeroStatuses[index].Channel);
                    }

                    break;
            }
        }

        private void UpdateMessage(string msg, LogLevel logLevel = LogLevel.Info)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                updatemessage?.Invoke(msg, logLevel);
            });
        }

        #endregion 普通方法
    }
}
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
using Vision001.ViewModels;

namespace Vision001.Views
{
    /// <summary>
    /// CollectDateView.xaml 的交互逻辑
    /// </summary>
    public partial class CollectDateView : UserControl
    {
        public CollectDateView()
        {
            InitializeComponent();
            this.DataContext = new CollectDataViewModel(this);
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vision001.Base;

namespace Vision001.Models
{
    /// <summary>
    /// 产能统计DataGrid的itemsource绑定的类
    /// </summary>
    public class SearchData : NotifyPorperChanged
    {
        private string time;

        public string Time
        {
            get { return time; }
            set
            {
                time = value;
                this.SetProperty();
            }
        }

        private string total;

        public string Total
        {
            get { return total; }
            set
            {
                total = value;
                this.SetProperty();
            }
        }

        private string oknum;

        public string OKNum
        {
            get { return oknum; }
            set
            {
                oknum = value;
                this.SetProperty();
            }
        }

        private string ngnum;

        public string NGnum
        {
            get { return ngnum; }
            set
            {
                ngnum = value;
                this.SetProperty();
            }
        }
    }
}
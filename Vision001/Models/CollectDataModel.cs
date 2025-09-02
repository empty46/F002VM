using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vision001.Base;

namespace Vision001.Models
{
    public class CollectDataModel : NotifyPorperChanged
    {
        private string _indexname;

        public string IndexName
        {
            set
            {
                _indexname = value;
                this.SetProperty();
            }
            get
            {
                return _indexname;
            }
        }

        private double _index;

        /// <summary>
        /// 当前通道的值
        /// </summary>
        public double Index
        {
            set
            {
                _index = value;
                this.SetProperty();
            }
            get
            {
                return _index;
            }
        }

        //private int _index2;

        //public int Index2
        //{
        //    set
        //    {
        //        _index2 = value;
        //        this.SetProperty();
        //    }
        //    get
        //    {
        //        return _index2;
        //    }
        //}

        //private int _index3;

        //public int Index3
        //{
        //    set
        //    {
        //        _index3 = value;
        //        this.SetProperty();
        //    }
        //    get
        //    {
        //        return _index3;
        //    }
        //}

        //private int _index4;

        //public int Index4
        //{
        //    set
        //    {
        //        _index4 = value;
        //        this.SetProperty();
        //    }
        //    get
        //    {
        //        return _index4;
        //    }
        //}

        //private int _index5;

        //public int Index5
        //{
        //    set
        //    {
        //        _index5 = value;
        //        this.SetProperty();
        //    }
        //    get
        //    {
        //        return _index5;
        //    }
        //}

        //private int _index6;

        //public int Index6
        //{
        //    set
        //    {
        //        _index6 = value;
        //        this.SetProperty();
        //    }
        //    get
        //    {
        //        return _index6;
        //    }
        //}

        //private int _index7;

        //public int Index7
        //{
        //    set
        //    {
        //        _index7 = value;
        //        this.SetProperty();
        //    }
        //    get
        //    {
        //        return _index7;
        //    }
        //}

        //private int _index8;

        //public int Index8
        //{
        //    set
        //    {
        //        _index8 = value;
        //        this.SetProperty();
        //    }
        //    get
        //    {
        //        return _index8;
        //    }
        //}
    }
}
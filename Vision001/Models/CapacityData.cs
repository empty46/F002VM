using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision001.Models
{
    /// <summary>
    /// 产能数据类
    /// </summary>
    public class CapacityData
    {
        [SugarColumn(IsIdentity = true, IsPrimaryKey = true)]
        public int ID { get; set; }

        public string Time { get; set; }

        [SugarColumn(IsNullable = true)]//可以为NULL
        public int Total { get; set; }

        public int OKnums { get; set; }
        public int NGnums { get; set; }
    }
}
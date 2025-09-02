using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Vision001.Models
{
    /// <summary>
    /// xml配置文件序列化类
    /// </summary>
    [Serializable]
    public class ConfigsModel
    {
        public List<Config> Configs { get; set; }
        public List<User> Users { get; set; }
    }
}
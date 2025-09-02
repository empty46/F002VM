using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Vision001.Models
{
    /// <summary>
    /// 用户信息类
    /// </summary>
    [XmlRoot("系统配置")]
    [Serializable]
    public class User
    {
        [XmlElement("用户名")]
        public string UserName { get; set; }

        [XmlElement("用户密码")]
        public string UserPassword { get; set; }

        [XmlElement("用户权限")]
        public int UserLevel { get; set; }
    }
}
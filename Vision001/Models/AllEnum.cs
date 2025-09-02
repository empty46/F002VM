using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision001.Models
{
    public class AllEnum
    {
    }

    /// <summary>
    /// 通用DO定义
    /// </summary>
    public enum CommonIODefineDo
    {
        电磁阀,
        红灯,
        黄灯,
        绿灯
    }

    /// <summary>
    /// 通用DI定义
    /// </summary>
    public enum CommonIODefineDi
    {
        启动,
        急停,
        复位,
        安全光幕,
        气缸原点,
        气缸到位
    }

    public enum StationSatus
    {
        运行,
        停止,
        空闲
    }
}
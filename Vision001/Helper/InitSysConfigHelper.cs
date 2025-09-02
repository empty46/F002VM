using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;

namespace Vision001.Helper
{
    public static class InitSysConfigHelper
    {
        /// <summary>
        /// 加载测试配置Excel表
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> LoadMethods()
        {
            try
            {
                if (Global._Config != null)
                {
                    //读取当前配置的sysconfig配置文件
                    ExcelHelper.ReadAllSheets(Global._Config.PathMothedaPath);

                    //加载IO配置
                    ExcelHelper.ReadIOSheet();

                    //加载测试配置
                    ExcelHelper.ReadTestConfigSheet();

                    //加载测试方法配置
                    ExcelHelper.ReadTestMethodSheet();

                    //加载测试流程配置
                    ExcelHelper.ReadTestProcedureSheet();

                    //加载所有测试方法
                    TestMethodHelper.LoadAllMethods();
                }
                else
                {
                    Mylog.Error(new Exception("当前未加载配置文件"));
                    return false;
                }
            }
            catch (Exception e)
            {
                Mylog.Error(e);
                return false;
            }

            return true;
        }
    }
}
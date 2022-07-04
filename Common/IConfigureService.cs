using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Typhoon.Workbench.Common
{
    public interface IConfigureService
    {
        /// <summary>
        /// 程序启动后配置
        /// </summary>
        void Configure();
    }
}

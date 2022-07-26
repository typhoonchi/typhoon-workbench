using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Typhoon.Workbench.Common
{
    public class MessageModel
    {
        public string Message { get; set; } 
        public string Filter { get; set; }
        public object Model { get; set; }
    }
    public class MessageEvent :PubSubEvent<MessageModel>
    {

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MessageExchangeApp
{
    public class MessageEventaArgs: EventArgs
    {
        public string Message { get; private set; }

        public MessageEventaArgs(string message)
        {
            Message = message;
        }
    }
}

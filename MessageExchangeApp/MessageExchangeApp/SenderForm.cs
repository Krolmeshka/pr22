using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MessageExchangeApp
{
    public partial class SenderForm : Form
    {
        public event EventHandler<MessageEventaArgs> MessageSent;
        public SenderForm()
        {
            InitializeComponent();
        }

        private void textBoxMessage_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSendMessage_Click(object sender, EventArgs e)
        {
            string message = textBoxMessage.Text;
            OnMessageSent(new MessageEventaArgs(message));
        }
        protected virtual void OnMessageSent(MessageEventaArgs e)
        {
            MessageSent?.Invoke(this, e);
        }
        private void SenderForm_Load(object sender,EventArgs e)
        { 
        }
    }
}

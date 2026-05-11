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
    public partial class MainForm : Form
    {
        private ReceiverForm receiverForm;
        public MainForm()
        {
            InitializeComponent();
            receiverForm = new ReceiverForm();
            receiverForm.Show();
        }

        private void btnOpenSender_Click(object sender, EventArgs e)
        {
            SenderForm senderForm = new SenderForm();
            senderForm.MessageSent += receiverForm.OnMessageReceived;
            senderForm.Show();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiscordWebhookTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.MaximumSize = new System.Drawing.Size(555, 264);
            this.MinimumSize = new System.Drawing.Size(555, 264);

        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

            // sendWebHook modülü 
            public static void sendWebHook(string URL, string username, string msg)
          {
            Http.Post(URL, new NameValueCollection()
            {
                {
                    "username",
                    username
                },

                {
                    "content",
                    msg
                }
            });
          }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            sendWebHook(textBox1.Text, textBox2.Text, textBox3.Text);
        }
        // sendWebHook modülü end




    }
}

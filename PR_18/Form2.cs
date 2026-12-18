using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PR_18
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkLabel1.LinkVisited = true;
            System.Diagnostics.Process.Start("https://login.microsoftonline.com/common/oauth2/v2.0/authorize?client_id=9199bf20-a13f-4107-85dc-02114787ef48&scope=https%3A%2F%2Foutlook.office.com%2F.default%20openid%20profile%20offline_access&redirect_uri=https%3A%2F%2Foutlook.live.com%2Fmail%2F&client-request-id=eb2087f2-6a6f-d8d1-ab9c-782d48e0bffe&response_mode=fragment&client_info=1&clidata=1&prompt=select_account&nonce=01a27da8-cbc5-73b1-8ae9-aab3881ff118&state=eyJpZCI6IjAxYTI3ZGE4LWNiYzUtN2YwZi05MzZhLTNjZjU2OTkzZDBiNiIsIm1ldGEiOnsiaW50ZXJhY3Rpb25UeXBlIjoicmVkaXJlY3QifX0%3D%7CaHR0cHM6Ly9vdXRsb29rLmxpdmUuY29tL21haWwvP2RlZXBsaW5rPW1haWwlMkYmc2Vzc2lvbklkPWQ4N2I1MzA4LWRjYmYtNDM3Ny04M2JlLTRiMDdiZThkMzI2NiZjdWx0dXJlPXJ1LXJ1JmNvdW50cnk9cnU%7CeyJwcm9tcHQiOiJzZWxlY3RfYWNjb3VudCJ9&claims=%7B%22access_token%22%3A%7B%22xms_cc%22%3A%7B%22values%22%3A%5B%22CP1%22%5D%7D%7D%7D&x-client-SKU=msal.js.browser&x-client-VER=5.12.0&response_type=code&code_challenge=uMh8gNxM9Ufa4X-pci_G5mJdFrLgJBWUyzT4XOlNBCg&code_challenge_method=S256&cobrandid=ab0455a0-8d03-46b9-b18b-df2f57b9e44c&fl=dob%2Cflname%2Cwld");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        //private void label4_Click(object sender, EventArgs e)
        //{

        //}

        //private void label4_Click(object sender, EventArgs e)
        //{

        //}
    }
}

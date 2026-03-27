using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Currency
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(TextBox1.Text);
            a = a * 89;
            Label2.Text = a.ToString();
            RadioButton2.Checked = false;
            RadioButton3.Checked = false;
            RadioButton4.Checked = false;
        }

        protected void RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(TextBox1.Text);
            a = a / 89;
            Label2.Text = a.ToString();
            RadioButton1.Checked = false;
            RadioButton3.Checked = false;
            RadioButton4.Checked = false;

        }

        protected void RadioButton3_CheckedChanged(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(TextBox1.Text);
            a = a * 85;
            Label2.Text = a.ToString();
            RadioButton2.Checked = false;
            RadioButton1.Checked = false;
            RadioButton4.Checked = false;

        }

        protected void RadioButton4_CheckedChanged(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(TextBox1.Text);
            a = a / 85;
            Label2.Text = a.ToString();
            RadioButton1.Checked = false;
            RadioButton2.Checked = false;
            RadioButton3.Checked = false;

        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
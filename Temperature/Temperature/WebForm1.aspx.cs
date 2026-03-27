using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Temperature
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(TextBox1.Text);
            a = ((9 / 5) * a) + 32;
            Label1.Text = a.ToString();
            RadioButton2.Checked = false;

        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        protected void RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(TextBox1.Text);
            a = (0.55) * (a - 32);
            Label1.Text = a.ToString();
            RadioButton1.Checked = false;

        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calculator
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int a, b, c, d,result;
            a = Convert.ToInt16(TextBox2.Text);
            b = Convert.ToInt16(TextBox3.Text);
            c = Convert.ToInt16(TextBox4.Text);
            d = Convert.ToInt16(TextBox5.Text);

            result = a + b + c + d;

            TextBox6.Text = result.ToString();

        }
    }
}
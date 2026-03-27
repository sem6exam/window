using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calendar
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            Calendar1.FirstDayOfWeek = FirstDayOfWeek.Sunday;
            Calendar1.NextPrevFormat = NextPrevFormat.ShortMonth;
            Label2.Text = "Todays Date:" + Calendar1.TodaysDate.ToShortDateString();
            Label3.Text = "Christmas vacation starts on 25th December";
            TimeSpan d = new DateTime(2025, 12, 25) - DateTime.Now;
            Label4.Text = "Days Remaining for Christmas vacation:" + d.Days.ToString();
            TimeSpan d1 = new DateTime(2025, 12, 31) - DateTime.Now;
            Label5.Text = "Days Remaining for New Year:" + d1.Days.ToString();
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            Label1.Text = "Your selection date is:" + Calendar1.SelectedDate.ToString();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Label1.Text = "";
            Label2.Text = "";
            Label3.Text = "";
            Label4.Text = "";
            Label5.Text = "";

        }
    }
}
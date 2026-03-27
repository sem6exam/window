using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student
{
    public partial class WebForm1 : System.Web.UI.Page
    {

        static List<Dictionary<string, string>> datalist = new List<Dictionary<string, string>>();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            String id = TextBox1.Text;
            String name = TextBox2.Text;
            String course = TextBox3.Text;
            String dob = TextBox4.Text;

            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict["ID"] = id;
            dict["Name"] = name;
            dict["Course"] = course;
            dict["DoB"] = dob;

            datalist.Add(dict);

            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";

            Label5.Text = "Data Added Successfully !";

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Label6.Text = "";

            foreach(var dict in datalist)
            {
                Label6.Text += "<br/>" + "ID:" + dict["ID"] + "<br/>" + "Name:" + dict["Name"] + "<br/>" + "Course:" + dict["Course"] + " <br/>" + "DOB:" + dict["DoB"]+"<br/>";
            }
           
        }
    }
}
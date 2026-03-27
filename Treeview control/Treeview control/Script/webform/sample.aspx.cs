using System;
using System.Data;
using System.Web.UI.WebControls;

namespace Treeview_control.Script.webform
{
    public partial class WebForm3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataList1.Visible = false;
            }
        }

        
        protected void TreeView1_SelectedNodeChanged(object sender, EventArgs e)
        {
            string selectedValue = TreeView1.SelectedNode.Value;

            if (selectedValue == "STUDENTDATA")
            {
                LoadStudentData();
            }
        }

        private void LoadStudentData()
        {
            string xmlPath = Server.MapPath("~/XMLFile1.xml");
            DataSet ds = new DataSet();
            ds.ReadXml(xmlPath);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataList1.DataSource = ds.Tables[0];
                DataList1.DataBind();
                DataList1.Visible = true;
            }
            else
            {
                DataList1.DataSource = null;
                DataList1.DataBind();
                DataList1.Visible = false;
            }
        }
    }
}
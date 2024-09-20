using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CMS_Web
{
    public partial class Upload_Treatment_Doc : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnBackToTreatment_Click(object sender, EventArgs e)
        {
       
            Response.Redirect("~/AddTreatmentDetails.aspx");
        }

        protected void btnSaveModal_Click(object sender, EventArgs e)
        {

        }
    }
}
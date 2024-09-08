using CMS_BusinessLogic;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CMS_Web
{
    public partial class PatientReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindReport();
            }
        }

        private void BindReport()
        {
            int patientId = 1;
            // Step 1: Get Data from MySQL Data Layer
            PatientRecord_BL record_BL = new PatientRecord_BL();
            DataSet ds = record_BL.GetPatientRecordBL(patientId); 
            
            //DataTable dt = dataAccess.GetSalesData();

            // Step 2: Bind Data to ReportViewer
            ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Report1.rdlc");

            // Step 3: Create and Assign ReportDataSource
            ReportDataSource rds = new ReportDataSource("DataSet1", ds); // DataSet1 is the name defined in the RDLC file

            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(rds);

            // Step 4: Refresh ReportViewer
            ReportViewer1.LocalReport.Refresh();
        }




    }
}
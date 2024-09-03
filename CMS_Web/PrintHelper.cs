using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using CMS_Web;
using System.Web.UI.HtmlControls;

namespace CMS_Web
{
    public class PrintHelper
    {
        public PrintHelper()
        {
            // Constructor logic if needed
        }

        public static void PrintWebControl(Control ctrl)
        {
            PrintWebControl(ctrl, string.Empty);
        }

        public static void PrintWebControl(Control ctrl, string Script)
        {
            // Create a StringWriter to capture the HTML output
            StringWriter stringWrite = new StringWriter();
            HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);

            // Ensure the control has a proper width for printing
            if (ctrl is WebControl)
            {
                Unit w = new Unit(100, UnitType.Percentage);
                ((WebControl)ctrl).Width = w;
            }

            // Create a new Page to render the control
            Page pg = new Page();
            pg.EnableEventValidation = false;

            // Register JavaScript if provided
            if (Script != string.Empty)
            {
                pg.ClientScript.RegisterStartupScript(pg.GetType(), "PrintJavaScript", Script);
            }

            // Add the control to a form in the page
            HtmlForm frm = new HtmlForm();
            pg.Controls.Add(frm);
            frm.Attributes.Add("runat", "server");
            frm.Controls.Add(ctrl);

            // Render the control to HTML
            pg.DesignerInitialize();
            pg.RenderControl(htmlWrite);

            // Send the HTML to the client and trigger print
            string strHTML = stringWrite.ToString();
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.Write(strHTML);
            HttpContext.Current.Response.Write("<script>window.print();</script>");
            HttpContext.Current.Response.End();
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationASPday2_
{
    public partial class ValidateForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (txtpass.Text.Length>6)
            {
                lblmsg.Text = "Data Validated..., saving now";
                lblmsg.ForeColor = System.Drawing.Color.DarkGreen;
            }
            else
            {
                lblmsg.Text = "Validation Failed.., not saving";
                lblmsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (args.Value == "")
            {
                args.IsValid = false;
            }
            else
            {
                if (args.Value.Length > 6)
                {
                    args.IsValid = true;
                }
                else
                    args.IsValid = false;
            }
        }


    }
}
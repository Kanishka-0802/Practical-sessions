using System;

namespace WebApplicationAspday2
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Optional: set initial text
            if (!IsPostBack)
            {
                lblMessage.Text = "Welcome to ASP.NET Web Forms!";
            }
        }

        protected void btnClick_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "Button clicked! This is code-behind.";
        }
    }
}

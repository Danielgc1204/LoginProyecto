using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LOGIN
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Redirigir inmediatamente a Login
            if (!IsPostBack)
            {
                Response.Redirect("Login.aspx");
            }
        }
    }
}
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentWebApp  // ← CHANGE THIS TO YOUR NAMESPACE
{
    public partial class Students : Page
    {
        string cs = ConfigurationManager.ConnectionStrings["StudentDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        void LoadData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students ORDER BY StudentID", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvStudents.DataSource = dt;
                    gvStudents.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowMsg("Error:  " + ex.Message, false);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                ShowMsg("First Name and Last Name are required!", false);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = "INSERT INTO Students (FirstName, LastName, Email, Phone, Course) VALUES (@fn, @ln, @em, @ph, @co)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@em", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@ph", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@co", txtCourse.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();

                    ShowMsg("Student added successfully!", true);
                    Clear();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                ShowMsg("Error: " + ex.Message, false);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                ShowMsg("Please select a student to update!", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                ShowMsg("First Name and Last Name are required!", false);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = "UPDATE Students SET FirstName=@fn, LastName=@ln, Email=@em, Phone=@ph, Course=@co WHERE StudentID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", txtID.Text);
                    cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@em", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@ph", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@co", txtCourse.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();

                    ShowMsg("Student updated successfully!", true);
                    Clear();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                ShowMsg("Error: " + ex.Message, false);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                ShowMsg("Please select a student to delete!", false);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = "DELETE FROM Students WHERE StudentID=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", txtID.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    ShowMsg("Student deleted successfully!", true);
                    Clear();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                ShowMsg("Error: " + ex.Message, false);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        protected void gvStudents_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRow")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvStudents.Rows[index];

                txtID.Text = row.Cells[0].Text;
                txtFirstName.Text = row.Cells[1].Text;
                txtLastName.Text = row.Cells[2].Text;
                txtEmail.Text = row.Cells[3].Text;
                txtPhone.Text = row.Cells[4].Text;
                txtCourse.Text = row.Cells[5].Text;
            }
        }

        void Clear()
        {
            txtID.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtCourse.Text = "";
        }

        void ShowMsg(string msg, bool isSuccess)
        {
            lblMessage.Text = msg;
            lblMessage.CssClass = isSuccess ? "msg success" : "msg error";
            lblMessage.Visible = true;
        }
    }
}
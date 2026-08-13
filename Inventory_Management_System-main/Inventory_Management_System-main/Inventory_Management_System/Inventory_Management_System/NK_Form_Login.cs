using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class NK_Form_Login : Form
    {
        private Database database = new Database();

        public NK_Form_Login()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void Log_in_Load(object sender, EventArgs e)
        {
            // any startup logic
        }

        private void NK_pic_OpenEye_Click(object sender, EventArgs e)
        {
            NK_txt_PassL.UseSystemPasswordChar = false;
            NK_pic_OpenEye.Visible = false;
            NK_pic_ClosedEye.Visible = true;
        }

        private void NK_pic_ClosedEye_Click(object sender, EventArgs e)
        {
            NK_txt_PassL.UseSystemPasswordChar = true;
            NK_pic_OpenEye.Visible = true;
            NK_pic_ClosedEye.Visible = false;
        }

        private void NK_pic_Clear_Click(object sender, EventArgs e)
        {
            NK_txt_UserL.Text = string.Empty;
            NK_txt_PassL.Text = string.Empty;
        }

        private void NK_linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                var signup = new NK_Form_SignUp();
                signup.ShowDialog();
            }
            catch { }
        }

        private void NK_btn_Login_Click(object sender, EventArgs e)
        {
            string loginUser = NK_txt_UserL.Text.Trim();
            string passUser = md5.hashPassword(NK_txt_PassL.Text);

            if (string.IsNullOrEmpty(loginUser) || string.IsNullOrEmpty(NK_txt_PassL.Text))
            {
                MessageBox.Show("Username and password are required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                database.openConnection();

                string queryString = "SELECT id, login_user, password_user, permission FROM Users WHERE login_user = @loginUser AND password_user = @passUser";

                using (SqlCommand command = new SqlCommand(queryString, database.GetSqlConnection()))
                {
                    command.Parameters.AddWithValue("@loginUser", loginUser);
                    command.Parameters.AddWithValue("@passUser", passUser);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            checkPermission permission = new checkPermission(reader.GetString(1), reader.GetBoolean(3));

                            MessageBox.Show("You successfully logged in!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            NK_Form_Inventory form_Inventory = new NK_Form_Inventory(permission);
                            this.Hide();
                            form_Inventory.ShowDialog();
                            this.Show();
                        }
                        else
                        {
                            MessageBox.Show("The account does not exist!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                database.closeConnection();
            }
        }
    }
}

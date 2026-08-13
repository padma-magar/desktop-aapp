using System;
using System.Data.SqlClient;
using System.Windows.Forms;

public partial class Log_in : Form
{
    private Database database = new Database();
    private MD5Hash md5 = new MD5Hash();

    public TextBox NK_txt_PassL { get; private set; }

    private void NK_btn_Login_Click(object sender, EventArgs e)
    {
                string loginUser = NK_txt_UserL.Text.Trim();
        string passUser = md5.hashPassword(NK_txt_PassL.Text);

        if (string.IsNullOrEmpty(loginUser) || string.IsNullOrEmpty(passUser))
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

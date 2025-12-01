using System;
using System.Windows.Forms;
using Dclinic__system.Data;
using Dclinic__system.Repositories;

namespace Dclinic__system
{
    public partial class Login : Form
    {
        private DentalClinicContext _context;
        private readonly UserRepository _userRepo;

        public Login()
        {
            InitializeComponent();
            _context = new DentalClinicContext();
            _userRepo = new UserRepository(_context);
            
            // Subscribe to FormClosing to dispose DbContext
            this.FormClosing += Login_FormClosing;
        }

        private void Login_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            // Dispose DbContext when form is closing
            if (_context != null)
            {
                _context.Dispose();
                _context = null;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Trim whitespace from inputs
                string username = UnameTb.Text.Trim();
                string password = UpassTb.Text.Trim();

                // Validate inputs
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter both username and password", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate user using EF
                var user = _userRepo.ValidateUser(username, password);

                if (user != null)
                {
                    AppointmentForm App = new AppointmentForm();
                    App.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Wrong username or password", "Login Failed", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UnameTb.Text = "";
                    UpassTb.Text = "";
                    UnameTb.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AdminLogin log = new AdminLogin();
            log.Show();
            this.Hide();
        }


    }
}

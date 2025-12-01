using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dclinic__system.Data;
using Dclinic__system.Repositories;

namespace Dclinic__system
{
    public partial class AdminLogin : Form
    {
        private DentalClinicContext _context;
        private UserRepository _userRepo;

        public AdminLogin()
        {
            InitializeComponent();
            _context = new DentalClinicContext();
            _userRepo = new UserRepository(_context);
            
            // Subscribe to FormClosing to dispose DbContext
            this.FormClosing += AdminLogin_FormClosing;
        }

        private void AdminLogin_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            // Dispose DbContext when form is closing
            if (_context != null)
            {
                _context.Dispose();
                _context = null;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(AdminPass.Text))
                {
                    MessageBox.Show("Enter Admin password", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Authenticate using "admin" username and provided password
                var user = _userRepo.ValidateUser("admin", AdminPass.Text);

                if (user != null)
                {
                    PatientForm pat = new PatientForm();
                    pat.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Wrong password. Contact Admin", "Authentication Failed", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    AdminPass.Text = "";
                    AdminPass.Focus();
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
            Login log = new Login();
            log.Show();
            this.Hide();
        }
    }
}

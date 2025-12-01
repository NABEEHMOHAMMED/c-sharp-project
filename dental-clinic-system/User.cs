using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Dclinic__system.Data;
using Dclinic__system.Repositories;
using Dclinic__system.Models;

namespace Dclinic__system
{
    public partial class UserForm : Form
    {
        private DentalClinicContext _context;
        private readonly UserRepository _userRepo;

        public UserForm()
        {
            InitializeComponent();
            _context = new DentalClinicContext();
            _userRepo = new UserRepository(_context);
            
            // Subscribe to FormClosing to dispose DbContext
            this.FormClosing += UserForm_FormClosing;
        }

        private void UserForm_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            // Dispose DbContext when form is closing
            if (_context != null)
            {
                _context.Dispose();
                _context = null;
            }
        }

        private void User_Load(object sender, EventArgs e)
        {
            Populate();
        }

        void Populate()
        {
            try
            {
                var users = _userRepo.GetAll().ToList();
                UserDGV.DataSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}");
            }
        }

        void clear()
        {
            UNameTb.Text = "";
            UpswTb.Text = "";
            PhoneTb.Text = "";
            Key = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(UNameTb.Text) || 
                    string.IsNullOrWhiteSpace(UpswTb.Text) || 
                    string.IsNullOrWhiteSpace(PhoneTb.Text))
                {
                    MessageBox.Show("Missing Information");
                    return;
                }

                var user = new User
                {
                    UserName = UNameTb.Text.Trim(),
                    UserPassword = UpswTb.Text.Trim(),
                    Phone = PhoneTb.Text.Trim()
                };

                _userRepo.Add(user);
                _userRepo.Save();

                MessageBox.Show("User Successfully Added");
                Populate();
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        int Key = 0;

        private void button2_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Select The User");
            }
            else
            {
                try
                {
                    _userRepo.Delete(Key);
                    _userRepo.Save();
                    MessageBox.Show("User Deleted SUCCESSFULLY");
                    Populate();
                    clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void UserDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Key = Convert.ToInt32(UserDGV.Rows[e.RowIndex].Cells["UserId"].Value);
        }

        private void UserDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            UserDGV_CellContentClick(sender, e);
        }

        private void PhoneTb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Error,phone number can,t contain letters");
            }
        }

        // Navigation
        private void label7_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            PatientForm pat = new PatientForm();
            pat.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Doctors doc = new Doctors();
            doc.Show();
            this.Hide();
        }


    }
}

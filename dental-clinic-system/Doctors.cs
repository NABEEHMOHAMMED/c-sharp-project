using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Dclinic__system.Data;
using Dclinic__system.Repositories;
using Dclinic__system.Models;

namespace Dclinic__system
{
    public partial class Doctors : Form
    {
        private DentalClinicContext _context;
        private readonly Repository<Doctor> _doctorRepo;

        public Doctors()
        {
            InitializeComponent();
            _context = new DentalClinicContext();
            _doctorRepo = new Repository<Doctor>(_context);
            
            // Subscribe to FormClosing to dispose DbContext
            this.FormClosing += Doctors_FormClosing;
        }

        private void Doctors_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            // Dispose DbContext when form is closing
            if (_context != null)
            {
                _context.Dispose();
                _context = null;
            }
        }

        private void Doctors_Load(object sender, EventArgs e)
        {
            loadrecord();
        }

        void loadrecord()
        {
            try
            {
                var doctors = _doctorRepo.GetAll().ToList();
                DDGV.DataSource = doctors;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading doctors: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(DocNameTb.Text) || 
                    string.IsNullOrWhiteSpace(DocPhone.Text) || 
                    string.IsNullOrWhiteSpace(DocAddressTb.Text) || 
                    GenderCb.SelectedItem == null)
                {
                    MessageBox.Show("Missing Information");
                    return;
                }

                var doctor = new Doctor
                {
                    DocName = DocNameTb.Text.Trim(),
                    DocPhone = DocPhone.Text.Trim(),
                    DocAddress = DocAddressTb.Text.Trim(),
                    DocGender = GenderCb.SelectedItem.ToString(),
                    DocEmail = emailTb.Text.Trim()
                };

                _doctorRepo.Add(doctor);
                _doctorRepo.Save();

                MessageBox.Show("Doctor Added Successfully");
                clear();
                loadrecord();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (MessageBox.Show("Are you sure to delete?", "Delete record", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(DDGV.Rows[e.RowIndex].Cells["DocId"].Value);
                    _doctorRepo.Delete(id);
                    _doctorRepo.Save();
                    MessageBox.Show("Deleted Successfully");
                    loadrecord();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void clear()
        {
            DocAddressTb.Text = "";
            DocPhone.Text = "";
            GenderCb.SelectedIndex = -1;
            DocNameTb.Text = "";
            emailTb.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Search functionality
            try
            {
                var doctors = _doctorRepo.Find(d => d.DocName.Contains(DocNameTb.Text)).ToList();
                DDGV.DataSource = doctors;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DocPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("error! phone contain letters");
            }
        }

        private void emailTb_Leave(object sender, EventArgs e)
        {
            string pattern = @"^[\w!#$%&'*+\-/=?\^_`{|}~]+(\.[\w!#$%&'*+\-/=?\^_`{|}~]+)*" +
                             "@" +
                             @"((([\-\w]+\.)+[a-zA-Z]{2,4})|(([0-9]{1,3}\.){3}[0-9]{1,3}))$";

            if (Regex.IsMatch(emailTb.Text, pattern))
            {
                errorProvider1.Clear();
            }
            else
            {
                errorProvider1.SetError(this.emailTb, "plz provide valid mail");
            }
        }

        // Navigation
        private void label8_Click(object sender, EventArgs e)
        {
            AppointmentForm App = new AppointmentForm();
            App.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            PatientForm Pat = new PatientForm();
            Pat.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Treatment treat = new Treatment();
            treat.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            UserForm user = new UserForm();
            user.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            prescription prec = new prescription();
            prec.Show();
            this.Hide();
        }


    }
}

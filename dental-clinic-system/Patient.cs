using System;
using System.Linq;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Dclinic__system.Data;
using Dclinic__system.Repositories;
using Dclinic__system.Models;

namespace Dclinic__system
{
    public partial class PatientForm : Form
    {
        private DentalClinicContext _context;
        private readonly Repository<Patient> _patientRepo;

        public PatientForm()
        {
            InitializeComponent();
            _context = new DentalClinicContext();
            _patientRepo = new Repository<Patient>(_context);
            
            // Subscribe to FormClosing to dispose DbContext
            this.FormClosing += PatientForm_FormClosing;
        }

        private void PatientForm_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            // Dispose DbContext when form is closing
            if (_context != null)
            {
                _context.Dispose();
                _context = null;
            }
        }

        private void Cleardata()
        {
            PatNameTb.Text = "";
            textBox3.Text = "";
            AddressTb.Text = "";
            DOBDate.Value = DateTime.Today; // Set to today instead of empty
            AllergyTb.Text = "";
            GenderCb.SelectedIndex = -1;
            CnicTb.Text = "";
            Key = 0; // Reset the selected patient ID
        }

        void Populate()
        {
            try
            {
                var patients = _patientRepo.GetAll().ToList();
                PatientDGV.DataSource = patients;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading patients: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Patient_Load(object sender, EventArgs e)
        {
            Populate();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(PatNameTb.Text))
                {
                    MessageBox.Show("Please enter patient name", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    MessageBox.Show("Please enter phone number", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (GenderCb.SelectedItem == null)
                {
                    MessageBox.Show("Please select gender", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var patient = new Patient
                {
                    PatName = PatNameTb.Text.Trim(),
                    PatPhone = textBox3.Text.Trim(),
                    PatAddress = AddressTb.Text.Trim(),
                    PatDOB = DOBDate.Value.Date,
                    PatGender = GenderCb.SelectedItem.ToString(),
                    PatAllergies = AllergyTb.Text.Trim(),
                    PatCnic = CnicTb.Text.Trim()
                };

                _patientRepo.Add(patient);
                _patientRepo.Save();

                MessageBox.Show("Patient added successfully", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Cleardata();
                Populate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding patient: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private int Key = 0;

        private void button2_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Select The Patient");
            }
            else
            {
                try
                {
                    _patientRepo.Delete(Key);
                    _patientRepo.Save();
                    MessageBox.Show("Patient Deleted SUCCESSFULLY");
                    Populate();
                    Key = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            AppointmentForm App = new AppointmentForm();
            App.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Treatment treat = new Treatment();
            treat.Show();
            this.Hide();
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("error,phone number can,t contain letters");
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Doctors doc = new Doctors();
            doc.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            prescription prec = new prescription();
            prec.Show();
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
        {
            DashBoard dsh = new DashBoard();
            dsh.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            UserForm usr = new UserForm();
            usr.Show();
            this.Hide();
        }

        private void DOBDate_ValueChanged(object sender, EventArgs e)
        {
            if (DateTime.Today < DOBDate.Value)
            {
                MessageBox.Show("invalid date ");
                DOBDate.Value = DateTime.Today;
            }
        }

        private void PatientDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = PatientDGV.Rows[e.RowIndex];
                
                // Set the Key (Patient ID)
                Key = Convert.ToInt32(row.Cells["PatId"].Value);
                
                // Populate all fields for editing
                PatNameTb.Text = row.Cells["PatName"].Value?.ToString() ?? "";
                textBox3.Text = row.Cells["PatPhone"].Value?.ToString() ?? "";
                AddressTb.Text = row.Cells["PatAddress"].Value?.ToString() ?? "";
                AllergyTb.Text = row.Cells["PatAllergies"].Value?.ToString() ?? "";
                CnicTb.Text = row.Cells["PatCnic"].Value?.ToString() ?? "";
                
                // Set Gender ComboBox
                string gender = row.Cells["PatGender"].Value?.ToString();
                if (!string.IsNullOrEmpty(gender))
                {
                    GenderCb.SelectedItem = gender;
                }
                
                // Set Date of Birth
                if (row.Cells["PatDOB"].Value != null)
                {
                    DOBDate.Value = Convert.ToDateTime(row.Cells["PatDOB"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading patient data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CnicTb_TextChanged(object sender, EventArgs e)
        {
            Regex regex = new Regex(@"^[0-9]{5}-[0-9]{7}-[0-9]{1}$");

            if (!regex.IsMatch(CnicTb.Text))
            {
                errorProvider1.SetError(CnicTb, "Invalid CNIC format. Please enter a valid CNIC number.");
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Check if a patient is selected
            if (Key == 0)
            {
                MessageBox.Show("Please select a patient from the table to update", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(PatNameTb.Text))
                {
                    MessageBox.Show("Please enter patient name", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    MessageBox.Show("Please enter phone number", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (GenderCb.SelectedItem == null)
                {
                    MessageBox.Show("Please select gender", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get the patient from database
                var patient = _patientRepo.GetById(Key);
                
                if (patient == null)
                {
                    MessageBox.Show("Patient not found", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Update patient data
                patient.PatName = PatNameTb.Text.Trim();
                patient.PatPhone = textBox3.Text.Trim();
                patient.PatAddress = AddressTb.Text.Trim();
                patient.PatDOB = DOBDate.Value.Date;
                patient.PatGender = GenderCb.SelectedItem.ToString();
                patient.PatAllergies = AllergyTb.Text.Trim();
                patient.PatCnic = CnicTb.Text.Trim();

                // Save changes
                _patientRepo.Update(patient);
                _patientRepo.Save();

                MessageBox.Show("Patient updated successfully", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                Cleardata();
                Populate();
                Key = 0; // Reset selection
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating patient: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

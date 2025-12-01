using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Dclinic__system.Data;
using Dclinic__system.Repositories;
using Dclinic__system.Models;

namespace Dclinic__system
{
    public partial class Treatment : Form
    {
        private DentalClinicContext context;
        private readonly Repository<Models.Treatment> treatmentRepo;
        private int Key = 0;

        public Treatment()
        {
            InitializeComponent();
            context = new DentalClinicContext();
            treatmentRepo = new Repository<Models.Treatment>(context);
            
            // Subscribe to FormClosing to dispose DbContext
            this.FormClosing += Treatment_FormClosing;
        }

        private void Treatment_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            // Dispose DbContext when form is closing
            if (context != null)
            {
                context.Dispose();
                context = null;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TreatNameTb.Text) || string.IsNullOrWhiteSpace(TreatCost.Text))
                {
                    MessageBox.Show("Please fill in all required fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(TreatCost.Text, out decimal cost))
                {
                    MessageBox.Show("Please enter a valid cost", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var treatment = new Models.Treatment
                {
                    TreatName = TreatNameTb.Text.Trim(),
                    TreatCost = cost,
                    TreatDesc = TreatDesc.Text.Trim()
                };

                treatmentRepo.Add(treatment);
                treatmentRepo.Save();

                MessageBox.Show("Treatment Successfully Added", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Populate();
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding treatment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void clear()
        {
            TreatCost.Text = "";
            TreatDesc.Text = "";
            TreatNameTb.Text = "";
            Key = 0;
        }

        void Populate()
        {
            try
            {
                var treatments = treatmentRepo.GetAll().ToList();
                TreatmentDGV.DataSource = treatments;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading treatments: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Treatment_Load(object sender, EventArgs e)
        {
            Populate();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Select The Treatment", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(TreatNameTb.Text) || string.IsNullOrWhiteSpace(TreatCost.Text))
                {
                    MessageBox.Show("Please fill in all required fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(TreatCost.Text, out decimal cost))
                {
                    MessageBox.Show("Please enter a valid cost", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                    var treatment = treatmentRepo.GetById(Key);
                    if (treatment != null)
                    {
                        treatment.TreatName = TreatNameTb.Text.Trim();
                        treatment.TreatCost = cost;
                        treatment.TreatDesc = TreatDesc.Text.Trim();

                        treatmentRepo.Update(treatment);
                        treatmentRepo.Save();

                    MessageBox.Show("Treatment Updated SUCCESSFULLY", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Populate();
                    clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating treatment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Select The Treatment", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (MessageBox.Show("Are you sure you want to delete this treatment?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    treatmentRepo.Delete(Key);
                    treatmentRepo.Save();

                    MessageBox.Show("Treatment Deleted SUCCESSFULLY", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Populate();
                    clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting treatment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {
            AppointmentForm App = new AppointmentForm();
            App.Show();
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

        private void label6_Click(object sender, EventArgs e)
        {
            prescription prec = new prescription();
            prec.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BindGrid()
        {
            Populate();
        }

        private void TreatmentDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = TreatmentDGV.Rows[e.RowIndex];
                    Key = Convert.ToInt32(row.Cells["TreatId"].Value);
                    TreatNameTb.Text = row.Cells["TreatName"].Value.ToString();
                    TreatCost.Text = row.Cells["TreatCost"].Value.ToString();
                    TreatDesc.Text = row.Cells["TreatDesc"].Value?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error selecting treatment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

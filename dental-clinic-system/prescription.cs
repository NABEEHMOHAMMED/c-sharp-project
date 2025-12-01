using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Dclinic__system.Data;
using Dclinic__system.Repositories;
using Dclinic__system.Models;

namespace Dclinic__system
{
    public partial class prescription : Form
    {
        private DentalClinicContext _context;
        private readonly Repository<Prescription> _prescriptionRepo;
        private readonly Repository<Appointment> _appointmentRepo;

        public prescription()
        {
            InitializeComponent();
            _context = new DentalClinicContext();
            _prescriptionRepo = new Repository<Prescription>(_context);
            _appointmentRepo = new Repository<Appointment>(_context);
            
            // Subscribe to FormClosing to dispose DbContext
            this.FormClosing += Prescription_FormClosing;
        }

        private void Prescription_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            // Dispose DbContext when form is closing
            if (_context != null)
            {
                _context.Dispose();
                _context = null;
            }
        }

        private void prescription_Load(object sender, EventArgs e)
        {
            fillPatient();
            Populate();
            clear();
        }

        private void fillPatient()
        {
            try
            {
                // Get patients who have appointments
                var appointments = _appointmentRepo.GetAll()
                    .Select(a => new { a.PatientName })
                    .Distinct()
                    .ToList();

                PatId.DataSource = appointments;
                PatId.DisplayMember = "PatientName";
                PatId.ValueMember = "PatientName";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading patients: {ex.Message}");
            }
        }

        void Populate()
        {
            try
            {
                var prescriptions = _prescriptionRepo.GetAll().ToList();
                PresDGV.DataSource = prescriptions;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading prescriptions: {ex.Message}");
            }
        }

        void clear()
        {
            CostTb.Text = "";
            QuanTb.Text = "";
            TreatTb.Text = "";
            MedTb.Text = "";
            PatId.SelectedIndex = -1;
            key = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (PatId.SelectedValue == null || 
                    string.IsNullOrWhiteSpace(TreatTb.Text) || 
                    string.IsNullOrWhiteSpace(CostTb.Text) || 
                    string.IsNullOrWhiteSpace(MedTb.Text) || 
                    string.IsNullOrWhiteSpace(QuanTb.Text))
                {
                    MessageBox.Show("Missing Information");
                    return;
                }

                if (!int.TryParse(CostTb.Text, out int cost))
                {
                    MessageBox.Show("Invalid Cost");
                    return;
                }

                if (!int.TryParse(QuanTb.Text, out int quantity))
                {
                    MessageBox.Show("Invalid Quantity");
                    return;
                }

                var prescription = new Prescription
                {
                    PatName = PatId.SelectedValue.ToString(),
                    TreatName = TreatTb.Text,
                    PrescCost = cost,
                    Medicines = MedTb.Text,
                    PrescQty = quantity
                };

                _prescriptionRepo.Add(prescription);
                _prescriptionRepo.Save();

                MessageBox.Show("Prescription Successfully Recorded");
                Populate();
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        int key = 0;

        private void button2_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Select The Prescription");
            }
            else
            {
                try
                {
                    _prescriptionRepo.Delete(key);
                    _prescriptionRepo.Save();
                    MessageBox.Show("Deleted SUCCESSFULLY");
                    Populate();
                    clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void PresDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            key = Convert.ToInt32(PresDGV.Rows[e.RowIndex].Cells["PrescId"].Value);
            
            // Optional: Populate fields for editing
            // var row = PresDGV.Rows[e.RowIndex];
            // TreatTb.Text = row.Cells["TreatName"].Value.ToString();
            // ...
        }

        // Navigation
        private void label4_Click(object sender, EventArgs e)
        {
            Doctors doc = new Doctors();
            doc.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            PatientForm pat = new PatientForm();
            pat.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Treatment treat = new Treatment();
            treat.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            DashBoard dash = new DashBoard();
            dash.Show();
            this.Hide();
        }


    }
}

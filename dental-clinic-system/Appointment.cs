using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Dclinic__system.Data;
using Dclinic__system.Repositories;
using Dclinic__system.Models;

namespace Dclinic__system
{
    public partial class AppointmentForm : Form
    {
        private DentalClinicContext _context;
        private readonly Repository<Appointment> _appointmentRepo;
        private readonly Repository<Patient> _patientRepo;
        private readonly Repository<Doctor> _doctorRepo;

        public AppointmentForm()
        {
            InitializeComponent();
            _context = new DentalClinicContext();
            _appointmentRepo = new Repository<Appointment>(_context);
            _patientRepo = new Repository<Patient>(_context);
            _doctorRepo = new Repository<Doctor>(_context);
            
            // Subscribe to FormClosing to dispose DbContext
            this.FormClosing += AppointmentForm_FormClosing;
        }

        private void AppointmentForm_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            // Dispose DbContext when form is closing
            if (_context != null)
            {
                _context.Dispose();
                _context = null;
            }
        }

        private void Appointment_Load(object sender, EventArgs e)
        {
            fillPatient();
            fillDoctor();
            Populate();
        }

        private void fillPatient()
        {
            try
            {
                var patients = _patientRepo.GetAll().ToList();
                PatientCb.DataSource = patients;
                PatientCb.DisplayMember = "PatName";
                PatientCb.ValueMember = "PatName";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading patients: {ex.Message}");
            }
        }

        private void fillDoctor()
        {
            try
            {
                var doctors = _doctorRepo.GetAll().ToList();
                DocCb.DataSource = doctors;
                DocCb.DisplayMember = "DocName";
                DocCb.ValueMember = "DocName";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading doctors: {ex.Message}");
            }
        }

        void Populate()
        {
            try
            {
                var appointments = _appointmentRepo.GetAll().ToList();
                AppointmentDGV.DataSource = appointments;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading appointments: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (PatientCb.SelectedValue == null || DocCb.SelectedValue == null || TimeCb.SelectedItem == null)
                {
                    MessageBox.Show("Missing Information");
                    return;
                }

                string doctorName = DocCb.SelectedValue.ToString();
                string time = TimeCb.SelectedItem.ToString();
                DateTime date = Date.Value.Date;

                // Check for existing appointment
                var existingAppointment = _appointmentRepo.Find(a => 
                    a.DoctorName == doctorName && 
                    a.ApTime == time && 
                    a.ApDate == date).FirstOrDefault();

                if (existingAppointment != null)
                {
                    MessageBox.Show("An appointment already exists for this doctor at this time.");
                    return;
                }

                var appointment = new Appointment
                {
                    PatientName = PatientCb.SelectedValue.ToString(),
                    ApDate = date,
                    ApTime = time,
                    DoctorName = doctorName
                };

                _appointmentRepo.Add(appointment);
                _appointmentRepo.Save();

                MessageBox.Show("Appointment Successfully Recorded");
                Populate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // This button seems to be for deleting by ID entered manually or selected
            // But the logic in original code was using a 'Key' variable set from grid click
            // I'll implement it properly if Key is set
            if (Key == 0)
            {
                MessageBox.Show("Select The Appointment to cancel");
            }
            else
            {
                try
                {
                    _appointmentRepo.Delete(Key);
                    _appointmentRepo.Save();
                    MessageBox.Show("Appointment Deleted SUCCESSFULLY");
                    Populate();
                    Key = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        int Key = 0;

        private void AppointmentDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Key = Convert.ToInt32(AppointmentDGV.Rows[e.RowIndex].Cells["ApId"].Value);

            // Optional: Populate fields for editing if needed
            // PatientCb.SelectedValue = AppointmentDGV.Rows[e.RowIndex].Cells["PatientName"].Value.ToString();
            // ...
        }

        // Navigation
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

        private void label6_Click(object sender, EventArgs e)
        {
            DashBoard dash = new DashBoard();
            dash.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Doctors doc = new Doctors();
            doc.Show();
            this.Hide();
        }

        private void label11_Click(object sender, EventArgs e)
        {
            prescription prec = new prescription();
            prec.Show();
            this.Hide();
        }

        private void label3_Click_1(object sender, EventArgs e)
        {
            PatientForm pat = new PatientForm();
            pat.Show();
            this.Hide();
        }


    }
}

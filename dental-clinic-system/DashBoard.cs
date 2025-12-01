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
using Dclinic__system.Models;

namespace Dclinic__system
{
    public partial class DashBoard : Form
    {
        private DentalClinicContext _context;
        private readonly Repository<Appointment> _appointmentRepo;
        private readonly Repository<Patient> _patientRepo;
        private readonly Repository<User> _userRepo;

        public DashBoard()
        {
            InitializeComponent();
            _context = new DentalClinicContext();
            _appointmentRepo = new Repository<Appointment>(_context);
            _patientRepo = new Repository<Patient>(_context);
            _userRepo = new Repository<User>(_context);
            
            // Subscribe to FormClosing to dispose DbContext
            this.FormClosing += DashBoard_FormClosing;
        }

        private void DashBoard_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            // Dispose DbContext when form is closing
            if (_context != null)
            {
                _context.Dispose();
                _context = null;
            }
        }

        private void DashBoard_Load(object sender, EventArgs e)
        {
            try
            {
                PendingAppProgress.Value = 100;
                UserPogress.Value = 100;
                Patients.Value = 100;

                // Get counts using Entity Framework
                int appointmentCount = _appointmentRepo.Count();
                int patientCount = _patientRepo.Count();
                int userCount = _userRepo.Count();

                // Update labels
                Pendinglbl.Text = appointmentCount.ToString();
                Patientlbl.Text = patientCount.ToString();
                Userlbl.Text = userCount.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Doctors doc = new Doctors();
            doc.Show();
            this.Hide();
        }
    }
}

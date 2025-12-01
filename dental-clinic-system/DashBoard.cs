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
        private DentalClinicContext context;
        private readonly Repository<Appointment> appointmentRepo;
        private readonly Repository<Patient> patientRepo;
        private readonly Repository<User> userRepo;

        public DashBoard()
        {
            InitializeComponent();
            context = new DentalClinicContext();
            appointmentRepo = new Repository<Appointment>(context);
            patientRepo = new Repository<Patient>(context);
            userRepo = new Repository<User>(context);
            
            // Subscribe to FormClosing to dispose DbContext
            this.FormClosing += DashBoard_FormClosing;
        }

        private void DashBoard_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            // Dispose DbContext when form is closing
            if (context != null)
            {
                context.Dispose();
                context = null;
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
                int appointmentCount = appointmentRepo.Count();
                int patientCount = patientRepo.Count();
                int userCount = userRepo.Count();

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

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Barangay_Management_System
{
    public partial class AnnouncementStaff : Form
    {
        private BindingList<Announcement> announcements;
        private BindingSource bindingSource;

        // UPDATE THIS with your actual MySQL password
        private string connectionString = "Server=127.0.0.1;Database=barangaymanagement;Uid=root;Pwd=;";

        public AnnouncementStaff()
        {
            InitializeComponent();
            InitializeData();
            SetupDataGridView();
        }

        private void InitializeData()
        {
            announcements = new BindingList<Announcement>();
            LoadAnnouncementsFromDatabase();

            bindingSource = new BindingSource();
            bindingSource.DataSource = announcements;
        }

        private void LoadAnnouncementsFromDatabase()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT id, Title, Author, DatePosted FROM announcement";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            announcements.Add(new Announcement
                            {
                                ID = Convert.ToInt32(reader["id"]),
                                Title = reader["Title"].ToString(),
                                Author = reader["Author"].ToString(),
                                DatePosted = Convert.ToDateTime(reader["DatePosted"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDataGridView()
        {
            // Assuming your DataGridView is named dataGridView1
            // If different, change the name below
            dataGridView2.DataSource = bindingSource;
            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.Columns.Clear();

            dataGridView2.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ID",
                HeaderText = "ID",
                Width = 50
            });
            dataGridView2.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Title",
                HeaderText = "Title",
                Width = 200
            });
            dataGridView2.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Author",
                HeaderText = "Author",
                Width = 150
            });
            dataGridView2.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DatePosted",
                HeaderText = "Date Posted",
                Width = 120
            });
        }

        private void AnnouncementStaff_Load(object sender, EventArgs e)
        {
            // Data already loaded in constructor
        }

        // Navigation buttons
        private void button1_Click(object sender, EventArgs e)
        {
            DashboardStaff f3 = new DashboardStaff();
            f3.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CertificatesStaff f3 = new CertificatesStaff();
            f3.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            BlotterRecordsStaff f3 = new BlotterRecordsStaff();
            f3.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form1 f3 = new Form1();
            f3.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ResidentStaff f3 = new ResidentStaff();
            f3.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FinancialReportsStaff f3 = new FinancialReportsStaff();
            f3.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Health_ServicesStaff f3 = new Health_ServicesStaff();
            f3.Show();
            this.Hide();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            DashboardStaff f3 = new DashboardStaff();
            f3.Show();
            this.Hide();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            BlotterRecordsStaff f3 = new BlotterRecordsStaff();
            f3.Show();
            this.Hide();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            AnnouncementStaff f3 = new AnnouncementStaff();
            f3.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            CertificatesStaff f3 = new CertificatesStaff();
            f3.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }

    // Announcement Model
    public partial class Announcement
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public DateTime DatePosted { get; set; }
    }
}
namespace car_rental_system
{
    public partial class employeeDashboard : Form
    {
        public employeeDashboard()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form managementPage = new employeeManagement();
            this.Hide();
            managementPage.Show();
        }
    }
}

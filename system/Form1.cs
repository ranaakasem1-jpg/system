namespace system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        private void showControl(UserControl control)
        {
            mainpanel1.Controls.Clear();
            control.Dock = DockStyle.Fill;
            mainpanel1.Controls.Add(control);
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click_1(object sender, EventArgs e)

        {
            Dashboard uc = new Dashboard();
            showControl(uc);
        }

        private void button2_Click(object sender, EventArgs e)
        {

            employee_information uc = new employee_information();
            showControl(uc);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            attendance uc = new attendance();
            showControl(uc);
        }
    }
    }







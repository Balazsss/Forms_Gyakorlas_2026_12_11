namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private int totalMinutes = 0;
        public Form1()
        {
            InitializeComponent();

            nudMinutes.Minimum = 5;
            nudMinutes.Maximum = 300;
            nudMinutes.Increment = 5;
            nudMinutes.Value = 30;

            lblCount.Text = "Edzések száma: 0";
            lblTotal.Text = "Összesen: 0 perc";
            lblResult.Text = "Még nincs ellenőrizve.";

            btnAdd.Click += btnAdd_Click;
            btnCheck.Click += btnCheck_Click;
            
            btnExit.Click += btnExit_Click;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string activity = txtActivity.Text.Trim();

            if (string.IsNullOrEmpty(activity))
            {
                MessageBox.Show("Kérlek, add meg a mozgásformát!", "Hiányzó adat", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtActivity.Focus();
                return;
            }

            int minutes = (int)nudMinutes.Value;

            lstWorkouts.Items.Add($"{activity} – {minutes} perc");
            totalMinutes += minutes;

            lblCount.Text = $"Edzések száma: {lstWorkouts.Items.Count}";
            lblTotal.Text = $"Összesen: {totalMinutes} perc";

            if (totalMinutes >= 150)
            {
                lblTotal.ForeColor = Color.Green;
            }
            else
            {
                lblTotal.ForeColor = Color.Black;
            }

            txtActivity.Clear();
            nudMinutes.Value = 30;
            txtActivity.Focus();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtGoal.Text, out int weeklyGoal) || weeklyGoal <= 0)
            {
                MessageBox.Show("A heti célnak pozitív egész számnak kell lennie!", "Hibás heti cél", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtGoal.Focus();
                txtGoal.SelectAll();
                return;
            }

            if (totalMinutes >= weeklyGoal)
            {
                lblResult.Text = "Megvan a heti cél!";
                lblResult.ForeColor = Color.Green;
            }
            else
            {
                int missing = weeklyGoal - totalMinutes;
                lblResult.Text = $"Még {missing} perc hiányzik.";
                lblResult.ForeColor = Color.Red;
            }
        }

        private void btnNewWeek_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Valóban törölni szeretnéd az edzéseket és új hetet kezdesz?",
                "Új hét indítása",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                totalMinutes = 0;

                lstWorkouts.Items.Clear();
                lblCount.Text = "Edzések száma: 0";
                lblTotal.Text = "Összesen: 0 perc";
                lblTotal.ForeColor = Color.Black;
                lblResult.Text = "Még nincs ellenőrizve.";
                lblResult.ForeColor = SystemColors.ControlText;

                txtActivity.Clear();
                nudMinutes.Value = 30;
                txtActivity.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

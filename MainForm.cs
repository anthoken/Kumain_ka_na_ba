using System;
using System.Windows.Forms;

namespace MealMate
{
    public partial class MainForm : Form
    {
        private readonly int _userId;
        private string _userName;
        private string _userRole;

        public MainForm(int userId, string userName, string userRole)
        {
            _userId = userId;
            _userName = userName;
            _userRole = userRole;
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Hi, Welcome " + _userName + "!";
        }

        private void btnCookMenu_Click(object sender, EventArgs e)
        {
            if (!string.Equals(_userRole, "Cook", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("This is only for cooks.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (CookMenuForm cookMenuForm = new CookMenuForm(_userId))
            {
                cookMenuForm.ShowDialog();
            }
        }

        private void btnIAte_Click(object sender, EventArgs e)
        {
            using (IAteForm ateForm = new IAteForm(_userId))
            {
                ateForm.ShowDialog();
            }
        }

        private void btnWhoAte_Click(object sender, EventArgs e)
        {
            using (WhoAteForm whoAteForm = new WhoAteForm())
            {
                whoAteForm.ShowDialog();
            }
        }

        private void btnMembers_Click(object sender, EventArgs e)
        {
            if (!string.Equals(_userRole, "Cook", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Only cooks can manage family members.", "MealMate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MembersForm membersForm = new MembersForm(_userId))
            {
                membersForm.ShowDialog();

                if (membersForm.CurrentUserUpdated)
                {
                    if (!string.IsNullOrWhiteSpace(membersForm.UpdatedCurrentUserName))
                    {
                        _userName = membersForm.UpdatedCurrentUserName;
                    }
                    if (!string.IsNullOrWhiteSpace(membersForm.UpdatedCurrentUserRole))
                    {
                        _userRole = membersForm.UpdatedCurrentUserRole;
                    }

                    lblWelcome.Text = "Hi, Welcome " + _userName + "!";
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

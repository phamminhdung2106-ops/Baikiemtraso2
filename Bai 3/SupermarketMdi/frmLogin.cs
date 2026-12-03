namespace SupermarketMdi;

public partial class frmLogin : Form
{
    private string _userName = "";

    public string UserName => _userName;

    public frmLogin()
    {
        InitializeComponent();
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        // Tài khoản mẫu cho bài tập
        string user = txtUser.Text.Trim();
        if (user.Length == 0 || txtPassword.Text != "123")
        {
            MessageBox.Show(this, "Sai tên đăng nhập hoặc mật khẩu (mật khẩu mẫu: 123).", "Đăng nhập",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.SelectAll();
            txtPassword.Focus();
            return;
        }
        _userName = user;
        DialogResult = DialogResult.OK;
    }
}

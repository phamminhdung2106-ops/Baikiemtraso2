namespace SupermarketMdi;

partial class frmLogin
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblUserName = new Label();
        lblPassword = new Label();
        txtUser = new TextBox();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnCancel = new Button();
        SuspendLayout();
        // 
        // lblUserName
        // 
        lblUserName.Location = new Point(20, 27);
        lblUserName.Name = "lblUserName";
        lblUserName.Size = new Size(110, 23);
        lblUserName.Text = "Tên đăng nhập:";
        // 
        // lblPassword
        // 
        lblPassword.Location = new Point(20, 69);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(110, 23);
        lblPassword.Text = "Mật khẩu:";
        // 
        // txtUser
        // 
        txtUser.Location = new Point(140, 24);
        txtUser.Name = "txtUser";
        txtUser.Size = new Size(214, 25);
        txtUser.Text = "admin";
        // 
        // txtPassword
        // 
        txtPassword.UseSystemPasswordChar = true;
        txtPassword.Location = new Point(140, 66);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(214, 25);
        // 
        // btnLogin
        // 
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += btnLogin_Click;
        btnLogin.Location = new Point(140, 112);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(102, 34);
        btnLogin.Text = "Đăng nhập";
        // 
        // btnCancel
        // 
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(252, 112);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(102, 34);
        btnCancel.Text = "Hủy";
        // 
        // frmLogin
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(380, 170);
        Controls.Add(lblUserName);
        Controls.Add(lblPassword);
        Controls.Add(txtUser);
        Controls.Add(txtPassword);
        Controls.Add(btnLogin);
        Controls.Add(btnCancel);
        Font = new Font("Segoe UI", 10F);
        AcceptButton = btnLogin;
        CancelButton = btnCancel;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Name = "frmLogin";
        Text = "Đăng nhập";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblUserName;
    private Label lblPassword;
    private TextBox txtUser;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnCancel;
}

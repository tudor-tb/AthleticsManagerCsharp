using AthleticsModel.Service;

namespace TrackEventManagerCS.GUI;
using System;
using System.Drawing;
using System.Windows.Forms;
using TrackEventManagerCS.Controller;
using System.ComponentModel;
public class LoginForm : Form, ILoginView
{
    private LoginController _controller;
    
    private TextBox txtUsername;
    private TextBox txtPassword;
    private Button btnLogin;

    public LoginForm(IAthleticsServices service)
    {
        _controller = new LoginController(this, service);
        InitializeUI();
    }

    public string Username => txtUsername.Text;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Password 
    { 
        get => txtPassword.Text; 
        set => txtPassword.Text = value; 
    }

    public void ShowError(string message)
    {
        MessageBox.Show(message, "Eroare de Autentificare", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public void LoginSuccessful()
    {
        this.DialogResult = DialogResult.OK; 
        this.Close(); 
    }

    public void FocusPassword()
    {
        txtPassword.Focus();
    }

    private void InitializeUI()
    {
        this.Text = "Autentificare Sistem";
        this.Size = new Size(400, 300);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog; 
        this.MaximizeBox = false;

        Label lblUser = new Label { Text = "Username:", Location = new Point(40, 50), AutoSize = true };
        txtUsername = new TextBox { Location = new Point(140, 47), Width = 160 };

        Label lblPass = new Label { Text = "Parola:", Location = new Point(40, 90), AutoSize = true };
        txtPassword = new TextBox { Location = new Point(120, 87), Width = 160, PasswordChar = '*' };

        btnLogin = new Button { Text = "Login", Location = new Point(120, 140), Width = 100, Height = 35 };
        btnLogin.Click += BtnLogin_Click;

        this.AcceptButton = btnLogin;

        this.Controls.Add(lblUser);
        this.Controls.Add(txtUsername);
        this.Controls.Add(lblPass);
        this.Controls.Add(txtPassword);
        this.Controls.Add(btnLogin);
    }

    private void BtnLogin_Click(object sender, EventArgs e)
    {
        _controller.AttemptLogin();
    }
}
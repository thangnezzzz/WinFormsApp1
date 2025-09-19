namespace WinFormsApp1
{
    partial class login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(login));
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            button1 = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.Silver;
            txtUsername.Font = new Font("VNI-Vari", 13.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(219, 178);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(544, 88);
            txtUsername.TabIndex = 8;
            txtUsername.Text = "Username";
            txtUsername.MouseEnter += txtUsername_MouseEnter;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.Silver;
            txtPassword.Font = new Font("VNI-Vari", 13.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(219, 313);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(544, 88);
            txtPassword.TabIndex = 9;
            txtPassword.Text = "Password";
            txtPassword.MouseClick += txtPassword_MouseClick;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("VNI-Vari", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(274, 453);
            button1.Name = "button1";
            button1.Size = new Size(414, 130);
            button1.TabIndex = 10;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(txtPassword);
            panel1.Location = new Point(617, 251);
            panel1.Name = "panel1";
            panel1.Size = new Size(963, 832);
            panel1.TabIndex = 12;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(2152, 1201);
            Controls.Add(panel1);
            Margin = new Padding(6);
            Name = "login";
            Text = "Login Form";
            Load += login_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button button1;
        private Panel panel1;
    }
}

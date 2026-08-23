namespace Lendei_Inmobiliaria
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            Txt_password = new TextBox();
            Txt_user = new TextBox();
            Btn_login = new Button();
            Lb_pass = new Label();
            Lb_user = new Label();
            Lb_cerrar = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(65, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(389, 165);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(Txt_password);
            panel1.Controls.Add(Txt_user);
            panel1.Controls.Add(Btn_login);
            panel1.Controls.Add(Lb_pass);
            panel1.Controls.Add(Lb_user);
            panel1.Location = new Point(56, 213);
            panel1.Name = "panel1";
            panel1.Size = new Size(411, 316);
            panel1.TabIndex = 100;
            // 
            // Txt_password
            // 
            Txt_password.BackColor = SystemColors.InactiveCaption;
            Txt_password.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Txt_password.Location = new Point(23, 164);
            Txt_password.Name = "Txt_password";
            Txt_password.Size = new Size(366, 31);
            Txt_password.TabIndex = 2;
            // 
            // Txt_user
            // 
            Txt_user.BackColor = SystemColors.InactiveCaption;
            Txt_user.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Txt_user.Location = new Point(23, 71);
            Txt_user.Name = "Txt_user";
            Txt_user.Size = new Size(366, 31);
            Txt_user.TabIndex = 1;
            // 
            // Btn_login
            // 
            Btn_login.BackColor = Color.Orange;
            Btn_login.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn_login.ForeColor = Color.Black;
            Btn_login.Location = new Point(23, 234);
            Btn_login.Name = "Btn_login";
            Btn_login.Size = new Size(366, 44);
            Btn_login.TabIndex = 3;
            Btn_login.Text = "INICIAR SESIÓN";
            Btn_login.UseVisualStyleBackColor = false;
            Btn_login.Click += Btn_login_Click;
            // 
            // Lb_pass
            // 
            Lb_pass.AutoSize = true;
            Lb_pass.BackColor = Color.Transparent;
            Lb_pass.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Lb_pass.ForeColor = Color.DimGray;
            Lb_pass.Location = new Point(23, 120);
            Lb_pass.Name = "Lb_pass";
            Lb_pass.Size = new Size(135, 27);
            Lb_pass.TabIndex = 3;
            Lb_pass.Text = "Password :";
            // 
            // Lb_user
            // 
            Lb_user.AutoSize = true;
            Lb_user.BackColor = Color.Transparent;
            Lb_user.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Lb_user.ForeColor = Color.DimGray;
            Lb_user.Location = new Point(23, 31);
            Lb_user.Name = "Lb_user";
            Lb_user.Size = new Size(112, 27);
            Lb_user.TabIndex = 2;
            Lb_user.Text = "Usuario :";
            // 
            // Lb_cerrar
            // 
            Lb_cerrar.AutoSize = true;
            Lb_cerrar.BackColor = Color.Transparent;
            Lb_cerrar.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Lb_cerrar.ForeColor = Color.Red;
            Lb_cerrar.Location = new Point(474, 23);
            Lb_cerrar.Name = "Lb_cerrar";
            Lb_cerrar.Size = new Size(26, 27);
            Lb_cerrar.TabIndex = 5;
            Lb_cerrar.Text = "X";
            Lb_cerrar.Click += Lb_cerrar_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(531, 588);
            Controls.Add(Lb_cerrar);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private Label Lb_user;
        private Label Lb_pass;
        private Button Btn_login;
        private TextBox Txt_user;
        private Label Lb_cerrar;
        private TextBox Txt_password;
    }
}

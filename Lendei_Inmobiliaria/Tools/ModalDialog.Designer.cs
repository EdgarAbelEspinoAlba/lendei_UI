namespace Lendei_Inmobiliaria.Tools
{
    partial class ModalDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModalDialog));
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            btn_no = new Button();
            Btn_yes = new Button();
            Lbl_description = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(138, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(299, 104);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(btn_no);
            panel1.Controls.Add(Btn_yes);
            panel1.Controls.Add(Lbl_description);
            panel1.Location = new Point(77, 133);
            panel1.Name = "panel1";
            panel1.Size = new Size(411, 196);
            panel1.TabIndex = 4;
            // 
            // btn_no
            // 
            btn_no.BackColor = Color.Orange;
            btn_no.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_no.ForeColor = Color.Black;
            btn_no.Location = new Point(222, 121);
            btn_no.Name = "btn_no";
            btn_no.Size = new Size(127, 44);
            btn_no.TabIndex = 5;
            btn_no.Text = "NO";
            btn_no.UseVisualStyleBackColor = false;
            btn_no.Click += btn_no_Click;
            // 
            // Btn_yes
            // 
            Btn_yes.BackColor = Color.Orange;
            Btn_yes.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn_yes.ForeColor = Color.Black;
            Btn_yes.Location = new Point(61, 121);
            Btn_yes.Name = "Btn_yes";
            Btn_yes.Size = new Size(127, 44);
            Btn_yes.TabIndex = 4;
            Btn_yes.Text = "SI";
            Btn_yes.UseVisualStyleBackColor = false;
            Btn_yes.Click += btn_yes_Click;
            // 
            // Lbl_description
            // 
            Lbl_description.AutoSize = true;
            Lbl_description.BackColor = Color.Transparent;
            Lbl_description.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Lbl_description.ForeColor = Color.DimGray;
            Lbl_description.Location = new Point(21, 56);
            Lbl_description.Name = "Lbl_description";
            Lbl_description.Size = new Size(371, 27);
            Lbl_description.TabIndex = 2;
            Lbl_description.Text = "¿Estás seguro que deseas salir?";
            // 
            // ModalDialog
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(540, 367);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ModalDialog";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ModalDialog";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lb_user;
        private Panel panel1;
        private Button Btn_yes;
        private Label Lbl_description;
        private Button btn_no;
    }
}
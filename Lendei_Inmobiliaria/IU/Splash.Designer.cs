namespace Lendei_Inmobiliaria.IU
{
    partial class Splash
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Splash));
            pictureBox1 = new PictureBox();
            PbarSplash = new ProgressBar();
            LblLoading = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(190, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(384, 146);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // PbarSplash
            // 
            PbarSplash.ForeColor = Color.Gold;
            PbarSplash.Location = new Point(150, 284);
            PbarSplash.Name = "PbarSplash";
            PbarSplash.Size = new Size(469, 29);
            PbarSplash.TabIndex = 1;
            // 
            // LblLoading
            // 
            LblLoading.AutoSize = true;
            LblLoading.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblLoading.ForeColor = Color.Gold;
            LblLoading.Location = new Point(211, 224);
            LblLoading.Name = "LblLoading";
            LblLoading.Size = new Size(144, 27);
            LblLoading.TabIndex = 2;
            LblLoading.Text = "Cargando...";
            // 
            // Splash
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(752, 450);
            ControlBox = false;
            Controls.Add(LblLoading);
            Controls.Add(PbarSplash);
            Controls.Add(pictureBox1);
            Name = "Splash";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private PictureBox pictureBox1;
        private ProgressBar PbarSplash;
        private Label LblLoading;
    }
}
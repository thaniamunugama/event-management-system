namespace Assingment_SDAM.Forms
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            signin_button = new Button();
            username_login = new TextBox();
            password_login = new TextBox();
            participantradio_login = new RadioButton();
            organizerradio_login = new RadioButton();
            adminradio_login = new RadioButton();
            label6 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            panel1 = new Panel();
            panel2 = new Panel();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Franklin Gothic Medium Cond", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(115, 193, 247);
            label1.Location = new Point(195, 100);
            label1.Name = "label1";
            label1.Size = new Size(102, 42);
            label1.TabIndex = 0;
            label1.Text = "LOGIN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Lucida Bright", 10F, FontStyle.Italic);
            label2.Location = new Point(59, 117);
            label2.Name = "label2";
            label2.Size = new Size(0, 23);
            label2.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Lucida Bright", 10F, FontStyle.Italic);
            label3.Location = new Point(59, 179);
            label3.Name = "label3";
            label3.Size = new Size(0, 23);
            label3.TabIndex = 2;
            // 
            // signin_button
            // 
            signin_button.AutoSize = true;
            signin_button.BackColor = Color.FromArgb(78, 124, 206);
            signin_button.FlatStyle = FlatStyle.Flat;
            signin_button.Font = new Font("Cambria", 12F);
            signin_button.ForeColor = Color.White;
            signin_button.Location = new Point(37, 441);
            signin_button.Margin = new Padding(0);
            signin_button.Name = "signin_button";
            signin_button.Size = new Size(425, 52);
            signin_button.TabIndex = 4;
            signin_button.Text = "Sign in";
            signin_button.UseVisualStyleBackColor = false;
            signin_button.Click += signin_button_Click;
            // 
            // username_login
            // 
            username_login.BackColor = Color.Black;
            username_login.BorderStyle = BorderStyle.None;
            username_login.Font = new Font("Cambria", 12F);
            username_login.ForeColor = Color.White;
            username_login.Location = new Point(98, 205);
            username_login.Multiline = true;
            username_login.Name = "username_login";
            username_login.Size = new Size(314, 40);
            username_login.TabIndex = 5;
            username_login.Text = "Username";
            username_login.Click += username_login_Click;
            username_login.TextChanged += username_login_TextChanged;
            // 
            // password_login
            // 
            password_login.BackColor = Color.Black;
            password_login.BorderStyle = BorderStyle.None;
            password_login.Font = new Font("Cambria", 12F);
            password_login.ForeColor = Color.White;
            password_login.Location = new Point(98, 279);
            password_login.Multiline = true;
            password_login.Name = "password_login";
            password_login.Size = new Size(314, 40);
            password_login.TabIndex = 6;
            password_login.Text = "Password";
            password_login.Click += password_login_Click;
            password_login.TextChanged += password_login_TextChanged;
            // 
            // participantradio_login
            // 
            participantradio_login.AutoSize = true;
            participantradio_login.Font = new Font("Cambria", 11F);
            participantradio_login.Location = new Point(98, 352);
            participantradio_login.Name = "participantradio_login";
            participantradio_login.Size = new Size(141, 30);
            participantradio_login.TabIndex = 10;
            participantradio_login.TabStop = true;
            participantradio_login.Text = "Participant";
            participantradio_login.UseVisualStyleBackColor = true;
            // 
            // organizerradio_login
            // 
            organizerradio_login.AutoSize = true;
            organizerradio_login.Font = new Font("Cambria", 11F);
            organizerradio_login.Location = new Point(245, 352);
            organizerradio_login.Name = "organizerradio_login";
            organizerradio_login.Size = new Size(130, 30);
            organizerradio_login.TabIndex = 11;
            organizerradio_login.TabStop = true;
            organizerradio_login.Text = "Organizer";
            organizerradio_login.UseVisualStyleBackColor = true;
            organizerradio_login.CheckedChanged += organizerradio_login_CheckedChanged;
            // 
            // adminradio_login
            // 
            adminradio_login.AutoSize = true;
            adminradio_login.BackColor = Color.Black;
            adminradio_login.Font = new Font("Cambria", 11F);
            adminradio_login.Location = new Point(184, 388);
            adminradio_login.Name = "adminradio_login";
            adminradio_login.Size = new Size(99, 30);
            adminradio_login.TabIndex = 12;
            adminradio_login.TabStop = true;
            adminradio_login.Text = "Admin";
            adminradio_login.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(115, 193, 247);
            label6.Location = new Point(98, 151);
            label6.Name = "label6";
            label6.Size = new Size(307, 24);
            label6.TabIndex = 14;
            label6.Text = "-PLEASE ENTER YOUR CREDENTIALS-";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(197, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(86, 86);
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(37, 205);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(40, 40);
            pictureBox2.TabIndex = 18;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(37, 279);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(40, 40);
            pictureBox3.TabIndex = 19;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(37, 342);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(40, 40);
            pictureBox4.TabIndex = 20;
            pictureBox4.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Location = new Point(98, 243);
            panel1.Name = "panel1";
            panel1.Size = new Size(314, 2);
            panel1.TabIndex = 21;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Location = new Point(98, 317);
            panel2.Name = "panel2";
            panel2.Size = new Size(314, 2);
            panel2.TabIndex = 22;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Cambria", 12F);
            button1.ForeColor = Color.FromArgb(78, 124, 206);
            button1.Location = new Point(37, 548);
            button1.Name = "button1";
            button1.Size = new Size(425, 52);
            button1.TabIndex = 23;
            button1.Text = "Register";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(490, 637);
            Controls.Add(button1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label6);
            Controls.Add(adminradio_login);
            Controls.Add(organizerradio_login);
            Controls.Add(participantradio_login);
            Controls.Add(password_login);
            Controls.Add(username_login);
            Controls.Add(signin_button);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = SystemColors.ControlLight;
            Name = "Login";
            Text = "Login";
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button signin_button;
        private TextBox username_login;
        private TextBox password_login;
        private RadioButton participantradio_login;
        private RadioButton organizerradio_login;
        private RadioButton adminradio_login;
        private Label label6;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Panel panel1;
        private Panel panel2;
        private Button button1;
    }
}
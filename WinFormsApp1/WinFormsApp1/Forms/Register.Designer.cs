namespace Assingment_SDAM.Forms
{
    partial class Register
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Register));
            label1 = new Label();
            username_register = new TextBox();
            email_register = new TextBox();
            password_register = new TextBox();
            participantradio_register = new RadioButton();
            organizerradio_register = new RadioButton();
            adminradio_register = new RadioButton();
            label7 = new Label();
            register_btn = new Button();
            contactnum_register = new TextBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            panel4 = new Panel();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium Cond", 18F);
            label1.ForeColor = Color.FromArgb(115, 193, 247);
            label1.Location = new Point(197, 105);
            label1.Name = "label1";
            label1.Size = new Size(151, 42);
            label1.TabIndex = 0;
            label1.Text = "REGISTER";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // username_register
            // 
            username_register.BackColor = Color.Black;
            username_register.BorderStyle = BorderStyle.None;
            username_register.Font = new Font("Cambria", 12F);
            username_register.ForeColor = Color.White;
            username_register.Location = new Point(139, 195);
            username_register.Multiline = true;
            username_register.Name = "username_register";
            username_register.Size = new Size(314, 40);
            username_register.TabIndex = 5;
            username_register.Text = "Username";
            username_register.Click += username_register_Click;
            username_register.TextChanged += textBox1_TextChanged;
            // 
            // email_register
            // 
            email_register.BackColor = Color.Black;
            email_register.BorderStyle = BorderStyle.None;
            email_register.Font = new Font("Cambria", 12F);
            email_register.ForeColor = Color.White;
            email_register.Location = new Point(139, 262);
            email_register.Multiline = true;
            email_register.Name = "email_register";
            email_register.Size = new Size(314, 40);
            email_register.TabIndex = 6;
            email_register.Text = "Email";
            email_register.Click += email_register_Click;
            // 
            // password_register
            // 
            password_register.BackColor = Color.Black;
            password_register.BorderStyle = BorderStyle.None;
            password_register.Font = new Font("Cambria", 12F);
            password_register.ForeColor = Color.White;
            password_register.Location = new Point(139, 419);
            password_register.Multiline = true;
            password_register.Name = "password_register";
            password_register.Size = new Size(314, 40);
            password_register.TabIndex = 7;
            password_register.Text = "Password";
            password_register.Click += password_register_Click;
            // 
            // participantradio_register
            // 
            participantradio_register.AutoSize = true;
            participantradio_register.Font = new Font("Cambria", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            participantradio_register.Location = new Point(139, 326);
            participantradio_register.Name = "participantradio_register";
            participantradio_register.Size = new Size(141, 30);
            participantradio_register.TabIndex = 8;
            participantradio_register.TabStop = true;
            participantradio_register.Text = "Participant";
            participantradio_register.UseVisualStyleBackColor = true;
            // 
            // organizerradio_register
            // 
            organizerradio_register.AutoSize = true;
            organizerradio_register.Font = new Font("Cambria", 11F);
            organizerradio_register.Location = new Point(299, 326);
            organizerradio_register.Name = "organizerradio_register";
            organizerradio_register.Size = new Size(130, 30);
            organizerradio_register.TabIndex = 9;
            organizerradio_register.TabStop = true;
            organizerradio_register.Text = "Organizer";
            organizerradio_register.UseVisualStyleBackColor = true;
            // 
            // adminradio_register
            // 
            adminradio_register.AutoSize = true;
            adminradio_register.Font = new Font("Cambria", 11F);
            adminradio_register.Location = new Point(226, 362);
            adminradio_register.Name = "adminradio_register";
            adminradio_register.Size = new Size(99, 30);
            adminradio_register.TabIndex = 10;
            adminradio_register.TabStop = true;
            adminradio_register.Text = "Admin";
            adminradio_register.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 10F);
            label7.ForeColor = Color.FromArgb(115, 193, 247);
            label7.Location = new Point(79, 147);
            label7.Name = "label7";
            label7.Size = new Size(385, 24);
            label7.TabIndex = 12;
            label7.Text = "-JUST A FEW QUICK THINGS TO GET STARTED-";
            label7.TextAlign = ContentAlignment.TopCenter;
            // 
            // register_btn
            // 
            register_btn.BackColor = Color.FromArgb(78, 124, 206);
            register_btn.Font = new Font("Cambria", 12F);
            register_btn.ForeColor = Color.White;
            register_btn.Location = new Point(58, 562);
            register_btn.Name = "register_btn";
            register_btn.Size = new Size(425, 52);
            register_btn.TabIndex = 14;
            register_btn.Text = "Register";
            register_btn.UseVisualStyleBackColor = false;
            register_btn.Click += button1_Click;
            // 
            // contactnum_register
            // 
            contactnum_register.BackColor = Color.Black;
            contactnum_register.BorderStyle = BorderStyle.None;
            contactnum_register.Font = new Font("Cambria", 12F);
            contactnum_register.ForeColor = Color.White;
            contactnum_register.Location = new Point(139, 479);
            contactnum_register.MaxLength = 10;
            contactnum_register.Multiline = true;
            contactnum_register.Name = "contactnum_register";
            contactnum_register.Size = new Size(314, 40);
            contactnum_register.TabIndex = 16;
            contactnum_register.Text = "Contact Num";
            contactnum_register.Click += contactnum_register_Click;
            contactnum_register.TextChanged += textBox4_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(70, 195);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(40, 40);
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(226, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(86, 86);
            pictureBox2.TabIndex = 18;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(70, 253);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(40, 40);
            pictureBox3.TabIndex = 19;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(70, 419);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(40, 40);
            pictureBox4.TabIndex = 20;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(70, 316);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(40, 40);
            pictureBox5.TabIndex = 21;
            pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(70, 479);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(40, 40);
            pictureBox6.TabIndex = 22;
            pictureBox6.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Location = new Point(141, 457);
            panel1.Name = "panel1";
            panel1.Size = new Size(314, 2);
            panel1.TabIndex = 23;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Location = new Point(141, 517);
            panel2.Name = "panel2";
            panel2.Size = new Size(314, 2);
            panel2.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Location = new Point(141, 300);
            panel3.Name = "panel3";
            panel3.Size = new Size(314, 2);
            panel3.TabIndex = 1;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Location = new Point(141, 233);
            panel4.Name = "panel4";
            panel4.Size = new Size(314, 2);
            panel4.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.Black;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Cambria", 12F);
            button1.ForeColor = Color.FromArgb(78, 124, 206);
            button1.Location = new Point(58, 674);
            button1.Name = "button1";
            button1.Size = new Size(425, 52);
            button1.TabIndex = 24;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(539, 769);
            Controls.Add(button1);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(contactnum_register);
            Controls.Add(register_btn);
            Controls.Add(label7);
            Controls.Add(adminradio_register);
            Controls.Add(organizerradio_register);
            Controls.Add(participantradio_register);
            Controls.Add(password_register);
            Controls.Add(email_register);
            Controls.Add(username_register);
            Controls.Add(label1);
            ForeColor = Color.White;
            Name = "Register";
            Text = "Register";
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox username_register;
        private TextBox email_register;
        private TextBox password_register;
        private RadioButton participantradio_register;
        private RadioButton organizerradio_register;
        private RadioButton adminradio_register;
        private Label label7;
        private Button register_btn;
        private TextBox contactnum_register;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private Panel panel1;
        private Panel panel3;
        private Panel panel4;
        private Panel panel2;
        private Button button1;
    }
}
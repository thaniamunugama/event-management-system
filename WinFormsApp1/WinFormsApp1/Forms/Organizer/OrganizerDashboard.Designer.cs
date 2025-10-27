namespace Assingment_SDAM.Forms
{
    partial class OrganizerDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrganizerDashboard));
            button2 = new Button();
            button3 = new Button();
            button5 = new Button();
            organizerdatagrid = new DataGridView();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)organizerdatagrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Cambria", 12F);
            button2.ForeColor = Color.FromArgb(78, 124, 206);
            button2.Location = new Point(677, 31);
            button2.Name = "button2";
            button2.Size = new Size(242, 49);
            button2.TabIndex = 1;
            button2.Text = "Create Event";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Cambria", 12F);
            button3.ForeColor = Color.FromArgb(78, 124, 206);
            button3.Location = new Point(103, 31);
            button3.Name = "button3";
            button3.Size = new Size(242, 49);
            button3.TabIndex = 2;
            button3.Text = "Edit Event";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button5
            // 
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Cambria", 12F);
            button5.ForeColor = Color.FromArgb(78, 124, 206);
            button5.Location = new Point(388, 31);
            button5.Name = "button5";
            button5.Size = new Size(242, 49);
            button5.TabIndex = 4;
            button5.Text = "Delete Event";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // organizerdatagrid
            // 
            organizerdatagrid.BackgroundColor = Color.Black;
            organizerdatagrid.BorderStyle = BorderStyle.Fixed3D;
            organizerdatagrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            organizerdatagrid.Location = new Point(13, 201);
            organizerdatagrid.Name = "organizerdatagrid";
            organizerdatagrid.RowHeadersWidth = 62;
            organizerdatagrid.Size = new Size(1017, 245);
            organizerdatagrid.TabIndex = 5;
            organizerdatagrid.CellContentClick += organizerdatagrid_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium Cond", 18F);
            label1.ForeColor = Color.FromArgb(115, 193, 247);
            label1.Location = new Point(248, 129);
            label1.Name = "label1";
            label1.Size = new Size(522, 42);
            label1.TabIndex = 10;
            label1.Text = "Welcome to the Organizer Dashboard!";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(960, 31);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 50);
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(22, 31);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(50, 50);
            pictureBox2.TabIndex = 12;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Location = new Point(12, 96);
            panel1.Name = "panel1";
            panel1.Size = new Size(1018, 2);
            panel1.TabIndex = 13;
            // 
            // OrganizerDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1042, 467);
            Controls.Add(panel1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(organizerdatagrid);
            Controls.Add(button5);
            Controls.Add(button3);
            Controls.Add(button2);
            Name = "OrganizerDashboard";
            Text = "OrganizerDashboard";
            Load += OrganizerDashboard_Load;
            ((System.ComponentModel.ISupportInitialize)organizerdatagrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button2;
        private Button button3;
        private Button button5;
        private DataGridView organizerdatagrid;
        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Panel panel1;
    }
}
namespace Assingment_SDAM.Forms.Admin
{
    partial class userManagement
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
            button2 = new Button();
            Datagrid_Participants = new DataGridView();
            Datagrid_Organizer = new DataGridView();
            button3 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)Datagrid_Participants).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Datagrid_Organizer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Cambria", 12F);
            button2.ForeColor = Color.FromArgb(78, 124, 206);
            button2.Location = new Point(124, 629);
            button2.Margin = new Padding(2);
            button2.Name = "button2";
            button2.Size = new Size(242, 49);
            button2.TabIndex = 1;
            button2.Text = "Delete Participant";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Datagrid_Participants
            // 
            Datagrid_Participants.BackgroundColor = Color.Black;
            Datagrid_Participants.BorderStyle = BorderStyle.Fixed3D;
            Datagrid_Participants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Datagrid_Participants.Location = new Point(51, 200);
            Datagrid_Participants.Margin = new Padding(2);
            Datagrid_Participants.Name = "Datagrid_Participants";
            Datagrid_Participants.RowHeadersWidth = 62;
            Datagrid_Participants.Size = new Size(400, 400);
            Datagrid_Participants.TabIndex = 2;
            Datagrid_Participants.CellContentClick += Datagrid_Participants_CellContentClick;
            // 
            // Datagrid_Organizer
            // 
            Datagrid_Organizer.BackgroundColor = Color.Black;
            Datagrid_Organizer.BorderStyle = BorderStyle.Fixed3D;
            Datagrid_Organizer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Datagrid_Organizer.Location = new Point(649, 200);
            Datagrid_Organizer.Margin = new Padding(2);
            Datagrid_Organizer.Name = "Datagrid_Organizer";
            Datagrid_Organizer.RowHeadersWidth = 62;
            Datagrid_Organizer.Size = new Size(400, 400);
            Datagrid_Organizer.TabIndex = 3;
            Datagrid_Organizer.CellContentClick += Datagrid_Organizer_CellContentClick;
            // 
            // button3
            // 
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Cambria", 12F);
            button3.ForeColor = Color.FromArgb(78, 124, 206);
            button3.Location = new Point(737, 629);
            button3.Margin = new Padding(2);
            button3.Name = "button3";
            button3.Size = new Size(242, 49);
            button3.TabIndex = 4;
            button3.Text = "Delete Organizer";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cambria", 16F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(78, 124, 206);
            label1.Location = new Point(51, 137);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(270, 37);
            label1.TabIndex = 5;
            label1.Text = "Participant Table";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Cambria", 16F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(78, 124, 206);
            label2.Location = new Point(797, 137);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(252, 37);
            label2.TabIndex = 6;
            label2.Text = "Organizer Table";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Franklin Gothic Medium Cond", 18F);
            label3.ForeColor = Color.FromArgb(115, 193, 247);
            label3.Location = new Point(51, 45);
            label3.Name = "label3";
            label3.Size = new Size(315, 42);
            label3.TabIndex = 7;
            label3.Text = "-USER MANAGEMENT-";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.home_button;
            pictureBox1.Location = new Point(999, 37);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 50);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Location = new Point(51, 93);
            panel1.Name = "panel1";
            panel1.Size = new Size(998, 2);
            panel1.TabIndex = 9;
            // 
            // userManagement
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(1106, 700);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(Datagrid_Organizer);
            Controls.Add(Datagrid_Participants);
            Controls.Add(button2);
            Margin = new Padding(2);
            Name = "userManagement";
            Text = "userManagement";
            Load += userManagement_Load;
            ((System.ComponentModel.ISupportInitialize)Datagrid_Participants).EndInit();
            ((System.ComponentModel.ISupportInitialize)Datagrid_Organizer).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button2;
        private DataGridView Datagrid_Participants;
        private DataGridView Datagrid_Organizer;
        private Button button3;
        private Label label1;
        private Label label2;
        private Label label3;
        private PictureBox pictureBox1;
        private Panel panel1;
    }
}
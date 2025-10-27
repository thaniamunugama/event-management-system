namespace Assingment_SDAM.Forms.Admin
{
    partial class ViewDatabase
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
            label1 = new Label();
            Datagrid_Events = new DataGridView();
            Datagrid_participant = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            Datagrid_Organizer = new DataGridView();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)Datagrid_Events).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Datagrid_participant).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Datagrid_Organizer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium Cond", 18F);
            label1.ForeColor = Color.FromArgb(115, 193, 247);
            label1.Location = new Point(26, 27);
            label1.Name = "label1";
            label1.Size = new Size(256, 42);
            label1.TabIndex = 0;
            label1.Text = "-VIEW DATABASE-";
            // 
            // Datagrid_Events
            // 
            Datagrid_Events.BackgroundColor = Color.Black;
            Datagrid_Events.BorderStyle = BorderStyle.Fixed3D;
            Datagrid_Events.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Datagrid_Events.Location = new Point(13, 167);
            Datagrid_Events.Name = "Datagrid_Events";
            Datagrid_Events.RowHeadersWidth = 62;
            Datagrid_Events.Size = new Size(766, 219);
            Datagrid_Events.TabIndex = 1;
            // 
            // Datagrid_participant
            // 
            Datagrid_participant.BackgroundColor = Color.Black;
            Datagrid_participant.BorderStyle = BorderStyle.Fixed3D;
            Datagrid_participant.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Datagrid_participant.Location = new Point(13, 790);
            Datagrid_participant.Name = "Datagrid_participant";
            Datagrid_participant.RowHeadersWidth = 62;
            Datagrid_participant.Size = new Size(766, 219);
            Datagrid_participant.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Cambria", 16F, FontStyle.Bold | FontStyle.Underline);
            label2.ForeColor = Color.FromArgb(78, 124, 206);
            label2.Location = new Point(13, 100);
            label2.Name = "label2";
            label2.Size = new Size(186, 37);
            label2.TabIndex = 3;
            label2.Text = "Event Table";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Cambria", 16F, FontStyle.Bold | FontStyle.Underline);
            label3.ForeColor = Color.FromArgb(78, 124, 206);
            label3.Location = new Point(13, 741);
            label3.Name = "label3";
            label3.Size = new Size(270, 37);
            label3.TabIndex = 4;
            label3.Text = "Participant Table";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Cambria", 16F, FontStyle.Bold | FontStyle.Underline);
            label4.ForeColor = Color.FromArgb(78, 124, 206);
            label4.Location = new Point(12, 415);
            label4.Name = "label4";
            label4.Size = new Size(252, 37);
            label4.TabIndex = 5;
            label4.Text = "Organizer Table";
            // 
            // Datagrid_Organizer
            // 
            Datagrid_Organizer.BackgroundColor = Color.Black;
            Datagrid_Organizer.BorderStyle = BorderStyle.Fixed3D;
            Datagrid_Organizer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Datagrid_Organizer.Location = new Point(12, 474);
            Datagrid_Organizer.Name = "Datagrid_Organizer";
            Datagrid_Organizer.RowHeadersWidth = 62;
            Datagrid_Organizer.Size = new Size(766, 219);
            Datagrid_Organizer.TabIndex = 7;
            Datagrid_Organizer.CellContentClick += dataGridView3_CellContentClick;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.home_button;
            pictureBox1.Location = new Point(710, 19);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 50);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Location = new Point(26, 75);
            panel1.Name = "panel1";
            panel1.Size = new Size(752, 2);
            panel1.TabIndex = 9;
            // 
            // ViewDatabase
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(791, 1050);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Controls.Add(Datagrid_Organizer);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Datagrid_participant);
            Controls.Add(Datagrid_Events);
            Controls.Add(label1);
            Name = "ViewDatabase";
            Text = "ViewDatabase";
            Load += ViewDatabase_Load;
            ((System.ComponentModel.ISupportInitialize)Datagrid_Events).EndInit();
            ((System.ComponentModel.ISupportInitialize)Datagrid_participant).EndInit();
            ((System.ComponentModel.ISupportInitialize)Datagrid_Organizer).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView Datagrid_Events;
        private DataGridView Datagrid_participant;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView Datagrid_Organizer;
        private PictureBox pictureBox1;
        private Panel panel1;
    }
}
namespace Assingment_SDAM.Forms
{
    partial class JoinEvents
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
            button3 = new Button();
            dataGridView1 = new DataGridView();
            joineventbtn = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button3
            // 
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Cambria", 12F);
            button3.ForeColor = Color.FromArgb(78, 124, 206);
            button3.Location = new Point(22, 561);
            button3.Name = "button3";
            button3.Size = new Size(242, 49);
            button3.TabIndex = 2;
            button3.Text = "Exit Event";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ActiveCaptionText;
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(22, 137);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(609, 377);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // joineventbtn
            // 
            joineventbtn.FlatStyle = FlatStyle.Flat;
            joineventbtn.Font = new Font("Cambria", 12F);
            joineventbtn.ForeColor = Color.FromArgb(78, 124, 206);
            joineventbtn.Location = new Point(384, 561);
            joineventbtn.Name = "joineventbtn";
            joineventbtn.Size = new Size(242, 49);
            joineventbtn.TabIndex = 6;
            joineventbtn.Text = "Join Events";
            joineventbtn.UseVisualStyleBackColor = true;
            joineventbtn.Click += joineventbtn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.home_button;
            pictureBox1.Location = new Point(576, 19);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 50);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium Cond", 18F);
            label1.ForeColor = Color.FromArgb(115, 193, 247);
            label1.Location = new Point(22, 27);
            label1.Name = "label1";
            label1.Size = new Size(208, 42);
            label1.TabIndex = 8;
            label1.Text = "-JOIN EVENTS-";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Location = new Point(22, 75);
            panel1.Name = "panel1";
            panel1.Size = new Size(604, 2);
            panel1.TabIndex = 9;
            // 
            // JoinEvents
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(656, 636);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(joineventbtn);
            Controls.Add(dataGridView1);
            Controls.Add(button3);
            Name = "JoinEvents";
            Text = "JoinEvents";
            Load += JoinEvents_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button3;
        private DataGridView dataGridView1;
        private Button joineventbtn;
        private PictureBox pictureBox1;
        private Label label1;
        private Panel panel1;
    }
}
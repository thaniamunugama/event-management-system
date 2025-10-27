namespace Assingment_SDAM.Forms
{
    partial class CreateEvent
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            event_time = new DateTimePicker();
            event_deadline = new DateTimePicker();
            label8 = new Label();
            event_name = new TextBox();
            event_organizer = new TextBox();
            number_participants = new NumericUpDown();
            button1 = new Button();
            eventLocation = new TextBox();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)number_participants).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Franklin Gothic Medium Cond", 18F);
            label1.ForeColor = Color.FromArgb(115, 193, 247);
            label1.Location = new Point(12, 19);
            label1.Name = "label1";
            label1.Size = new Size(234, 42);
            label1.TabIndex = 0;
            label1.Text = "-CREATE EVENT-";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Cambria", 11F);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(86, 140);
            label2.Name = "label2";
            label2.Size = new Size(137, 26);
            label2.TabIndex = 1;
            label2.Text = "Event Name: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Cambria", 11F);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(84, 221);
            label3.Name = "label3";
            label3.Size = new Size(175, 26);
            label3.TabIndex = 2;
            label3.Text = "Event Organizer: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Cambria", 11F);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(84, 305);
            label4.Name = "label4";
            label4.Size = new Size(164, 26);
            label4.TabIndex = 3;
            label4.Text = "Event Location: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Cambria", 11F);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(86, 380);
            label5.Name = "label5";
            label5.Size = new Size(125, 26);
            label5.TabIndex = 4;
            label5.Text = "Event Time:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Cambria", 11F);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(84, 448);
            label6.Name = "label6";
            label6.Size = new Size(166, 26);
            label6.TabIndex = 5;
            label6.Text = "Event Deadline: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Cambria", 11F);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(84, 511);
            label7.Name = "label7";
            label7.Size = new Size(242, 26);
            label7.TabIndex = 6;
            label7.Text = "Number of Participants: ";
            // 
            // event_time
            // 
            event_time.CalendarForeColor = Color.White;
            event_time.CalendarMonthBackground = Color.Black;
            event_time.CalendarTitleBackColor = Color.Black;
            event_time.CalendarTitleForeColor = Color.White;
            event_time.CalendarTrailingForeColor = Color.Black;
            event_time.Location = new Point(265, 375);
            event_time.Name = "event_time";
            event_time.Size = new Size(314, 31);
            event_time.TabIndex = 7;
            // 
            // event_deadline
            // 
            event_deadline.Location = new Point(265, 443);
            event_deadline.Name = "event_deadline";
            event_deadline.Size = new Size(314, 31);
            event_deadline.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(255, 187);
            label8.Name = "label8";
            label8.Size = new Size(0, 25);
            label8.TabIndex = 9;
            // 
            // event_name
            // 
            event_name.BackColor = Color.Black;
            event_name.BorderStyle = BorderStyle.FixedSingle;
            event_name.Font = new Font("Cambria", 12F);
            event_name.ForeColor = Color.White;
            event_name.Location = new Point(265, 126);
            event_name.Multiline = true;
            event_name.Name = "event_name";
            event_name.Size = new Size(314, 40);
            event_name.TabIndex = 10;
            // 
            // event_organizer
            // 
            event_organizer.BackColor = Color.Black;
            event_organizer.BorderStyle = BorderStyle.FixedSingle;
            event_organizer.Font = new Font("Cambria", 12F);
            event_organizer.ForeColor = Color.White;
            event_organizer.Location = new Point(265, 207);
            event_organizer.Multiline = true;
            event_organizer.Name = "event_organizer";
            event_organizer.Size = new Size(314, 40);
            event_organizer.TabIndex = 11;
            // 
            // number_participants
            // 
            number_participants.Location = new Point(348, 511);
            number_participants.Name = "number_participants";
            number_participants.Size = new Size(180, 31);
            number_participants.TabIndex = 13;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Cambria", 12F);
            button1.ForeColor = Color.FromArgb(78, 124, 206);
            button1.Location = new Point(103, 604);
            button1.Name = "button1";
            button1.Size = new Size(425, 52);
            button1.TabIndex = 14;
            button1.Text = "Create Event";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // eventLocation
            // 
            eventLocation.BackColor = Color.Black;
            eventLocation.BorderStyle = BorderStyle.FixedSingle;
            eventLocation.Font = new Font("Cambria", 12F);
            eventLocation.ForeColor = Color.White;
            eventLocation.Location = new Point(265, 291);
            eventLocation.Multiline = true;
            eventLocation.Name = "eventLocation";
            eventLocation.Size = new Size(314, 40);
            eventLocation.TabIndex = 16;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Location = new Point(12, 79);
            panel1.Name = "panel1";
            panel1.Size = new Size(633, 2);
            panel1.TabIndex = 17;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.home_button;
            pictureBox1.Location = new Point(595, 19);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 50);
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // CreateEvent
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(667, 690);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Controls.Add(eventLocation);
            Controls.Add(button1);
            Controls.Add(number_participants);
            Controls.Add(event_organizer);
            Controls.Add(event_name);
            Controls.Add(label8);
            Controls.Add(event_deadline);
            Controls.Add(event_time);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = SystemColors.ButtonFace;
            Name = "CreateEvent";
            Text = "CreateEvent";
            Load += CreateEvent_Load;
            ((System.ComponentModel.ISupportInitialize)number_participants).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private DateTimePicker event_time;
        private DateTimePicker event_deadline;
        private Label label8;
        private TextBox event_name;
        private TextBox event_organizer;
        private NumericUpDown number_participants;
        private Button button1;
        private TextBox eventLocation;
        private Panel panel1;
        private PictureBox pictureBox1;
    }
}
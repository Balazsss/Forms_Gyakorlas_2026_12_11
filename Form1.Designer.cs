namespace WinFormsApp1
{
    partial class Form1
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
            txtActivity = new TextBox();
            nudMinutes = new NumericUpDown();
            btnAdd = new Button();
            btnCheck = new Button();
            btnExit = new Button();
            label1 = new Label();
            lblCount = new Label();
            lblTotal = new Label();
            lstWorkouts = new ListBox();
            label2 = new Label();
            label3 = new Label();
            txtGoal = new TextBox();
            lblResult = new Label();
            ((System.ComponentModel.ISupportInitialize)nudMinutes).BeginInit();
            SuspendLayout();
            // 
            // txtActivity
            // 
            txtActivity.Location = new Point(128, 12);
            txtActivity.Name = "txtActivity";
            txtActivity.PlaceholderText = "pl. futás";
            txtActivity.Size = new Size(234, 27);
            txtActivity.TabIndex = 0;
            // 
            // nudMinutes
            // 
            nudMinutes.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudMinutes.Location = new Point(139, 60);
            nudMinutes.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudMinutes.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudMinutes.Name = "nudMinutes";
            nudMinutes.Size = new Size(134, 27);
            nudMinutes.TabIndex = 1;
            nudMinutes.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(282, 58);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Hozzáadás";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(282, 255);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(139, 29);
            btnCheck.TabIndex = 3;
            btnCheck.Text = "Ellenőrzés";
            btnCheck.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(327, 328);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 29);
            btnExit.TabIndex = 4;
            btnExit.Text = "Kilépés";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 258);
            label1.Name = "label1";
            label1.Size = new Size(106, 20);
            label1.TabIndex = 5;
            label1.Text = "Heti cél (perc):";
            // 
            // lblCount
            // 
            lblCount.Location = new Point(16, 213);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(170, 25);
            lblCount.TabIndex = 6;
            lblCount.Text = "Edzések száma: 0";
            // 
            // lblTotal
            // 
            lblTotal.Location = new Point(265, 213);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(156, 25);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Összesen: 0 perc";
            // 
            // lstWorkouts
            // 
            lstWorkouts.FormattingEnabled = true;
            lstWorkouts.Location = new Point(16, 93);
            lstWorkouts.Name = "lstWorkouts";
            lstWorkouts.Size = new Size(405, 104);
            lstWorkouts.TabIndex = 8;
            // 
            // label2
            // 
            label2.Location = new Point(16, 15);
            label2.Name = "label2";
            label2.Size = new Size(106, 27);
            label2.TabIndex = 9;
            label2.Text = "MozgásForma:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 62);
            label3.Name = "label3";
            label3.Size = new Size(121, 20);
            label3.TabIndex = 10;
            label3.Text = "Időtartam (perc):";
            label3.Click += label3_Click;
            // 
            // txtGoal
            // 
            txtGoal.Location = new Point(139, 255);
            txtGoal.Name = "txtGoal";
            txtGoal.Size = new Size(125, 27);
            txtGoal.TabIndex = 11;
            // 
            // lblResult
            // 
            lblResult.Location = new Point(16, 300);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(405, 25);
            lblResult.TabIndex = 12;
            lblResult.Text = "Még nincs ellenőrizve.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(txtGoal);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lstWorkouts);
            Controls.Add(lblTotal);
            Controls.Add(lblCount);
            Controls.Add(label1);
            Controls.Add(btnExit);
            Controls.Add(btnCheck);
            Controls.Add(btnAdd);
            Controls.Add(nudMinutes);
            Controls.Add(txtActivity);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Edzésnapló";
            ((System.ComponentModel.ISupportInitialize)nudMinutes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtActivity;
        private NumericUpDown nudMinutes;
        private Button btnAdd;
        private Button btnCheck;
        private Button btnExit;
        private Label label1;
        private Label lblCount;
        private Label lblTotal;
        private ListBox lstWorkouts;
        private Label label2;
        private Label label3;
        private TextBox txtGoal;
        private Label lblResult;
    }
}

namespace Pract2._1
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.cBPatrol = new System.Windows.Forms.ComboBox();
            this.cBCard = new System.Windows.Forms.ComboBox();
            this.nudLitre = new System.Windows.Forms.NumericUpDown();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.LebelAntifreeze1 = new System.Windows.Forms.Label();
            this.LebelCoffe1 = new System.Windows.Forms.Label();
            this.LebelHotdog1 = new System.Windows.Forms.Label();
            this.LableSnikers1 = new System.Windows.Forms.Label();
            this.nudAntifreeze = new System.Windows.Forms.NumericUpDown();
            this.nudCoffe = new System.Windows.Forms.NumericUpDown();
            this.nudHotdog = new System.Windows.Forms.NumericUpDown();
            this.nudSnikers = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAccept = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLitre)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAntifreeze)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCoffe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHotdog)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSnikers)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(59, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(281, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Уведіть кількість літрів:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(59, 139);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(188, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Марка бензину:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(59, 220);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(409, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "Оберіть чи маєте дисконтну карту:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(32, 8);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(789, 359);
            this.tabControl1.TabIndex = 3;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.cBPatrol);
            this.tabPage1.Controls.Add(this.cBCard);
            this.tabPage1.Controls.Add(this.nudLitre);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(781, 330);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Вартість бензину";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // cBPatrol
            // 
            this.cBPatrol.FormattingEnabled = true;
            this.cBPatrol.Location = new System.Drawing.Point(587, 146);
            this.cBPatrol.Name = "cBPatrol";
            this.cBPatrol.Size = new System.Drawing.Size(147, 24);
            this.cBPatrol.TabIndex = 5;
            this.cBPatrol.SelectedIndexChanged += new System.EventHandler(this.cBPatrol_SelectedIndexChanged);
            // 
            // cBCard
            // 
            this.cBCard.FormattingEnabled = true;
            this.cBCard.Location = new System.Drawing.Point(587, 227);
            this.cBCard.Name = "cBCard";
            this.cBCard.Size = new System.Drawing.Size(147, 24);
            this.cBCard.TabIndex = 4;
            this.cBCard.SelectedIndexChanged += new System.EventHandler(this.cBCard_SelectedIndexChanged);
            // 
            // nudLitre
            // 
            this.nudLitre.Location = new System.Drawing.Point(587, 65);
            this.nudLitre.Name = "nudLitre";
            this.nudLitre.Size = new System.Drawing.Size(147, 22);
            this.nudLitre.TabIndex = 3;
            this.nudLitre.ValueChanged += new System.EventHandler(this.nudLitre_ValueChanged);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label18);
            this.tabPage2.Controls.Add(this.label17);
            this.tabPage2.Controls.Add(this.label16);
            this.tabPage2.Controls.Add(this.label15);
            this.tabPage2.Controls.Add(this.label14);
            this.tabPage2.Controls.Add(this.label13);
            this.tabPage2.Controls.Add(this.label12);
            this.tabPage2.Controls.Add(this.LebelAntifreeze1);
            this.tabPage2.Controls.Add(this.LebelCoffe1);
            this.tabPage2.Controls.Add(this.LebelHotdog1);
            this.tabPage2.Controls.Add(this.LableSnikers1);
            this.tabPage2.Controls.Add(this.nudAntifreeze);
            this.tabPage2.Controls.Add(this.nudCoffe);
            this.tabPage2.Controls.Add(this.nudHotdog);
            this.tabPage2.Controls.Add(this.nudSnikers);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(781, 330);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Супутні товари";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label14.Location = new System.Drawing.Point(48, 48);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(97, 29);
            this.label14.TabIndex = 14;
            this.label14.Text = "Товари";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label13.Location = new System.Drawing.Point(318, 48);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(114, 29);
            this.label13.TabIndex = 13;
            this.label13.Text = "Кількість";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label12.Location = new System.Drawing.Point(574, 48);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(63, 29);
            this.label12.TabIndex = 12;
            this.label12.Text = "Ціна";
            // 
            // LebelAntifreeze1
            // 
            this.LebelAntifreeze1.AutoSize = true;
            this.LebelAntifreeze1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LebelAntifreeze1.Location = new System.Drawing.Point(574, 219);
            this.LebelAntifreeze1.Name = "LebelAntifreeze1";
            this.LebelAntifreeze1.Size = new System.Drawing.Size(52, 29);
            this.LebelAntifreeze1.TabIndex = 7;
            this.LebelAntifreeze1.Text = "250";
            // 
            // LebelCoffe1
            // 
            this.LebelCoffe1.AutoSize = true;
            this.LebelCoffe1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LebelCoffe1.Location = new System.Drawing.Point(574, 177);
            this.LebelCoffe1.Name = "LebelCoffe1";
            this.LebelCoffe1.Size = new System.Drawing.Size(39, 29);
            this.LebelCoffe1.TabIndex = 11;
            this.LebelCoffe1.Text = "30";
            // 
            // LebelHotdog1
            // 
            this.LebelHotdog1.AutoSize = true;
            this.LebelHotdog1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LebelHotdog1.Location = new System.Drawing.Point(574, 134);
            this.LebelHotdog1.Name = "LebelHotdog1";
            this.LebelHotdog1.Size = new System.Drawing.Size(52, 29);
            this.LebelHotdog1.TabIndex = 10;
            this.LebelHotdog1.Text = "180";
            // 
            // LableSnikers1
            // 
            this.LableSnikers1.AutoSize = true;
            this.LableSnikers1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LableSnikers1.Location = new System.Drawing.Point(575, 92);
            this.LableSnikers1.Name = "LableSnikers1";
            this.LableSnikers1.Size = new System.Drawing.Size(45, 29);
            this.LableSnikers1.TabIndex = 9;
            this.LableSnikers1.Text = "40 ";
            // 
            // nudAntifreeze
            // 
            this.nudAntifreeze.Location = new System.Drawing.Point(323, 226);
            this.nudAntifreeze.Name = "nudAntifreeze";
            this.nudAntifreeze.Size = new System.Drawing.Size(120, 22);
            this.nudAntifreeze.TabIndex = 8;
            this.nudAntifreeze.ValueChanged += new System.EventHandler(this.nudAntifreeze_ValueChanged);
            // 
            // nudCoffe
            // 
            this.nudCoffe.Location = new System.Drawing.Point(323, 185);
            this.nudCoffe.Name = "nudCoffe";
            this.nudCoffe.Size = new System.Drawing.Size(120, 22);
            this.nudCoffe.TabIndex = 7;
            this.nudCoffe.ValueChanged += new System.EventHandler(this.nudCoffe_ValueChanged);
            // 
            // nudHotdog
            // 
            this.nudHotdog.Location = new System.Drawing.Point(323, 141);
            this.nudHotdog.Name = "nudHotdog";
            this.nudHotdog.Size = new System.Drawing.Size(120, 22);
            this.nudHotdog.TabIndex = 6;
            this.nudHotdog.ValueChanged += new System.EventHandler(this.nudHotdog_ValueChanged);
            // 
            // nudSnikers
            // 
            this.nudSnikers.Location = new System.Drawing.Point(323, 99);
            this.nudSnikers.Name = "nudSnikers";
            this.nudSnikers.Size = new System.Drawing.Size(120, 22);
            this.nudSnikers.TabIndex = 5;
            this.nudSnikers.ValueChanged += new System.EventHandler(this.nudSnikers_ValueChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(51, 226);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(129, 29);
            this.label7.TabIndex = 3;
            this.label7.Text = "Антифриз";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(51, 178);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 29);
            this.label6.TabIndex = 2;
            this.label6.Text = "Кава";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(48, 134);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 29);
            this.label5.TabIndex = 1;
            this.label5.Text = "Хот-дог";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(48, 92);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 29);
            this.label4.TabIndex = 0;
            this.label4.Text = "Снікерс";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.btnAccept);
            this.flowLayoutPanel1.Controls.Add(this.btnClear);
            this.flowLayoutPanel1.Controls.Add(this.btnClose);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(100, 405);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(541, 66);
            this.flowLayoutPanel1.TabIndex = 6;
            // 
            // btnAccept
            // 
            this.btnAccept.Location = new System.Drawing.Point(3, 3);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(174, 57);
            this.btnAccept.TabIndex = 0;
            this.btnAccept.Text = "Замовити";
            this.btnAccept.UseVisualStyleBackColor = true;
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(183, 3);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(174, 57);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Відмінити";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(363, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(174, 57);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Закрити";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label15.Location = new System.Drawing.Point(606, 91);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(51, 29);
            this.label15.TabIndex = 15;
            this.label15.Text = "грн";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label16.Location = new System.Drawing.Point(619, 133);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(51, 29);
            this.label16.TabIndex = 16;
            this.label16.Text = "грн";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label17.Location = new System.Drawing.Point(606, 178);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(51, 29);
            this.label17.TabIndex = 17;
            this.label17.Text = "грн";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label18.Location = new System.Drawing.Point(619, 218);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(51, 29);
            this.label18.TabIndex = 18;
            this.label18.Text = "грн";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GrayText;
            this.ClientSize = new System.Drawing.Size(984, 623);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Лаб.2";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLitre)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAntifreeze)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCoffe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHotdog)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSnikers)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.NumericUpDown nudLitre;
        private System.Windows.Forms.ComboBox cBPatrol;
        private System.Windows.Forms.ComboBox cBCard;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.NumericUpDown nudSnikers;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudAntifreeze;
        private System.Windows.Forms.NumericUpDown nudCoffe;
        private System.Windows.Forms.NumericUpDown nudHotdog;
        private System.Windows.Forms.Label LebelAntifreeze1;
        private System.Windows.Forms.Label LebelCoffe1;
        private System.Windows.Forms.Label LebelHotdog1;
        private System.Windows.Forms.Label LableSnikers1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
    }
}


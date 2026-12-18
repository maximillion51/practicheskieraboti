namespace PR_18
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_Date2 = new System.Windows.Forms.TextBox();
            this.textBox_Date1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.textBox_Resualt1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.вычеслитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.программаРасчетыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.очиститьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.справкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оПрограммеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_Close1 = new System.Windows.Forms.Button();
            this.btn_Math1 = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(5, 33);
            this.groupBox1.MaximumSize = new System.Drawing.Size(542, 138);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(542, 138);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Задание:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PR_18.Properties.Resources.Снимок_экрана_2026_12_16_090844;
            this.pictureBox1.Location = new System.Drawing.Point(148, 43);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(237, 56);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(100, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(285, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Расчитать значение выражений при исходных данных:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.textBox_Date2);
            this.groupBox2.Controls.Add(this.textBox_Date1);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(22, 186);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(224, 122);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Исходные данные";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 80);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(19, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "b=";
            // 
            // textBox_Date2
            // 
            this.textBox_Date2.Location = new System.Drawing.Point(32, 73);
            this.textBox_Date2.Name = "textBox_Date2";
            this.textBox_Date2.Size = new System.Drawing.Size(186, 20);
            this.textBox_Date2.TabIndex = 2;
            this.textBox_Date2.MouseHover += new System.EventHandler(this.textBox_Date2_MouseHover);
            // 
            // textBox_Date1
            // 
            this.textBox_Date1.Location = new System.Drawing.Point(32, 40);
            this.textBox_Date1.Name = "textBox_Date1";
            this.textBox_Date1.Size = new System.Drawing.Size(186, 20);
            this.textBox_Date1.TabIndex = 1;
            this.textBox_Date1.MouseHover += new System.EventHandler(this.textBox_Date1_MouseHover);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "x=";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.textBox_Resualt1);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Location = new System.Drawing.Point(293, 186);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(247, 100);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Результат";
            // 
            // textBox_Resualt1
            // 
            this.textBox_Resualt1.Location = new System.Drawing.Point(31, 47);
            this.textBox_Resualt1.Name = "textBox_Resualt1";
            this.textBox_Resualt1.ReadOnly = true;
            this.textBox_Resualt1.Size = new System.Drawing.Size(210, 20);
            this.textBox_Resualt1.TabIndex = 2;
            this.textBox_Resualt1.MouseHover += new System.EventHandler(this.textBox_Resualt1_MouseHover);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(21, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "y= ";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.файлToolStripMenuItem,
            this.справкаToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(552, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.вычеслитьToolStripMenuItem,
            this.toolStripMenuItem1,
            this.очиститьToolStripMenuItem,
            this.выходToolStripMenuItem});
            this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            this.файлToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.файлToolStripMenuItem.Text = "Файл";
            // 
            // вычеслитьToolStripMenuItem
            // 
            this.вычеслитьToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.программаРасчетыToolStripMenuItem});
            this.вычеслитьToolStripMenuItem.Name = "вычеслитьToolStripMenuItem";
            this.вычеслитьToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.вычеслитьToolStripMenuItem.Text = "Вычеслить";
            
            // 
            // программаРасчетыToolStripMenuItem
            // 
            this.программаРасчетыToolStripMenuItem.Name = "программаРасчетыToolStripMenuItem";
            this.программаРасчетыToolStripMenuItem.Size = new System.Drawing.Size(198, 22);
            this.программаРасчетыToolStripMenuItem.Text = "Программа \"Расчеты\"";
            this.программаРасчетыToolStripMenuItem.Click += new System.EventHandler(this.программаРасчетыToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(177, 6);
            // 
            // очиститьToolStripMenuItem
            // 
            this.очиститьToolStripMenuItem.Name = "очиститьToolStripMenuItem";
            this.очиститьToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.очиститьToolStripMenuItem.Text = "Очистить";
            this.очиститьToolStripMenuItem.Click += new System.EventHandler(this.очиститьToolStripMenuItem_Click);
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.выходToolStripMenuItem.Text = "Выход";
            this.выходToolStripMenuItem.Click += new System.EventHandler(this.выходToolStripMenuItem_Click);
            // 
            // справкаToolStripMenuItem
            // 
            this.справкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.оПрограммеToolStripMenuItem});
            this.справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            this.справкаToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.справкаToolStripMenuItem.Text = "Справка";
            // 
            // оПрограммеToolStripMenuItem
            // 
            this.оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            this.оПрограммеToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.оПрограммеToolStripMenuItem.Text = "О Программе";
            this.оПрограммеToolStripMenuItem.Click += new System.EventHandler(this.оПрограммеToolStripMenuItem_Click);
            // 
            // btn_Close1
            // 
            this.btn_Close1.Image = global::PR_18.Properties.Resources.Крестик;
            this.btn_Close1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Close1.Location = new System.Drawing.Point(443, 314);
            this.btn_Close1.Name = "btn_Close1";
            this.btn_Close1.Size = new System.Drawing.Size(97, 28);
            this.btn_Close1.TabIndex = 5;
            this.btn_Close1.Text = "Выход";
            this.btn_Close1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_Close1.UseVisualStyleBackColor = true;
            this.btn_Close1.Click += new System.EventHandler(this.btn_Close1_Click);
            this.btn_Close1.MouseHover += new System.EventHandler(this.btn_Close1_MouseHover);
            // 
            // btn_Math1
            // 
            this.btn_Math1.Image = global::PR_18.Properties.Resources.Галочка;
            this.btn_Math1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Math1.Location = new System.Drawing.Point(134, 314);
            this.btn_Math1.Name = "btn_Math1";
            this.btn_Math1.Size = new System.Drawing.Size(112, 28);
            this.btn_Math1.TabIndex = 4;
            this.btn_Math1.Text = "Вычислить";
            this.btn_Math1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_Math1.UseVisualStyleBackColor = true;
            this.btn_Math1.Click += new System.EventHandler(this.btn_Math1_Click);
            this.btn_Math1.MouseHover += new System.EventHandler(this.btn_Math1_MouseHover);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(552, 354);
            this.Controls.Add(this.btn_Close1);
            this.Controls.Add(this.btn_Math1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MaximumSize = new System.Drawing.Size(609, 431);
            this.Name = "Form1";
            this.Text = "Мое Приложение";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem вычеслитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem программаРасчетыToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem очиститьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem справкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оПрограммеToolStripMenuItem;
        private System.Windows.Forms.Button btn_Math1;
        private System.Windows.Forms.Button btn_Close1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox textBox_Date1;
        private System.Windows.Forms.TextBox textBox_Resualt1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_Date2;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}


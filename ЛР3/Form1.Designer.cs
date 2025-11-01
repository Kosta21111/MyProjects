namespace ЛР3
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
            this.OpenBase = new System.Windows.Forms.Button();
            this.OpenBase2_Click = new System.Windows.Forms.Button();
            this.MaxCaliber = new System.Windows.Forms.Button();
            this.EnterType = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.EnterCountry = new System.Windows.Forms.Button();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.SpeedRange = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.MaxSpeedButton_Click = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // OpenBase
            // 
            this.OpenBase.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.OpenBase.Location = new System.Drawing.Point(12, 12);
            this.OpenBase.Name = "OpenBase";
            this.OpenBase.Size = new System.Drawing.Size(182, 95);
            this.OpenBase.TabIndex = 0;
            this.OpenBase.Text = "Открыть базу 1";
            this.OpenBase.UseVisualStyleBackColor = true;
            this.OpenBase.Click += new System.EventHandler(this.OpenBase_Click);
            // 
            // OpenBase2_Click
            // 
            this.OpenBase2_Click.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.OpenBase2_Click.Location = new System.Drawing.Point(12, 113);
            this.OpenBase2_Click.Name = "OpenBase2_Click";
            this.OpenBase2_Click.Size = new System.Drawing.Size(182, 95);
            this.OpenBase2_Click.TabIndex = 1;
            this.OpenBase2_Click.Text = "Открыть базу 2";
            this.OpenBase2_Click.UseVisualStyleBackColor = true;
            this.OpenBase2_Click.Click += new System.EventHandler(this.OpenBase2_Click_Click);
            // 
            // MaxCaliber
            // 
            this.MaxCaliber.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MaxCaliber.Location = new System.Drawing.Point(241, 12);
            this.MaxCaliber.Name = "MaxCaliber";
            this.MaxCaliber.Size = new System.Drawing.Size(425, 95);
            this.MaxCaliber.TabIndex = 2;
            this.MaxCaliber.Text = "Найти танк с максимальным калибром";
            this.MaxCaliber.UseVisualStyleBackColor = true;
            this.MaxCaliber.Click += new System.EventHandler(this.MaxCaliber_Click);
            // 
            // EnterType
            // 
            this.EnterType.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.EnterType.Location = new System.Drawing.Point(672, 12);
            this.EnterType.Name = "EnterType";
            this.EnterType.Size = new System.Drawing.Size(388, 95);
            this.EnterType.TabIndex = 3;
            this.EnterType.Text = "Вывести машины определённого типа";
            this.EnterType.UseVisualStyleBackColor = true;
            this.EnterType.Click += new System.EventHandler(this.EnterType_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Лёгкий танк",
            "Средний танк",
            "Тяжёлый танк",
            "ПТ-САУ",
            "САУ"});
            this.comboBox1.Location = new System.Drawing.Point(1497, 12);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(242, 46);
            this.comboBox1.TabIndex = 4;
            this.comboBox1.Text = "Лёгкий танк";
            // 
            // EnterCountry
            // 
            this.EnterCountry.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.EnterCountry.Location = new System.Drawing.Point(12, 755);
            this.EnterCountry.Name = "EnterCountry";
            this.EnterCountry.Size = new System.Drawing.Size(282, 177);
            this.EnterCountry.TabIndex = 5;
            this.EnterCountry.Text = "Созданные определённым производителем";
            this.EnterCountry.UseVisualStyleBackColor = true;
            this.EnterCountry.Click += new System.EventHandler(this.EnterCountry_Click);
            // 
            // comboBox2
            // 
            this.comboBox2.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
            "СССР",
            "Германия",
            "США",
            "Великобритания"});
            this.comboBox2.Location = new System.Drawing.Point(12, 679);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(242, 46);
            this.comboBox2.TabIndex = 6;
            this.comboBox2.Text = "СССР";
            // 
            // SpeedRange
            // 
            this.SpeedRange.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SpeedRange.Location = new System.Drawing.Point(300, 755);
            this.SpeedRange.Name = "SpeedRange";
            this.SpeedRange.Size = new System.Drawing.Size(282, 177);
            this.SpeedRange.TabIndex = 7;
            this.SpeedRange.Text = "Выбрать со скоростью";
            this.SpeedRange.UseVisualStyleBackColor = true;
            this.SpeedRange.Click += new System.EventHandler(this.SpeedRange_Click);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox1.Location = new System.Drawing.Point(672, 755);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(133, 45);
            this.textBox1.TabIndex = 8;
            this.textBox1.Text = "30";
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox2.Location = new System.Drawing.Point(672, 806);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(133, 45);
            this.textBox2.TabIndex = 9;
            this.textBox2.Text = "40";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(600, 755);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 39);
            this.label1.TabIndex = 10;
            this.label1.Text = "от";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(600, 812);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 39);
            this.label2.TabIndex = 11;
            this.label2.Text = "до";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(697, 869);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 39);
            this.label3.TabIndex = 12;
            this.label3.Text = "км/ч";
            // 
            // MaxSpeedButton_Click
            // 
            this.MaxSpeedButton_Click.Font = new System.Drawing.Font("Comic Sans MS", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MaxSpeedButton_Click.Location = new System.Drawing.Point(1066, 12);
            this.MaxSpeedButton_Click.Name = "MaxSpeedButton_Click";
            this.MaxSpeedButton_Click.Size = new System.Drawing.Size(425, 95);
            this.MaxSpeedButton_Click.TabIndex = 13;
            this.MaxSpeedButton_Click.Text = "найти танк с максимальной скоростью";
            this.MaxSpeedButton_Click.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.MaxSpeedButton_Click.UseVisualStyleBackColor = true;
            this.MaxSpeedButton_Click.Click += new System.EventHandler(this.MaxSpeedButton_Click_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.MaxSpeedButton_Click);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.SpeedRange);
            this.Controls.Add(this.comboBox2);
            this.Controls.Add(this.EnterCountry);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.EnterType);
            this.Controls.Add(this.MaxCaliber);
            this.Controls.Add(this.OpenBase2_Click);
            this.Controls.Add(this.OpenBase);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button OpenBase;
        private System.Windows.Forms.Button OpenBase2_Click;
        private System.Windows.Forms.Button MaxCaliber;
        private System.Windows.Forms.Button EnterType;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button EnterCountry;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Button SpeedRange;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button MaxSpeedButton_Click;
    }
}


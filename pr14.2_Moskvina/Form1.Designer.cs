namespace pr14._2_Moskvina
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
            this.btnTask3 = new System.Windows.Forms.Button();
            this.btnTask4 = new System.Windows.Forms.Button();
            this.btnTask5 = new System.Windows.Forms.Button();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.listResult = new System.Windows.Forms.ListBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblInput = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnTask3
            // 
            this.btnTask3.Location = new System.Drawing.Point(12, 12);
            this.btnTask3.Name = "btnTask3";
            this.btnTask3.Size = new System.Drawing.Size(150, 30);
            this.btnTask3.TabIndex = 0;
            this.btnTask3.Text = "Очередь 1..n";
            this.btnTask3.UseVisualStyleBackColor = true;
            this.btnTask3.Click += new System.EventHandler(this.btnTask3_Click);
            // 
            // btnTask4
            // 
            this.btnTask4.Location = new System.Drawing.Point(182, 12);
            this.btnTask4.Name = "btnTask4";
            this.btnTask4.Size = new System.Drawing.Size(150, 30);
            this.btnTask4.TabIndex = 1;
            this.btnTask4.Text = "Фильтровать по возрасту";
            this.btnTask4.UseVisualStyleBackColor = true;
            this.btnTask4.Click += new System.EventHandler(this.btnTask4_Click);
            // 
            // btnTask5
            // 
            this.btnTask5.Location = new System.Drawing.Point(348, 12);
            this.btnTask5.Name = "btnTask5";
            this.btnTask5.Size = new System.Drawing.Size(150, 30);
            this.btnTask5.TabIndex = 2;
            this.btnTask5.Text = "Сортировка по возрасту";
            this.btnTask5.UseVisualStyleBackColor = true;
            this.btnTask5.Click += new System.EventHandler(this.btnTask5_Click);
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(53, 56);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(200, 20);
            this.txtInput.TabIndex = 3;
            // 
            // listResult
            // 
            this.listResult.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listResult.FormattingEnabled = true;
            this.listResult.Location = new System.Drawing.Point(0, 141);
            this.listResult.Name = "listResult";
            this.listResult.Size = new System.Drawing.Size(784, 420);
            this.listResult.TabIndex = 4;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnClear);
            this.panel1.Controls.Add(this.lblInput);
            this.panel1.Controls.Add(this.btnTask3);
            this.panel1.Controls.Add(this.btnTask4);
            this.panel1.Controls.Add(this.btnTask5);
            this.panel1.Controls.Add(this.txtInput);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(784, 141);
            this.panel1.TabIndex = 7;
            // 
            // lblInput
            // 
            this.lblInput.AutoSize = true;
            this.lblInput.Location = new System.Drawing.Point(12, 56);
            this.lblInput.Name = "lblInput";
            this.lblInput.Size = new System.Drawing.Size(35, 13);
            this.lblInput.TabIndex = 8;
            this.lblInput.Text = "Ввод:";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(284, 54);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(80, 25);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.listResult);
            this.Name = "Form1";
            this.Text = "Задания 3-5";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnTask3;
        private System.Windows.Forms.Button btnTask4;
        private System.Windows.Forms.Button btnTask5;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.ListBox listResult;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblInput;
    }
}


namespace MessageExchangeApp
{
    partial class MainForm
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
            this.btnOpenSender = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnOpenSender
            // 
            this.btnOpenSender.Location = new System.Drawing.Point(135, 131);
            this.btnOpenSender.Name = "btnOpenSender";
            this.btnOpenSender.Size = new System.Drawing.Size(140, 23);
            this.btnOpenSender.TabIndex = 0;
            this.btnOpenSender.Text = "btnOpenSender";
            this.btnOpenSender.UseVisualStyleBackColor = true;
            this.btnOpenSender.Click += new System.EventHandler(this.btnOpenSender_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(401, 280);
            this.Controls.Add(this.btnOpenSender);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnOpenSender;
    }
}


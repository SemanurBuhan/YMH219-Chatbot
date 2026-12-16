namespace SohbetBotu
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSag = new System.Windows.Forms.Panel();
            this.pnlAna = new System.Windows.Forms.Panel();
            this.pnlKenar = new System.Windows.Forms.Panel();
            this.pnlSag.SuspendLayout();
            this.pnlKenar.SuspendLayout();
            this.SuspendLayout();
            this.pnlSag.BackColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSag.Location = new System.Drawing.Point(260, 0);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Padding = new System.Windows.Forms.Padding(4, 8, 8, 8);
            this.pnlSag.Size = new System.Drawing.Size(980, 760);
            this.pnlSag.TabIndex = 1;
            this.pnlSag.Controls.Add(this.pnlAna);
            this.pnlAna.BackColor = System.Drawing.Color.FromArgb(30, 11, 34);
            this.pnlAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAna.Location = new System.Drawing.Point(4, 8);
            this.pnlAna.Name = "pnlAna";
            this.pnlAna.Size = new System.Drawing.Size(968, 744);
            this.pnlAna.TabIndex = 0;
            this.pnlKenar.BackColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.pnlKenar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlKenar.Location = new System.Drawing.Point(0, 0);
            this.pnlKenar.Name = "pnlKenar";
            this.pnlKenar.Size = new System.Drawing.Size(260, 760);
            this.pnlKenar.TabIndex = 0;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.ClientSize = new System.Drawing.Size(1240, 760);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlKenar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(245, 243, 247);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "divcap";
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            this.pnlKenar.ResumeLayout(false);
            this.pnlKenar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Panel pnlAna;
        private System.Windows.Forms.Panel pnlKenar;
    }
}

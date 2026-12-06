namespace RPG_project.Pages
{
    partial class InventoryPage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelContentInventory = new System.Windows.Forms.Panel();
            this.flowLayoutPanelWeapons = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanelArmors = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelContentInventory.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContentInventory
            // 
            this.panelContentInventory.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panelContentInventory.BackgroundImage = global::RPG_project.Properties.Resources.Background;
            this.panelContentInventory.Controls.Add(this.label3);
            this.panelContentInventory.Controls.Add(this.label2);
            this.panelContentInventory.Controls.Add(this.label1);
            this.panelContentInventory.Controls.Add(this.flowLayoutPanelArmors);
            this.panelContentInventory.Controls.Add(this.flowLayoutPanelWeapons);
            this.panelContentInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContentInventory.Location = new System.Drawing.Point(0, 0);
            this.panelContentInventory.Name = "panelContentInventory";
            this.panelContentInventory.Size = new System.Drawing.Size(1100, 400);
            this.panelContentInventory.TabIndex = 0;
            // 
            // flowLayoutPanelWeapons
            // 
            this.flowLayoutPanelWeapons.AutoScroll = true;
            this.flowLayoutPanelWeapons.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanelWeapons.Location = new System.Drawing.Point(3, 54);
            this.flowLayoutPanelWeapons.Name = "flowLayoutPanelWeapons";
            this.flowLayoutPanelWeapons.Size = new System.Drawing.Size(493, 346);
            this.flowLayoutPanelWeapons.TabIndex = 0;
            this.flowLayoutPanelWeapons.WrapContents = false;
            // 
            // flowLayoutPanelArmors
            // 
            this.flowLayoutPanelArmors.AutoScroll = true;
            this.flowLayoutPanelArmors.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanelArmors.Location = new System.Drawing.Point(617, 54);
            this.flowLayoutPanelArmors.Name = "flowLayoutPanelArmors";
            this.flowLayoutPanelArmors.Size = new System.Drawing.Size(493, 346);
            this.flowLayoutPanelArmors.TabIndex = 1;
            this.flowLayoutPanelArmors.WrapContents = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Ink Free", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(160, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 34);
            this.label1.TabIndex = 2;
            this.label1.Text = "Зброя";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Ink Free", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(799, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 34);
            this.label2.TabIndex = 3;
            this.label2.Text = "Броня";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Ink Free", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label3.Location = new System.Drawing.Point(508, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 34);
            this.label3.TabIndex = 4;
            this.label3.Text = "Інвентар";
            // 
            // InventoryPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelContentInventory);
            this.Name = "InventoryPage";
            this.Size = new System.Drawing.Size(1100, 400);
            this.panelContentInventory.ResumeLayout(false);
            this.panelContentInventory.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelContentInventory;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelArmors;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelWeapons;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

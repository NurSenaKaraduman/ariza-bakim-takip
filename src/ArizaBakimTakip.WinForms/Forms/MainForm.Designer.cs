#nullable enable

namespace ArizaBakimTakip.WinForms.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private DevExpress.XtraEditors.PanelControl baslikPanel = null!;
    private DevExpress.XtraEditors.LabelControl baslikLabel = null!;
    private DevExpress.XtraEditors.LabelControl aciklamaLabel = null!;
    private DevExpress.XtraEditors.SimpleButton yenileButton = null!;
    private DevExpress.XtraEditors.SimpleButton ekleButton = null!;
    private DevExpress.XtraEditors.SimpleButton guncelleButton = null!;
    private DevExpress.XtraEditors.SimpleButton silButton = null!;
    private DevExpress.XtraGrid.GridControl makinelerGrid = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView makinelerView = null!;
    private DevExpress.XtraGrid.Columns.GridColumn idColumn = null!;
    private DevExpress.XtraGrid.Columns.GridColumn kodColumn = null!;
    private DevExpress.XtraGrid.Columns.GridColumn adColumn = null!;
    private DevExpress.XtraGrid.Columns.GridColumn modelColumn = null!;
    private DevExpress.XtraEditors.LabelControl durumLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        baslikPanel = new DevExpress.XtraEditors.PanelControl();
        baslikLabel = new DevExpress.XtraEditors.LabelControl();
        aciklamaLabel = new DevExpress.XtraEditors.LabelControl();
        yenileButton = new DevExpress.XtraEditors.SimpleButton();
        ekleButton = new DevExpress.XtraEditors.SimpleButton();
        guncelleButton = new DevExpress.XtraEditors.SimpleButton();
        silButton = new DevExpress.XtraEditors.SimpleButton();
        makinelerGrid = new DevExpress.XtraGrid.GridControl();
        makinelerView = new DevExpress.XtraGrid.Views.Grid.GridView();
        idColumn = new DevExpress.XtraGrid.Columns.GridColumn();
        kodColumn = new DevExpress.XtraGrid.Columns.GridColumn();
        adColumn = new DevExpress.XtraGrid.Columns.GridColumn();
        modelColumn = new DevExpress.XtraGrid.Columns.GridColumn();
        durumLabel = new DevExpress.XtraEditors.LabelControl();
        ((System.ComponentModel.ISupportInitialize)baslikPanel).BeginInit();
        baslikPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)makinelerGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)makinelerView).BeginInit();
        SuspendLayout();
        //
        // baslikPanel
        //
        baslikPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        baslikPanel.Controls.Add(baslikLabel);
        baslikPanel.Controls.Add(aciklamaLabel);
        baslikPanel.Controls.Add(yenileButton);
        baslikPanel.Controls.Add(ekleButton);
        baslikPanel.Controls.Add(guncelleButton);
        baslikPanel.Controls.Add(silButton);
        baslikPanel.Dock = DockStyle.Top;
        baslikPanel.Location = new Point(0, 0);
        baslikPanel.Name = "baslikPanel";
        baslikPanel.Size = new Size(1040, 112);
        baslikPanel.TabIndex = 0;
        //
        // baslikLabel
        //
        baslikLabel.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        baslikLabel.Appearance.Options.UseFont = true;
        baslikLabel.Location = new Point(22, 20);
        baslikLabel.Name = "baslikLabel";
        baslikLabel.Size = new Size(180, 32);
        baslikLabel.TabIndex = 0;
        baslikLabel.Text = "Makine Listesi";
        //
        // aciklamaLabel
        //
        aciklamaLabel.Location = new Point(24, 66);
        aciklamaLabel.Name = "aciklamaLabel";
        aciklamaLabel.Size = new Size(410, 20);
        aciklamaLabel.TabIndex = 1;
        aciklamaLabel.Text = "Arıza Analizi ve Bakım Takip Sistemi";
        //
        // yenileButton
        //
        yenileButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        yenileButton.Location = new Point(912, 32);
        yenileButton.Name = "yenileButton";
        yenileButton.Size = new Size(104, 40);
        yenileButton.TabIndex = 5;
        yenileButton.Text = "Yenile";
        yenileButton.Click += YenileButton_Click;
        //
        // ekleButton
        //
        ekleButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        ekleButton.Location = new Point(576, 32);
        ekleButton.Name = "ekleButton";
        ekleButton.Size = new Size(104, 40);
        ekleButton.TabIndex = 2;
        ekleButton.Text = "Ekle";
        ekleButton.Click += EkleButton_Click;
        //
        // guncelleButton
        //
        guncelleButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        guncelleButton.Location = new Point(688, 32);
        guncelleButton.Name = "guncelleButton";
        guncelleButton.Size = new Size(104, 40);
        guncelleButton.TabIndex = 3;
        guncelleButton.Text = "Düzenle";
        guncelleButton.Click += GuncelleButton_Click;
        //
        // silButton
        //
        silButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        silButton.Location = new Point(800, 32);
        silButton.Name = "silButton";
        silButton.Size = new Size(104, 40);
        silButton.TabIndex = 4;
        silButton.Text = "Sil";
        silButton.Click += SilButton_Click;
        //
        // makinelerGrid
        //
        makinelerGrid.Dock = DockStyle.Fill;
        makinelerGrid.Location = new Point(0, 112);
        makinelerGrid.MainView = makinelerView;
        makinelerGrid.Name = "makinelerGrid";
        makinelerGrid.Size = new Size(1040, 460);
        makinelerGrid.TabIndex = 1;
        makinelerGrid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { makinelerView });
        //
        // makinelerView
        //
        makinelerView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { idColumn, kodColumn, adColumn, modelColumn });
        makinelerView.GridControl = makinelerGrid;
        makinelerView.Name = "makinelerView";
        makinelerView.OptionsBehavior.Editable = false;
        makinelerView.OptionsView.ShowAutoFilterRow = true;
        makinelerView.OptionsView.ShowGroupPanel = false;
        makinelerView.OptionsView.ShowIndicator = false;
        makinelerView.RowHeight = 32;
        //
        // idColumn
        //
        idColumn.Caption = "No";
        idColumn.FieldName = "Id";
        idColumn.Name = "idColumn";
        idColumn.Visible = true;
        idColumn.VisibleIndex = 0;
        idColumn.Width = 65;
        //
        // kodColumn
        //
        kodColumn.Caption = "Makine kodu";
        kodColumn.FieldName = "Kod";
        kodColumn.Name = "kodColumn";
        kodColumn.Visible = true;
        kodColumn.VisibleIndex = 1;
        kodColumn.Width = 180;
        //
        // adColumn
        //
        adColumn.Caption = "Makine adı";
        adColumn.FieldName = "Ad";
        adColumn.Name = "adColumn";
        adColumn.Visible = true;
        adColumn.VisibleIndex = 2;
        adColumn.Width = 380;
        //
        // modelColumn
        //
        modelColumn.Caption = "Model";
        modelColumn.FieldName = "Model";
        modelColumn.Name = "modelColumn";
        modelColumn.Visible = true;
        modelColumn.VisibleIndex = 3;
        modelColumn.Width = 380;
        //
        // durumLabel
        //
        durumLabel.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        durumLabel.Dock = DockStyle.Bottom;
        durumLabel.Location = new Point(0, 572);
        durumLabel.Name = "durumLabel";
        durumLabel.Padding = new Padding(18, 0, 0, 0);
        durumLabel.Size = new Size(1040, 48);
        durumLabel.TabIndex = 2;
        durumLabel.Text = "Makineler yükleniyor...";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1040, 620);
        Controls.Add(makinelerGrid);
        Controls.Add(durumLabel);
        Controls.Add(baslikPanel);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(900, 520);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Arıza Analizi ve Bakım Takip Sistemi";
        ((System.ComponentModel.ISupportInitialize)baslikPanel).EndInit();
        baslikPanel.ResumeLayout(false);
        baslikPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)makinelerGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)makinelerView).EndInit();
        ResumeLayout(false);
    }
}

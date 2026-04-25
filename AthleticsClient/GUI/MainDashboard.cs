using AthleticsModel.Domain;
using AthleticsModel.Service;
using TrackEventManagerCS.Controller;

namespace TrackEventManagerCS.GUI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.ComponentModel;
public class MainDashboard : Form, IMainDashboardView
{
    private MainDashboardController _controller;
    private DataGridView dgvEvents;
    private DataGridView dgvKids;
    
    private TextBox txtNume;
    private TextBox txtCnp;
    private TextBox txtVarsta;
    private ListBox lstProbe;

    private Button btnRegister;
    private Button btnAddEvent;
    private Button btnRemoveEvent;

    public MainDashboard(IAthleticsServices service)
    {
        _controller=new MainDashboardController(this, service);
        service.SetObserver(_controller);
        InitializeUI();
        WireUpEvents();
        _controller.LoadAllEvents();
    }
    private void InitializeUI()
    {
        this.Text = "Athletics Competition Dashboard";
        this.Size = new Size(1000, 700); 
        this.StartPosition = FormStartPosition.CenterScreen;

        Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 220, Padding = new Padding(15) };
        Panel pnlLeft = new Panel { Dock = DockStyle.Left, Width = 450, Padding = new Padding(15) };
        Panel pnlCenter = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 15, 15, 15) };

        this.Controls.Add(pnlCenter);
        this.Controls.Add(pnlLeft);
        this.Controls.Add(pnlBottom);

        Label lblEventsTitle = new Label { Text = "1. Selectati Proba (Track Events)", Font = new Font(this.Font, FontStyle.Bold), Dock = DockStyle.Top, Height = 30 };
        dgvEvents = CreateStandardGrid();
        
        pnlLeft.Controls.Add(dgvEvents);
        pnlLeft.Controls.Add(lblEventsTitle);

        Label lblKidsTitle = new Label { Text = "2. Copii Inscrisi (Participants)", Font = new Font(this.Font, FontStyle.Bold), Dock = DockStyle.Top, Height = 30 };
        dgvKids = CreateStandardGrid();
        
        pnlCenter.Controls.Add(dgvKids);
        pnlCenter.Controls.Add(lblKidsTitle);

        pnlBottom.Controls.Add(new Label { Text = "Nume:", Location = new Point(20, 23), AutoSize = true });
        txtNume = new TextBox { Location = new Point(85, 20), Width = 150 };
        pnlBottom.Controls.Add(txtNume);

        pnlBottom.Controls.Add(new Label { Text = "CNP:", Location = new Point(20, 53), AutoSize = true });
        txtCnp = new TextBox { Location = new Point(85, 50), Width = 150 };
        pnlBottom.Controls.Add(txtCnp);

        pnlBottom.Controls.Add(new Label { Text = "Varsta:", Location = new Point(20, 83), AutoSize = true });
        txtVarsta = new TextBox { Location = new Point(85, 80), Width = 150 };
        pnlBottom.Controls.Add(txtVarsta);

        pnlBottom.Controls.Add(new Label { Text = "Alegeti Probe:", Location = new Point(270, 23), AutoSize = true });
        lstProbe = new ListBox 
        { 
            Location = new Point(420, 20), 
            Width = 200, 
            Height = 85, 
            SelectionMode = SelectionMode.MultiExtended 
        };
        lstProbe.Items.AddRange(new string[] { "50m Alergare", "100m Alergare", "1000m Alergare", "1500m Alergare" });
        pnlBottom.Controls.Add(lstProbe);

        FlowLayoutPanel flpButtons = new FlowLayoutPanel 
        {
            Location = new Point(20, 140),
            Width = 900,
            Height = 50,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight
        };

        btnRegister = new Button { Text = "Inscriere Noua (Copil Nou)", AutoSize = true, Height = 35, Margin = new Padding(0, 0, 15, 0) };
        btnAddEvent = new Button { Text = "Adauga Proba (Copil Existent)", AutoSize = true, Height = 35, Margin = new Padding(0, 0, 15, 0) };
        btnRemoveEvent = new Button { Text = "Sterge Proba (Copil Existent)", AutoSize = true, Height = 35 };

        flpButtons.Controls.Add(btnRegister);
        flpButtons.Controls.Add(btnAddEvent);
        flpButtons.Controls.Add(btnRemoveEvent);

        pnlBottom.Controls.Add(flpButtons);
    }

    private DataGridView CreateStandardGrid()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            ReadOnly = true,
            AllowUserToAddRows = false,
            RowHeadersVisible = false,
            BackgroundColor = Color.White
        };
    }

    public void InvokeOnUI(Action action)
    {
        if (this.InvokeRequired)
        {
            this.BeginInvoke(action);
        }
        else action();
    }

    private void WireUpEvents()
    {
        dgvEvents.SelectionChanged += DgvEvents_SelectionChanged;
        dgvKids.SelectionChanged += DgvKids_SelectionChanged;
        btnRegister.Click += BtnRegister_Click;
        btnAddEvent.Click += BtnAddEvent_Click;
        btnRemoveEvent.Click += BtnRemoveEvent_Click;
    }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Nume { get => txtNume.Text; set => txtNume.Text = value; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Cnp { get => txtCnp.Text; set => txtCnp.Text = value; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Varsta { get => txtVarsta.Text; set => txtVarsta.Text = value; }
    
    public List<string> SelectedProbe 
    {
        get 
        {
            var list = new List<string>();
            foreach (var item in lstProbe.SelectedItems) list.Add(item.ToString());
            return list;
        }
    }

    public EventTableRow SelectedEvent => dgvEvents.SelectedRows.Count > 0 ? (EventTableRow)dgvEvents.SelectedRows[0].DataBoundItem : null;
    public ParticipantTableRow SelectedParticipant => dgvKids.SelectedRows.Count > 0 ? (ParticipantTableRow)dgvKids.SelectedRows[0].DataBoundItem : null;

    public void SetEventsDataSource(List<EventTableRow> events)
    {
        dgvEvents.DataSource = events;
        if (dgvEvents.Columns["OriginalEvent"] != null) dgvEvents.Columns["OriginalEvent"].Visible = false;
        dgvEvents.ClearSelection();
    }

    public void SetParticipantsDataSource(List<ParticipantTableRow> participants)
    {
        dgvKids.DataSource = participants;
        if (dgvKids.Columns["CNP"] != null) dgvKids.Columns["CNP"].Visible = false;
        dgvKids.ClearSelection();
    }

    public void ShowMessage(string message, string title) => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
    public void ShowError(string message, string title) => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    
    public void ClearInputs()
    {
        txtNume.Clear();
        txtCnp.Clear();
        txtVarsta.Clear();
        lstProbe.ClearSelected(); 
    }
    private void DgvEvents_SelectionChanged(object sender, EventArgs e) => _controller.EventSelected();
    private void DgvKids_SelectionChanged(object sender, EventArgs e) => _controller.ParticipantSelected();
    private void BtnRegister_Click(object sender, EventArgs e) => _controller.RegisterNewParticipant();
    private void BtnAddEvent_Click(object sender, EventArgs e) => _controller.AddEventToParticipant();
    private void BtnRemoveEvent_Click(object sender, EventArgs e) => _controller.RemoveEventFromParticipant();
}

public class EventTableRow
{
    public string NumeProba { get; set; }
    public int VarstaMin { get; set; }
    public int VarstaMax { get; set; }
    public int NumarDeInscrieri { get; set; }
    public TrackEvent OriginalEvent { get; set; } 
}

public class ParticipantTableRow
{
    public string NumeCopil { get; set; }
    public int Varsta { get; set; }
    public int NrProbe { get; set; }
    public string CNP { get; set; }
}
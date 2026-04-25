using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
namespace Hospital_System
{
    public class MainForm : Form
    {
        // ── backend ──────────────────────────────────────────
        private Hospital neurai;

        // ── layout panels ────────────────────────────────────
        private Panel sideNav;
        private Panel contentArea;

        // ── colours ──────────────────────────────────────────
        static readonly Color NavBg      = Color.FromArgb(10, 25, 47);
        static readonly Color NavActive  = Color.FromArgb(0, 188, 212);
        static readonly Color PageBg     = Color.FromArgb(236, 240, 245);
        static readonly Color CardBg     = Color.White;
        static readonly Color AccentBlue = Color.FromArgb(21, 101, 192);
        static readonly Color AccentGrn  = Color.FromArgb(27, 152, 79);
        static readonly Color AccentRed  = Color.FromArgb(198, 40, 40);
        static readonly Color AccentOrg  = Color.FromArgb(230, 126, 34);
        static readonly Color TextDark   = Color.FromArgb(20, 30, 48);
        static readonly Color TextGrey   = Color.FromArgb(96, 108, 129);

        // ── fonts ────────────────────────────────────────────
        static readonly Font FTitle  = new Font("Segoe UI", 20, FontStyle.Bold);
        static readonly Font FSub    = new Font("Segoe UI", 10, FontStyle.Regular);
        static readonly Font FBold   = new Font("Segoe UI", 9,  FontStyle.Bold);
        static readonly Font FNorm   = new Font("Segoe UI", 9,  FontStyle.Regular);
        static readonly Font FNav    = new Font("Segoe UI", 10, FontStyle.Regular);
        static readonly Font FNavBig = new Font("Segoe UI", 10, FontStyle.Bold);
        static readonly Font FMono   = new Font("Consolas",  9, FontStyle.Regular);

        private Button activeNavBtn;
        private List<string> ambulanceStatus = new List<string>();

        // ─────────────────────────────────────────────────────
        public MainForm()
        {
            // init backend exactly like your Program.cs
            HospitalData.ExtractEmployees();
            HospitalData.ExtractDoctors();
            HospitalData.ExtractNurses();
            HospitalData.ExtractPharmacists();
            HospitalData.ExtractSecurity();

            neurai = new Hospital("NeurAi Medical Center");
            Doctor.HireInitialDoctors(neurai);

            foreach (var doc in Doctor.doctors)
            {
                var dept = neurai.ActiveDepartments
                    .FirstOrDefault(d => d.DeptName.Equals(doc.Department, StringComparison.OrdinalIgnoreCase));
                if (dept != null && !dept.Doctors.Any(d => d.MedicalLicenseNumber == doc.MedicalLicenseNumber))
                    dept.Doctors.Add(doc);
            }

            BuildShell();
            NavigateTo("Dashboard");
        }

        // ═════════════════════════════════════════════════════
        //  SHELL
        // ═════════════════════════════════════════════════════
       void BuildShell()
{
    Text = "NeurAi Medical Center — Hospital Management System";
    Size = new Size(1350, 860);
    MinimumSize = new Size(1100, 700);
    StartPosition = FormStartPosition.CenterScreen;
    BackColor = PageBg;

    // IMPORTANT: clear controls first (prevents layering bugs)
    Controls.Clear();

    // ── Sidebar FIRST ──
    sideNav = new Panel
    {
        Dock = DockStyle.Left,
        Width = 230,
        BackColor = NavBg
    };
    Controls.Add(sideNav);

    // logo
    var logo = new Panel
    {
        Dock = DockStyle.Top,
        Height = 78,
        BackColor = NavBg
    };
    logo.Controls.Add(new Label
    {
        Text = "🏥  NeurAi",
        Font = new Font("Segoe UI", 15, FontStyle.Bold),
        ForeColor = NavActive,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleCenter
    });
    sideNav.Controls.Add(logo);

    // nav items
    var items = new (string, string)[]
    {
        ("📊", "Dashboard"),
        ("🏢", "Hospital Overview"),
        ("👨‍⚕️", "Doctors"),
        ("🧑‍🤝‍🧑", "Patients"),
        ("💊", "Pharmacy"),
        ("🏦", "Billing"),
        ("🚑", "Ambulance"),
        ("🔒", "Security"),
        ("👥", "Staff"),
    };

    int top = 82;
    foreach (var item in items)
    {
        var btn = NavBtn(item.Item1 + "   " + item.Item2, item.Item2);
        btn.Top = top;
        sideNav.Controls.Add(btn);
        top += 50;
    }

    // Save & Exit
    var saveExit = new Button
    {
        Text = "💾  Save & Exit",
        Size = new Size(230, 46),
        FlatStyle = FlatStyle.Flat,
        Font = FNav,
        ForeColor = Color.FromArgb(180, 180, 200),
        BackColor = Color.FromArgb(20, 35, 60),
        Anchor = AnchorStyles.Bottom | AnchorStyles.Left
    };
    saveExit.FlatAppearance.BorderSize = 0;
    saveExit.Click += (s, e) => SaveAndExit();
    sideNav.Controls.Add(saveExit);

    sideNav.Resize += (s, e) =>
    {
        saveExit.Location = new Point(0, sideNav.Height - 50);
    };

            // ── Content area SECOND ──
            contentArea = new Panel
            {
                BackColor = PageBg,
                Location = new Point(230, 0), // 👈 force it to start AFTER sidebar
                Size = new Size(ClientSize.Width - 230, ClientSize.Height),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Padding = new Padding(24, 20, 24, 10)
            };
            this.Resize += (s, e) =>
            {
                contentArea.Location = new Point(230, 0);
                contentArea.Size = new Size(ClientSize.Width - 230, ClientSize.Height);
            };

            Controls.Add(contentArea);  
            Controls.Add(contentArea);

    // 🔥 CRITICAL FIX: enforce correct layout order
    Controls.SetChildIndex(sideNav, 0);
    Controls.SetChildIndex(contentArea, 1);
}

        Button NavBtn(string text, string pageKey)
        {
            var b = new Button
            {
                Text = text, Size = new Size(230, 48),
                FlatStyle = FlatStyle.Flat, Font = FNav,
                ForeColor = Color.FromArgb(180, 200, 220),
                BackColor = NavBg, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(18, 0, 0, 0), Tag = pageKey
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 40, 70);
            b.Click += NavBtn_Click;
            return b;
        }

        void SetActive(Button btn)
        {
            if (activeNavBtn != null) { activeNavBtn.BackColor = NavBg; activeNavBtn.ForeColor = Color.FromArgb(180, 200, 220); activeNavBtn.Font = FNav; }
            activeNavBtn = btn;
            btn.BackColor = Color.FromArgb(0, 60, 90);
            btn.ForeColor = NavActive;
            btn.Font = FNavBig;
        }

        void NavBtn_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            SetActive(btn);
            NavigateTo(btn.Tag?.ToString() ?? "Dashboard");
        }

        void NavigateTo(string key)
        {
            // also set the matching nav button active when called programmatically
            foreach (Control c in sideNav.Controls)
                if (c is Button b && b.Tag?.ToString() == key) { SetActive(b); break; }

            Panel page;
            if      (key == "Dashboard")         page = PageDashboard();
            else if (key == "Hospital Overview") page = PageHospitalOverview();
            else if (key == "Doctors")           page = PageDoctors();
            else if (key == "Patients")          page = PagePatients();
            else if (key == "Pharmacy")          page = PagePharmacy();
            else if (key == "Billing")           page = PageBilling();
            else if (key == "Ambulance")         page = PageAmbulance();
            else if (key == "Emergency")         page = PageEmergency();
            else if (key == "Inventory")         page = PageInventory();
            else if (key == "Security")          page = PageSecurity();
            else if (key == "Staff")             page = PageStaff();
            else                                 page = PageDashboard();

            contentArea.Controls.Clear();
            page.Dock = DockStyle.Fill;
            contentArea.Controls.Add(page);
        }

        // ═════════════════════════════════════════════════════
        //  HELPERS
        // ═════════════════════════════════════════════════════
        Panel ScrollPage(string title, string sub = "")
        {
            var page = new Panel
            {
                BackColor = PageBg,
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 0, 0, 0) // 👈 THIS is the fix
            };

            var hdr = new Panel
            {
                Height = 68,
                Dock = DockStyle.Top,
                BackColor = PageBg
            };

            hdr.Controls.Add(new Label
            {
                Text = title,
                Font = FTitle,
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(0, 4)
            });

            if (!string.IsNullOrEmpty(sub))
            {
                hdr.Controls.Add(new Label
                {
                    Text = sub,
                    Font = FSub,
                    ForeColor = TextGrey,
                    AutoSize = true,
                    Location = new Point(2, 42)
                });
            }

            page.Controls.Add(hdr);

            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = PageBg,
                Padding = new Padding(10) 
            };

            page.Controls.Add(scroll);
            page.Tag = scroll;

            return page;
        }
        Panel GetScroll(Panel page) => (Panel)page.Tag;

        Panel Card(int x, int y, int w, int h, string title = "")
        {
            var c = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = CardBg };
            c.Paint += (s, e) =>
            {
                Pen p = new Pen(Color.FromArgb(18, 0, 0, 0));
                e.Graphics.DrawRectangle(p, 0, 0, c.Width - 1, c.Height - 1);
                p.Dispose();
            };
            if (!string.IsNullOrEmpty(title))
                c.Controls.Add(Lbl(title, FBold, TextGrey, 14, 10));
            return c;
        }

        Label Lbl(string text, Font f, Color col, int x, int y, int w = 0)
        {
            var l = new Label { Text = text, Font = f, ForeColor = col, AutoSize = w == 0, Location = new Point(x, y) };
            if (w > 0) l.Width = w;
            return l;
        }

        Button Btn(string text, Color bg, int x, int y, int w = 130, int h = 34)
        {
            var b = new Button
            {
                Text = text, Size = new Size(w, h), Location = new Point(x, y),
                FlatStyle = FlatStyle.Flat, BackColor = bg,
                ForeColor = Color.White, Font = FBold, Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(bg, 0.08f);
            return b;
        }

        TextBox TB(int x, int y, int w = 190, string ph = "")
        {
            var t = new TextBox { Location = new Point(x, y), Size = new Size(w, 26), Font = FNorm, BorderStyle = BorderStyle.FixedSingle };
            if (!string.IsNullOrEmpty(ph))
            {
                t.Text = ph; t.ForeColor = TextGrey;
                t.GotFocus  += (s, e) => { if (t.Text == ph) { t.Text = ""; t.ForeColor = TextDark; } };
                t.LostFocus += (s, e) => { if (t.Text == "") { t.Text = ph; t.ForeColor = TextGrey; } };
            }
            return t;
        }

        ComboBox CB(int x, int y, int w, string[] items)
        {
            var c = new ComboBox { Location = new Point(x, y), Size = new Size(w, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = FNorm };
            c.Items.AddRange(items);
            if (items.Length > 0) c.SelectedIndex = 0;
            return c;
        }

        DataGridView Grid(int x, int y, int w, int h)
        {
            var g = new DataGridView
            {
                Location = new Point(x, y), Size = new Size(w, h),
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = CardBg, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(220, 225, 235),
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = FNorm, ColumnHeadersHeight = 36, EnableHeadersVisualStyles = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor  = NavBg;
            g.ColumnHeadersDefaultCellStyle.ForeColor  = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font       = FBold;
            g.DefaultCellStyle.BackColor               = CardBg;
            g.DefaultCellStyle.ForeColor               = TextDark;
            g.DefaultCellStyle.SelectionBackColor      = Color.FromArgb(207, 235, 252);
            g.DefaultCellStyle.SelectionForeColor      = TextDark;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 252);
            g.RowTemplate.Height = 32;
            return g;
        }

        Panel StatCard(string icon, string label, string val, Color accent, int x, int y)
        {
            var c = new Panel { Location = new Point(x, y), Size = new Size(210, 100), BackColor = CardBg };
            c.Paint += (s, e) =>
            {
                SolidBrush brush = new SolidBrush(Color.FromArgb(22, accent));
                e.Graphics.FillRectangle(brush, 0, 0, 6, c.Height);
                brush.Dispose();
                Pen pen = new Pen(Color.FromArgb(14, 0, 0, 0));
                e.Graphics.DrawRectangle(pen, 0, 0, c.Width - 1, c.Height - 1);
                pen.Dispose();
            };
            c.Controls.Add(Lbl(icon, new Font("Segoe UI", 24), accent, 10, 12));
            c.Controls.Add(Lbl(val, new Font("Segoe UI", 20, FontStyle.Bold), TextDark, 56, 10));
            c.Controls.Add(Lbl(label, FNorm, TextGrey, 57, 52));
            return c;
        }

        // ═════════════════════════════════════════════════════
        //  PAGE: DASHBOARD
        // ═════════════════════════════════════════════════════
        Panel PageDashboard()
        {
            var page = ScrollPage("Dashboard", "Welcome to NeurAi Medical Center");
            var s = GetScroll(page);

            int docs    = neurai.ActiveDepartments.Sum(d => d.Doctors.Count);
            int rooms   = neurai.ActiveDepartments.Sum(d => d.Rooms.Count);
            int emps    = Employee.employees.Count;
            int ambs    = neurai.CampusFacilities.AmbulanceCount;
            bool locked = neurai.CampusSecurity.IsLockdownActive;

            s.Controls.Add(StatCard("👨‍⚕️", "Doctors",    docs.ToString(),  AccentBlue, 0,   0));
            s.Controls.Add(StatCard("🛏",  "Rooms",      rooms.ToString(), AccentGrn,  218, 0));
            s.Controls.Add(StatCard("👥",  "Employees",  emps.ToString(),  AccentOrg,  436, 0));
            s.Controls.Add(StatCard("🚑",  "Ambulances", ambs.ToString(),  Color.OrangeRed, 654, 0));
            s.Controls.Add(StatCard("🔒",  "Security",   locked ? "LOCKDOWN" : "SECURE",
                                    locked ? AccentRed : AccentGrn, 872, 0));

            // Department grid
            var dcard = Card(0, 114, 700, 320, "Departments Overview");
            var dg = Grid(14, 34, 672, 275);
            dg.Columns.Add("dept", "Department");
            dg.Columns.Add("docs", "Doctors");
            dg.Columns.Add("rooms","Rooms");
            foreach (var d in neurai.ActiveDepartments)
                dg.Rows.Add(d.DeptName, d.Doctors.Count, d.Rooms.Count);
            dcard.Controls.Add(dg);
            s.Controls.Add(dcard);

            // Facilities card
            var fcard = Card(718, 114, 360, 320, "Campus Facilities");
            int fy = 38;
            void FRow(string lbl, string v, Color col) {
                fcard.Controls.Add(Lbl(lbl, FBold, TextGrey, 14, fy));
                fcard.Controls.Add(Lbl(v,  FBold, col, 190, fy));
                fy += 38;
            }
            FRow("Ambulances",    ambs.ToString() + " on standby",                         AccentBlue);
            FRow("Blood Bank",    neurai.CampusFacilities.BloodBankCapacity + " units",    AccentRed);
            FRow("Garden",        neurai.CampusFacilities.HasGarden ? "Available" : "No", AccentGrn);
            FRow("Pharmacy Depts",neurai.CampusFacilities.HospitalPharmacy.categories.Count.ToString(), AccentOrg);
            FRow("Floors",        "5 active floors",                                        TextGrey);
            FRow("Security",      locked ? "🔴 LOCKDOWN" : "🟢 SECURE",                   locked ? AccentRed : AccentGrn);
            s.Controls.Add(fcard);

            // Quick-launch buttons
            var qcard = Card(0, 448, 1080, 80, "Quick Actions");
            int qx = 14;
            void QBtn(string txt, Color col, string nav) {
                var b = Btn(txt, col, qx, 28, 160, 36);
                b.Click += (s2, e2) => NavigateTo(nav);
                qcard.Controls.Add(b);
                qx += 170;
            }
            QBtn("View Doctors",   AccentBlue, "Doctors");
            QBtn("View Pharmacy",  AccentGrn,  "Pharmacy");
            QBtn("Security Panel", AccentRed,  "Security");
            QBtn("Billing",        AccentOrg,  "Billing");
            QBtn("Staff Roster",   Color.FromArgb(90, 90, 160), "Staff");
            s.Controls.Add(qcard);

            return page;
        }

        // ═════════════════════════════════════════════════════
        //  PAGE: HOSPITAL OVERVIEW  (mirrors option 0 + floors 1-5)
        // ═════════════════════════════════════════════════════
        Panel PageHospitalOverview()
        {
            var page = ScrollPage("Hospital Overview", "All departments, floors and external facilities");
            var s = GetScroll(page);

            // Floor selector
            var floorCard = Card(0, 0, 1080, 80, "Browse by Floor");
            int fx = 14;
            for (int f = 1; f <= 5; f++)
            {
                int fn = f;
                var fb = Btn($"Floor {f}", AccentBlue, fx, 26, 110, 36);
                fb.Click += (s2, e2) =>
                {
                    string info = $"=== Floor {fn} ===\n";
                    info += $"Description: {neurai.Floors[fn - 1].Description}\n";
                    info += $"Elevator: {(neurai.Floors[fn - 1].hasElevatorAccess ? "Yes" : "No")}\n\n";
                    info += "Departments on this floor:\n";
                    bool found = false;
                    foreach (var dept in neurai.ActiveDepartments)
                        foreach (var room in dept.Rooms)
                            if (room.FloorNumber == fn) { info += $"  - {dept.DeptName}\n"; found = true; break; }
                    if (!found) info += "  No active departments.\n";
                    MessageBox.Show(info, $"Floor {fn} Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                };
                floorCard.Controls.Add(fb);
                fx += 118;
            }
            s.Controls.Add(floorCard);

            // All departments table
            var dcard = Card(0, 94, 1080, 420, "All Departments");
            var dg = Grid(14, 34, 1052, 374);
            dg.Columns.Add("dept",  "Department");
            dg.Columns.Add("docs",  "Doctors");
            dg.Columns.Add("rooms", "Rooms");
            dg.Columns.Add("floor", "Primary Floor");
            foreach (var d in neurai.ActiveDepartments)
            {
                int pf = d.Rooms.Count > 0 ? d.Rooms[0].FloorNumber : 0;
                dg.Rows.Add(d.DeptName, d.Doctors.Count, d.Rooms.Count, pf > 0 ? $"Floor {pf}" : "—");
            }
            dcard.Controls.Add(dg);
            s.Controls.Add(dcard);

            // External facilities
            var ecard = Card(0, 528, 1080, 130, "External Facilities");
            ecard.Controls.Add(Lbl($"🌿 Garden: {(neurai.CampusFacilities.HasGarden ? "Available" : "N/A")}",   FBold, AccentGrn,  14, 36));
            ecard.Controls.Add(Lbl($"🚑 Ambulances: {neurai.CampusFacilities.AmbulanceCount} on standby",       FBold, AccentBlue, 14, 64));
            ecard.Controls.Add(Lbl($"🩸 Blood Bank: {neurai.CampusFacilities.BloodBankCapacity} units",         FBold, AccentRed,  14, 92));
            ecard.Controls.Add(Lbl($"💊 Pharmacy Categories: {neurai.CampusFacilities.HospitalPharmacy.categories.Count}", FBold, AccentOrg, 380, 36));
            s.Controls.Add(ecard);

            return page;
        }

        // ═════════════════════════════════════════════════════
        //  PAGE: DOCTORS  
        // ═════════════════════════════════════════════════════
        Panel PageDoctors()
        {
            var page = ScrollPage("Doctor Management", "View, hire and assign doctors");
            var s = GetScroll(page);

            // ───────────── GRID ─────────────
            var gcard = Card(0, 0, 1080, 380, "All Doctors");
            var dg = Grid(14, 34, 1052, 334);

            dg.Columns.Add("name", "Name");
            dg.Columns.Add("rank", "Rank");
            dg.Columns.Add("dept", "Department");
            dg.Columns.Add("room", "Room");
            dg.Columns.Add("fee", "Consult Fee");
            dg.Columns.Add("blood", "Blood");
            dg.Columns.Add("exp", "Exp (yrs)");

            void RefreshGrid()
            {
                dg.Rows.Clear();
                foreach (var dept in neurai.ActiveDepartments)
                {
                    foreach (var doc in dept.Doctors)
                    {
                        dg.Rows.Add(
                            doc.Name,
                            doc.Rank,
                            doc.Department,
                           string.IsNullOrEmpty(doc.AssignedRoom)
                                ? "—"
                               : doc.AssignedRoom.StartsWith("Room")
                                  ? doc.AssignedRoom
                                 : $"Room {doc.AssignedRoom}",
                            $"{doc.ConsultationFee:C}",
                            doc.BloodType,
                            doc.ExperienceYears
                        );
                    }
                }
            }

            RefreshGrid();
            gcard.Controls.Add(dg);
            s.Controls.Add(gcard);

            // ───────────── HIRE DOCTOR ─────────────
            var hcard = Card(0, 394, 700, 310, "➕ Hire New Doctor");

            int lx = 14, ly = 34, gap = 38;

            hcard.Controls.Add(Lbl("Name:", FBold, TextGrey, lx, ly));
            var tbName = TB(lx + 80, ly, 200); hcard.Controls.Add(tbName);

            hcard.Controls.Add(Lbl("Blood:", FBold, TextGrey, lx + 300, ly));
            var cbBlood = CB(lx + 350, ly, 90, new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            hcard.Controls.Add(cbBlood);

            ly += gap;

            hcard.Controls.Add(Lbl("Dept:", FBold, TextGrey, lx, ly));
            var cbDept = CB(lx + 80, ly, 220, neurai.ActiveDepartments.Select(d => d.DeptName).ToArray());
            hcard.Controls.Add(cbDept);

            ly += gap;

            hcard.Controls.Add(Lbl("Rank:", FBold, TextGrey, lx, ly));
            var cbRank = CB(lx + 80, ly, 140, new[] { "Trainee", "Junior", "Senior", "Consultant" });
            hcard.Controls.Add(cbRank);

            ly += gap;

            hcard.Controls.Add(Lbl("Salary:", FBold, TextGrey, lx, ly));
            var tbSal = TB(lx + 80, ly, 90, "15000"); hcard.Controls.Add(tbSal);

            hcard.Controls.Add(Lbl("Fee:", FBold, TextGrey, lx + 200, ly));
            var tbFee = TB(lx + 240, ly, 90, "300"); hcard.Controls.Add(tbFee);

            ly += gap + 6;

            var hireBtn = Btn("✅ Hire Doctor", AccentGrn, lx, ly, 150, 36);

            hireBtn.Click += (s2, e2) =>
            {
                try
                {
                    string nm = tbName.Text.Trim();
                    if (string.IsNullOrWhiteSpace(nm))
                    {
                        MessageBox.Show("Enter a name.");
                        return;
                    }

                    string deptName = cbDept.SelectedItem?.ToString() ?? "";
                    string blood = cbBlood.SelectedItem?.ToString() ?? "O+";
                    var rank = (Doctor.DoctorRank)cbRank.SelectedIndex;

                    decimal sal = decimal.TryParse(tbSal.Text, out decimal sv) ? sv : 15000;
                    decimal fee = decimal.TryParse(tbFee.Text, out decimal fv) ? fv : 300;

                    bool dup = neurai.ActiveDepartments.Any(d =>
                        d.Doctors.Exists(doc => doc.Name.Equals(nm, StringComparison.OrdinalIgnoreCase)));

                    if (dup)
                    {
                        MessageBox.Show($"Dr. {nm} already exists.");
                        return;
                    }

                    var newDoc = new Doctor(
                        nm, 30, GenderType.Male,
                        "00000000000000", "00000000000",
                        "new@neurai.com", "Unknown",
                        sal, 1.0,
                        deptName, blood,
                        $"MED-NEW-{DateTime.Now.Ticks % 99999}",
                        fee, 20, "",
                        rank
                    );

                    neurai.ActiveDepartments
                        .Find(d => d.DeptName.Equals(deptName, StringComparison.OrdinalIgnoreCase))
                        ?.Doctors.Add(newDoc);

                    HospitalData.SaveDoctors();
                    RefreshGrid();

                    MessageBox.Show($"Dr. {nm} hired!", "Success ✅");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            };

            hcard.Controls.Add(hireBtn);
            s.Controls.Add(hcard);

            // ───────────── SMART ASSIGN ─────────────
            var acard = Card(720, 394, 360, 310, "🏠 Assign Doctor to Room");

            int ay = 34;

            acard.Controls.Add(Lbl("Doctor:", FBold, TextGrey, 14, ay));

            var cbDoctor = new ComboBox
            {
                Location = new Point(14, ay + 22),
                Size = new Size(320, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = FNorm
            };
            acard.Controls.Add(cbDoctor);

            ay += 62;

            acard.Controls.Add(Lbl("Available Rooms:", FBold, TextGrey, 14, ay));

            var cbRooms = new ComboBox
            {
                Location = new Point(14, ay + 22),
                Size = new Size(200, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = FNorm
            };
            acard.Controls.Add(cbRooms);

            ay += 62;

            var doctorMap = new Dictionary<string, (Doctor doc, Department dept)>();
            void LoadAvailableRooms()
            {
                cbRooms.Items.Clear();

                if (cbDoctor.SelectedItem == null) return;

                var selected = doctorMap[cbDoctor.SelectedItem.ToString()];
                var dept = selected.dept;

                foreach (var room in dept.Rooms)
                {
                    bool occupied = dept.Doctors.Any(d => d.AssignedRoom == room.RoomNumber.ToString());

                    if (!occupied)
                        cbRooms.Items.Add(room.RoomNumber);
                }

                if (cbRooms.Items.Count > 0)
                    cbRooms.SelectedIndex = 0;
            }
            cbDoctor.SelectedIndexChanged += (s2, e2) =>
            {
                LoadAvailableRooms();
            };

            foreach (var dept in neurai.ActiveDepartments)
            {
                foreach (var doc in dept.Doctors)
                {
                    string key = $"{doc.Name} ({dept.DeptName})";
                    doctorMap[key] = (doc, dept);
                    cbDoctor.Items.Add(key);
                }
            }

            if (cbDoctor.Items.Count > 0)
                cbDoctor.SelectedIndex = 0;

            cbDoctor.SelectedIndexChanged += (s2, e2) =>
            {
                cbRooms.Items.Clear();

                if (cbDoctor.SelectedItem == null) return;

                var selected = doctorMap[cbDoctor.SelectedItem.ToString()];
                var dept = selected.dept;

                foreach (var room in dept.Rooms)
                {
                    bool occupied = dept.Doctors.Any(d => d.AssignedRoom == room.RoomNumber.ToString());
                    if (!occupied)
                        cbRooms.Items.Add(room.RoomNumber);
                }

                if (cbRooms.Items.Count > 0)
                    cbRooms.SelectedIndex = 0;
            };

            var aBtn = Btn("Assign Room", AccentBlue, 14, ay, 140, 36);

            aBtn.Click += (s2, e2) =>
            {
                if (cbDoctor.SelectedItem == null || cbRooms.SelectedItem == null)
                {
                    MessageBox.Show("Select doctor and room.");
                    return;
                }

                var selected = doctorMap[cbDoctor.SelectedItem.ToString()];
                var doc = selected.doc;
                var dept = selected.dept;

                int roomNumber = (int)cbRooms.SelectedItem;

                bool occupied = dept.Doctors.Any(d => d.AssignedRoom == roomNumber.ToString());
                if (occupied)
                {
                    MessageBox.Show("Room already occupied!");
                    return;
                }

                doc.AssignedRoom = roomNumber.ToString();
                HospitalData.SaveDoctors();

                RefreshGrid();

                MessageBox.Show($"Dr. {doc.Name} assigned to Room {roomNumber}.", "Assigned ✅");

               LoadAvailableRooms();
            };

            acard.Controls.Add(aBtn);
            s.Controls.Add(acard);

            return page;
        }
        // ═════════════════════════════════════════════════════
        //  PAGE: PATIENTS
        // ═════════════════════════════════════════════════════
        Panel PagePatients()
        {
            var page = ScrollPage("Patient Records", "Manage inpatient and outpatient records");
            var s = GetScroll(page);

            var patients = new List<(int id, string name, int age, string type, string dept, string payment)>
            {
                (1001, "Ahmed Sami",     34, "Inpatient",  "Cardiology",       "Insurance"),
                (1002, "Nour El-Hassan", 27, "Outpatient", "Dermatology",      "Cash"),
                (1003, "Karim Ibrahim",  55, "Inpatient",  "General Surgery",  "Insurance"),
                (1004, "Salma Youssef",  42, "Outpatient", "Neurology",        "Special Case"),
            };

            var gcard = Card(0, 0, 1080, 320, "Patient List");
            var dg = Grid(14, 34, 1052, 275);
            dg.Columns.Add("id","ID"); dg.Columns.Add("name","Full Name"); dg.Columns.Add("age","Age");
            dg.Columns.Add("type","Type"); dg.Columns.Add("dept","Department"); dg.Columns.Add("pay","Payment");
            foreach (var p in patients) dg.Rows.Add(p.id, p.name, p.age, p.type, p.dept, p.payment);
            gcard.Controls.Add(dg);
            s.Controls.Add(gcard);

            // Add patient
            var acard = Card(0, 334, 1080, 240, "➕ Add New Patient");
            int lx = 14, ly = 34, gap = 38;
            acard.Controls.Add(Lbl("Name:", FBold, TextGrey, lx, ly));
            var tbNm = TB(lx+60, ly, 200); acard.Controls.Add(tbNm);
            acard.Controls.Add(Lbl("Age:", FBold, TextGrey, lx+280, ly));
            var tbAge = TB(lx+320, ly, 60); acard.Controls.Add(tbAge);
            acard.Controls.Add(Lbl("Type:", FBold, TextGrey, lx+410, ly));
            var cbType = CB(lx+460, ly, 120, new[]{"Inpatient","Outpatient"}); acard.Controls.Add(cbType);

            ly += gap;
            acard.Controls.Add(Lbl("Department:", FBold, TextGrey, lx, ly));
            var cbDept = CB(lx+90, ly, 200, neurai.ActiveDepartments.Select(d=>d.DeptName).ToArray()); acard.Controls.Add(cbDept);
            acard.Controls.Add(Lbl("Payment:", FBold, TextGrey, lx+310, ly));
            var cbPay = CB(lx+380, ly, 150, new[]{"Cash","Insurance","Special Case"}); acard.Controls.Add(cbPay);

            ly += gap + 6;
            var addBtn = Btn("➕ Add Patient", AccentBlue, lx, ly, 150, 36);
            addBtn.Click += (s2, e2) => {
                if (string.IsNullOrWhiteSpace(tbNm.Text)) { MessageBox.Show("Enter a name."); return; }
                int nextId = patients.Any() ? patients.Max(p => p.id) + 1 : 1001;
                int age = int.TryParse(tbAge.Text, out int av) ? av : 0;
                patients.Add((nextId, tbNm.Text, age, cbType.SelectedItem?.ToString(), cbDept.SelectedItem?.ToString(), cbPay.SelectedItem?.ToString()));
                dg.Rows.Add(nextId, tbNm.Text, age, cbType.SelectedItem, cbDept.SelectedItem, cbPay.SelectedItem);
                MessageBox.Show($"Patient '{tbNm.Text}' added (ID {nextId}).", "Added ✅");
                tbNm.Clear(); tbAge.Clear();
            };
            acard.Controls.Add(addBtn);
            s.Controls.Add(acard);

            return page;
        }

        // ═════════════════════════════════════════════════════
        //  PAGE: PHARMACY  (mirrors RunPharmacyMenu)
        // ═════════════════════════════════════════════════════
        Panel PagePharmacy()
        {
            var page = ScrollPage("Pharmacy", "Medicine inventory — mirrors console Pharmacy Terminal");
            var s = GetScroll(page);
            var pharmacy = neurai.CampusFacilities.HospitalPharmacy;

            // Search + filter row
            var fcard = Card(0, 0, 1080, 72);
            fcard.Controls.Add(Lbl("Department:", FBold, TextGrey, 14, 22));
            var cbDept = CB(100, 18, 210, new[] { "— All —" }.Concat(pharmacy.categories.Keys).ToArray()); fcard.Controls.Add(cbDept);
            fcard.Controls.Add(Lbl("Search:", FBold, TextGrey, 330, 22));
            var tbSearch = TB(390, 18, 240, "Medicine name..."); fcard.Controls.Add(tbSearch);
            var srchBtn = Btn("🔍 Search", AccentBlue, 640, 18, 110, 34); fcard.Controls.Add(srchBtn);
            var clrBtn  = Btn("Clear", TextGrey, 760, 18, 80, 34); fcard.Controls.Add(clrBtn);
            s.Controls.Add(fcard);

            // Grid
            var gcard = Card(0, 86, 1080, 420, "Medicine Stock");
            var dg = Grid(14, 34, 1052, 374);
            dg.Columns.Add("id","ID"); dg.Columns.Add("name","Medicine"); dg.Columns.Add("dept","Department");
            dg.Columns.Add("price","Price"); dg.Columns.Add("qty","Qty"); dg.Columns.Add("strips","Strips");
            dg.Columns.Add("tabs","Tabs/Strip"); dg.Columns.Add("exp","Expiry"); dg.Columns.Add("status","Status");

            void FillGrid(string filter, string q) {
                dg.Rows.Clear();
                foreach (var kv in pharmacy.categories) {
                    if (filter != "— All —" && !kv.Key.Equals(filter, StringComparison.OrdinalIgnoreCase)) continue;
                    foreach (var m in kv.Value) {
                        if (!string.IsNullOrWhiteSpace(q) && q != "Medicine name..." && m.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;
                        string st = m.IsExpired() ? "❌ Expired" : m.Quantity < 10 ? "⚠️ Low" : "✅ OK";
                        int row = dg.Rows.Add(m.MedicineId, m.Name, kv.Key, $"{m.Price:F2}",
                                              m.Quantity, m.NumberOfStrips, m.NumberOfTabletsPerStrip,
                                              $"{m.ExpiryMonth:D2}/{m.ExpiryYear}", st);
                        if (m.IsExpired())       dg.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                        else if (m.Quantity < 10) dg.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(255, 253, 220);
                    }
                }
            }
            FillGrid("— All —", "");
            cbDept.SelectedIndexChanged += (s2, e2) => FillGrid(cbDept.SelectedItem?.ToString(), tbSearch.Text);
            srchBtn.Click += (s2, e2) => FillGrid(cbDept.SelectedItem?.ToString(), tbSearch.Text);
            clrBtn.Click  += (s2, e2) => { tbSearch.Text = "Medicine name..."; tbSearch.ForeColor = TextGrey; cbDept.SelectedIndex = 0; FillGrid("— All —",""); };
            gcard.Controls.Add(dg);
            s.Controls.Add(gcard);

            return page;
        }

        // ═════════════════════════════════════════════════════
        //  PAGE: BILLING
        // ═════════════════════════════════════════════════════
        Panel PageBilling()
        {
            var page = ScrollPage("Billing & Financial", "Generate invoices and apply discounts");
            var s = GetScroll(page);

            var services = new List<(string name, decimal price)>();

            var fcard = Card(0, 0, 580, 520, "Create Invoice");
            int lx = 14, ly = 34, gap = 38;
            fcard.Controls.Add(Lbl("Patient ID:", FBold, TextGrey, lx, ly));
            var tbPid = TB(lx+90, ly, 100); fcard.Controls.Add(tbPid);
            fcard.Controls.Add(Lbl("Patient Name:", FBold, TextGrey, lx+210, ly));
            var tbPnm = TB(lx+310, ly, 200); fcard.Controls.Add(tbPnm);

            ly += gap; fcard.Controls.Add(Lbl("Services:", FBold, TextGrey, lx, ly));
            ly += 22;
            var lb = new ListBox { Location=new Point(lx,ly), Size=new Size(410,90), Font=FNorm }; fcard.Controls.Add(lb);
            ly += 98;
            var tbSvc = TB(lx, ly, 210, "Service name"); fcard.Controls.Add(tbSvc);
            var tbPrc = TB(lx+220, ly, 80, "Price");    fcard.Controls.Add(tbPrc);
            var addSvc = Btn("+ Add", AccentGrn, lx+310, ly-2, 80, 30);
            fcard.Controls.Add(addSvc);
            addSvc.Click += (s2,e2) => {
                string sn = tbSvc.Text.Trim(); if (sn==""||sn=="Service name") return;
                decimal.TryParse(tbPrc.Text, out decimal pr);
                services.Add((sn,pr)); lb.Items.Add($"{sn}  —  {pr:C}");
                tbSvc.Clear(); tbPrc.Clear();
            };

            ly += gap+2; fcard.Controls.Add(Lbl("Discount:", FBold, TextGrey, lx, ly));
            var cbDisc = CB(lx+80, ly, 220, new[]{"None (0%)","Insurance (30% off)","Special Case (15% off)"}); fcard.Controls.Add(cbDisc);

            ly += gap+6;
            var receipt = new RichTextBox { Location=new Point(lx,ly), Size=new Size(548,0),
                Font=FMono, BackColor=Color.FromArgb(246,249,252), ReadOnly=true, BorderStyle=BorderStyle.FixedSingle };
            fcard.Controls.Add(receipt);

            ly += 6;
            var genBtn = Btn("🧾 Generate Invoice", AccentBlue, lx, ly, 180, 36);
            fcard.Controls.Add(genBtn);
            genBtn.Click += (s2,e2) => {
                if (!int.TryParse(tbPid.Text, out int pid)) { MessageBox.Show("Enter valid Patient ID."); return; }
                string pnm = tbPnm.Text.Trim(); if (string.IsNullOrWhiteSpace(pnm)) { MessageBox.Show("Enter patient name."); return; }
                if (services.Count==0) { MessageBox.Show("Add at least one service."); return; }
                decimal sub = services.Sum(sv=>sv.price);
                decimal disc = cbDisc.SelectedIndex==1 ? sub*0.30m : cbDisc.SelectedIndex==2 ? sub*0.15m : 0;
                decimal total = sub-disc;
                string eqLine = new string('=', 36);
                string dLine  = new string('-', 36);
                string txt = eqLine + "\n      INVOICE - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\n" + eqLine + "\n";
                txt += "Patient ID : " + pid + "\nName       : " + pnm + "\n" + dLine + "\nServices:\n";
                foreach (var sv in services) txt += "  " + sv.name.PadRight(22) + sv.price.ToString("C").PadLeft(7) + "\n";
                txt += dLine + "\nSubtotal   : " + sub.ToString("C").PadLeft(8) + "\nDiscount   : -" + disc.ToString("C").PadLeft(7) + "\n" + eqLine + "\nTOTAL DUE  : " + total.ToString("C").PadLeft(8) + "\n" + eqLine;
                receipt.Text=txt; receipt.Height=220;
                genBtn.Location=new Point(lx, receipt.Bottom+10);
                fcard.Height=genBtn.Bottom+20;
            };
            s.Controls.Add(fcard);

            // Invoice history grid placeholder
            var hcard = Card(600, 0, 480, 340, "Invoice History");
            var hg = Grid(14, 34, 452, 290);
            hg.Columns.Add("id","Invoice ID"); hg.Columns.Add("date","Date"); hg.Columns.Add("pt","Patient"); hg.Columns.Add("total","Total");
            hcard.Controls.Add(hg);
            genBtn.Click += (s2,e2) => {
                if (receipt.Text.Length>10 && int.TryParse(tbPid.Text, out int pid2))
                    hg.Rows.Add(new Random().Next(1000,9999), DateTime.Now.ToString("yyyy-MM-dd"), tbPnm.Text,
                                $"{services.Sum(sv=>sv.price):C}");
            };
            s.Controls.Add(hcard);

            return page;
        }

        // ═════════════════════════════════════════════════════
        //  PAGE: AMBULANCE
        // ═════════════════════════════════════════════════════
        Panel PageAmbulance()
        {
            var page = ScrollPage("Ambulance Fleet", "Real-time dispatch using Ahmed Essam's Ambulance class");
            var s = GetScroll(page);

            var fleet = neurai.CampusFacilities.AmbulanceFleet;

            int startY = 90;     // 🔥 controls top spacing
            int rowHeight = 65;  // 🔥 spacing between rows

            int cardH = fleet.Count * rowHeight + 120;
            var fcard = Card(0, 0, 700, cardH, "🚑 Fleet Status");

            // Summary
            int ready = fleet.Count(a => a.IsAvailable);
            fcard.Controls.Add(Lbl(
                $"{ready}/{fleet.Count} ambulances available",
                FBold,
                ready > 0 ? AccentGrn : AccentRed,
                14,
                36
            ));

            for (int i = 0; i < fleet.Count; i++)
            {
                var amb = fleet[i];
                bool avail = amb.IsAvailable;

                int y = startY + i * rowHeight;

                // 🚑 Label
                var lbl = Lbl(
                    $"🚑  {amb.VehicleNumber}  ({amb.Model})  —  {(avail ? "🟢 Available" : "🔴 On Mission")}",
                    FBold,
                    avail ? AccentGrn : AccentRed,
                    14,
                    y
                );

                // 🔴 Dispatch Button
                var db = Btn("Dispatch", AccentRed, 460, y - 4, 100, 32);

                // 🟢 Return Button
                var rb = Btn("Return", AccentGrn, 568, y - 4, 90, 32);

                db.Enabled = avail;
                rb.Enabled = !avail;

                db.Click += (s2, e2) =>
                {
                    amb.Dispatch("Emergency Location");

                    lbl.Text = $"🚑  {amb.VehicleNumber}  ({amb.Model})  —  🔴 On Mission";
                    lbl.ForeColor = AccentRed;

                    db.Enabled = false;
                    rb.Enabled = true;
                };

                rb.Click += (s2, e2) =>
                {
                    amb.ReturnToBase();

                    lbl.Text = $"🚑  {amb.VehicleNumber}  ({amb.Model})  —  🟢 Available";
                    lbl.ForeColor = AccentGrn;

                    db.Enabled = true;
                    rb.Enabled = false;
                };

                fcard.Controls.Add(lbl);
                fcard.Controls.Add(db);
                fcard.Controls.Add(rb);
            }

            s.Controls.Add(fcard);

            // ───────────── Add Ambulance Panel ─────────────
            var acard = Card(720, 0, 360, 180, "➕ Add Ambulance");

            acard.Controls.Add(Lbl("Plate:", FBold, TextGrey, 14, 38));
            var tbPlate = TB(70, 34, 150, "e.g. AMB-006");
            acard.Controls.Add(tbPlate);

            acard.Controls.Add(Lbl("Model:", FBold, TextGrey, 14, 76));
            var tbModel = TB(70, 72, 150, "e.g. Ford Transit");
            acard.Controls.Add(tbModel);

            var addBtn = Btn("Add to Fleet", AccentBlue, 14, 110, 130, 34);

            addBtn.Click += (s2, e2) =>
            {
                string plate = tbPlate.Text.Trim();
                string model = tbModel.Text.Trim();

                if (string.IsNullOrWhiteSpace(plate) || plate == "e.g. AMB-006")
                {
                    MessageBox.Show("Enter a plate number.");
                    return;
                }

                neurai.CampusFacilities.AddAmbulance(
                    plate,
                    string.IsNullOrWhiteSpace(model) ? "Unknown" : model
                );

                MessageBox.Show($"Ambulance {plate} added!", "Fleet Updated ✅");

                NavigateTo("Ambulance"); // refresh
            };

            acard.Controls.Add(addBtn);
            s.Controls.Add(acard);

            return page;
        }

        // ═════════════════════════════════════════════════════
        //  PAGE: EMERGENCY  (Ahmed Essam's Emergency + VitalSigns)
        // ═════════════════════════════════════════════════════
        Panel PageEmergency()
        {
            var page = ScrollPage("Emergency Room", "Triage, vital signs and patient transfer — Ahmed Essam");
            var s = GetScroll(page);

            var cases = new System.Collections.Generic.List<Emergency>();

            // ── Register new case ─────────────────────────────
            var rcard = Card(0, 0, 1080, 380, "🆘 Register Emergency Case");
            int lx = 14, ly = 38, gap = 36;

            rcard.Controls.Add(Lbl("Name:", FBold, TextGrey, lx, ly));
            var tbName = TB(lx + 60, ly, 180); rcard.Controls.Add(tbName);
            rcard.Controls.Add(Lbl("Age:", FBold, TextGrey, lx + 260, ly));
            var tbAge = TB(lx + 300, ly, 60); rcard.Controls.Add(tbAge);
            rcard.Controls.Add(Lbl("Complaint:", FBold, TextGrey, lx + 380, ly));
            var tbComp = TB(lx + 460, ly, 220); rcard.Controls.Add(tbComp);

            ly += gap;
            rcard.Controls.Add(Lbl("Heart Rate:", FBold, TextGrey, lx, ly));
            var tbHR = TB(lx + 90, ly, 60, "75"); rcard.Controls.Add(tbHR);
            rcard.Controls.Add(Lbl("Oxygen %:", FBold, TextGrey, lx + 170, ly));
            var tbO2 = TB(lx + 255, ly, 60, "98"); rcard.Controls.Add(tbO2);
            rcard.Controls.Add(Lbl("Temp °C:", FBold, TextGrey, lx + 340, ly));
            var tbTemp = TB(lx + 415, ly, 60, "37.0"); rcard.Controls.Add(tbTemp);
            rcard.Controls.Add(Lbl("BP Systolic:", FBold, TextGrey, lx + 500, ly));
            var tbBP = TB(lx + 590, ly, 60, "110"); rcard.Controls.Add(tbBP);

            ly += gap;
            var triageLbl = Lbl("Triage: —", new Font("Segoe UI", 12, FontStyle.Bold), TextGrey, lx, ly, 600);
            rcard.Controls.Add(triageLbl);

            ly += gap;
            var regBtn = Btn("🆘 Register & Triage", AccentRed, lx, ly, 200, 36);

            // Grid to show registered cases
            var gcard = Card(0, 394, 1080, 280, "Registered Emergency Cases");
            var dg = Grid(14, 34, 1052, 232);
            dg.Columns.Add("id",    "Case ID");
            dg.Columns.Add("name",  "Name");
            dg.Columns.Add("comp",  "Complaint");
            dg.Columns.Add("hr",    "HR");
            dg.Columns.Add("o2",    "O2%");
            dg.Columns.Add("temp",  "Temp");
            dg.Columns.Add("bp",    "BP");
            dg.Columns.Add("tri",   "Triage Level");
            dg.Columns.Add("wait",  "Wait Time");

            regBtn.Click += (s2, e2) =>
            {
                string name = tbName.Text.Trim();
                if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Enter patient name."); return; }

                int hr   = int.TryParse(tbHR.Text,   out int hv) ? hv : 75;
                int o2   = int.TryParse(tbO2.Text,   out int ov) ? ov : 98;
                double t = double.TryParse(tbTemp.Text.Replace(",", "."),
                               System.Globalization.NumberStyles.Any,
                               System.Globalization.CultureInfo.InvariantCulture, out double tv) ? tv : 37.0;
                int bp   = int.TryParse(tbBP.Text,   out int bv) ? bv : 110;
                int age  = int.TryParse(tbAge.Text,  out int av) ? av : 0;

                var vitals = new VitalSigns { HeartRate = hr, OxygenLevel = o2, Temperature = t, SystolicBP = bp };
                var patient = new Patient { Name = name, Age = age };

                var ec = new Emergency
                {
                    PatientId      = cases.Count + 1,
                    CurrentPatient = patient,
                    ChiefComplaint = tbComp.Text.Trim(),
                    ArrivalTime    = DateTime.Now,
                    EmergencyVitals= vitals
                };

                var level = ec.GetTriageLevel();
                Color tc = level == Emergency.TriageLevel.Resuscitation ? AccentRed    :
                           level == Emergency.TriageLevel.Emergent      ? Color.DarkRed :
                           level == Emergency.TriageLevel.Urgent        ? AccentOrg    :
                           level == Emergency.TriageLevel.LessUrgent    ? AccentBlue   : AccentGrn;

                triageLbl.Text = $"Triage: {level}  |  HR: {vitals.HeartRateStatus}  |  O2: {vitals.OxygenStatus}  |  Temp: {vitals.TemperatureStatus}  |  BP: {vitals.BPStatus}";
                triageLbl.ForeColor = tc;

                cases.Add(ec);
                dg.Rows.Add(ec.PatientId, name, ec.ChiefComplaint, hr, o2, t, bp, level.ToString(), ec.GetFormattedWaitTime());

                MessageBox.Show($"Patient '{name}' registered.\nTriage Level: {level}", "Emergency Registered");
                tbName.Clear(); tbAge.Clear(); tbComp.Clear();
            };

            rcard.Controls.Add(regBtn);
            gcard.Controls.Add(dg);
            s.Controls.Add(rcard);
            s.Controls.Add(gcard);

            return page;
        }

        // ═════════════════════════════════════════════════════
        //  PAGE: INVENTORY  (Ahmed Essam's InventoryManager)
        // ═════════════════════════════════════════════════════
        Panel PageInventory()
        {
            var page = ScrollPage("Hospital Inventory", "Storage management — Ahmed Essam's InventoryManager");
            var s = GetScroll(page);

            var inventory = new InventoryManager();

            // ── Stock grid ────────────────────────────────────
            var gcard = Card(0, 0, 1080, 420, "Current Stock");
            var dg = Grid(14, 34, 1052, 374);
            dg.Columns.Add("name",  "Item");
            dg.Columns.Add("cat",   "Category");
            dg.Columns.Add("qty",   "Quantity");
            dg.Columns.Add("stat",  "Status");

            void RefreshGrid()
            {
                dg.Rows.Clear();
                foreach (var item in inventory.Items)
                {
                    string status = item.Quantity < 5 ? "⚠️ LOW" : "✅ OK";
                    int row = dg.Rows.Add(item.Name, item.Category.ToString(), item.Quantity, status);
                    if (item.Quantity < 5)
                        dg.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                }
            }
            RefreshGrid();
            gcard.Controls.Add(dg);
            s.Controls.Add(gcard);

            // ── Search ────────────────────────────────────────
            var scard = Card(0, 434, 500, 140, "🔍 Search Item");
            scard.Controls.Add(Lbl("Item Name:", FBold, TextGrey, 14, 38));
            var tbSearch = TB(100, 34, 200); scard.Controls.Add(tbSearch);
            var srchBtn = Btn("Search", AccentBlue, 310, 32, 100, 32);
            var srchRes = Lbl("", FNorm, TextDark, 14, 78, 460); scard.Controls.Add(srchRes);
            srchBtn.Click += (s2, e2) =>
            {
                var found = inventory.SearchItem(tbSearch.Text.Trim());
                srchRes.Text = found != null
                    ? $"Found: {found.Name} | Category: {found.Category} | Qty: {found.Quantity}"
                    : "Item not found.";
                srchRes.ForeColor = found != null ? AccentGrn : AccentRed;
            };
            scard.Controls.Add(srchBtn);
            s.Controls.Add(scard);

            // ── Add/Restock ───────────────────────────────────
            var acard = Card(520, 434, 560, 140, "➕ Restock Item");
            acard.Controls.Add(Lbl("Name:", FBold, TextGrey, 14, 38));
            var tbItem = TB(70, 34, 150, "Item name"); acard.Controls.Add(tbItem);
            acard.Controls.Add(Lbl("Category:", FBold, TextGrey, 240, 38));
            var cbCat = CB(320, 34, 120, new[] { "Furniture", "Medical", "Cleaning", "Food" }); acard.Controls.Add(cbCat);
            acard.Controls.Add(Lbl("Qty:", FBold, TextGrey, 14, 78));
            var tbQty = TB(50, 74, 70); acard.Controls.Add(tbQty);
            var addBtn = Btn("Add / Restock", AccentGrn, 140, 72, 140, 34);
            addBtn.Click += (s2, e2) =>
            {
                string nm = tbItem.Text.Trim();
                if (string.IsNullOrWhiteSpace(nm) || nm == "Item name") { MessageBox.Show("Enter an item name."); return; }
                int qty = int.TryParse(tbQty.Text, out int qv) ? qv : 0;
                if (qty <= 0) { MessageBox.Show("Enter a valid quantity."); return; }

                var existing = inventory.SearchItem(nm);
                if (existing != null)
                    existing.Quantity += qty;
                else
                {
                    var cat = (ItemCategory)cbCat.SelectedIndex;
                    inventory.Items.Add(new StorageItem(nm, cat, qty));
                }
                RefreshGrid();
                MessageBox.Show($"Stock updated for '{nm}'.", "Inventory Updated ✅");
                tbItem.Clear(); tbQty.Clear();
            };
            acard.Controls.Add(addBtn);
            s.Controls.Add(acard);

            return page;
        }
        // ═════════════════════════════════════════════════════
        //  PAGE: SECURITY  (mirrors RunSecurityMenu)
        // ═════════════════════════════════════════════════════
        Panel PageSecurity()
        {
            var page = ScrollPage("Security Department", "Patrol, lockdown and guard management");
            var s = GetScroll(page);

            bool locked = neurai.CampusSecurity.IsLockdownActive;

            // Status banner
            var banner = new Panel { Location=new Point(0,0), Size=new Size(1080,72), BackColor = locked ? AccentRed : AccentGrn };
            var statusLbl = new Label { Text=locked?"🔴  HOSPITAL LOCKDOWN ACTIVE":"🟢  HOSPITAL STATUS: SECURE",
                Font=new Font("Segoe UI",15,FontStyle.Bold), ForeColor=Color.White,
                Size=new Size(680,50), Location=new Point(14,12), TextAlign=ContentAlignment.MiddleLeft };
            banner.Controls.Add(statusLbl);

            var toggleBtn = Btn(locked?"🔓 Lift Lockdown":"🔒 Initiate Lockdown",
                                locked ? AccentGrn : AccentRed, 780, 18, 200, 38);
            toggleBtn.Click += (s2, e2) => {
                neurai.CampusSecurity.ToggleLockdown();
                bool nl = neurai.CampusSecurity.IsLockdownActive;
                banner.BackColor = nl ? AccentRed : AccentGrn;
                statusLbl.Text   = nl ? "🔴  HOSPITAL LOCKDOWN ACTIVE" : "🟢  HOSPITAL STATUS: SECURE";
                toggleBtn.Text   = nl ? "🔓 Lift Lockdown" : "🔒 Initiate Lockdown";
                toggleBtn.BackColor = nl ? AccentGrn : AccentRed;
                MessageBox.Show(nl ? "LOCKDOWN INITIATED.\nAll exits sealed." : "LOCKDOWN LIFTED.\nNormal operations resumed.",
                    "Security Alert", MessageBoxButtons.OK, nl ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            };
            banner.Controls.Add(toggleBtn);
            s.Controls.Add(banner);

            // Guards grid
            var gcard = Card(0, 86, 660, 320, "Active Guard Roster");
            var dg = Grid(14, 34, 632, 272);
            dg.Columns.Add("badge","Badge #"); dg.Columns.Add("name","Officer Name"); dg.Columns.Add("shift","Shift");
            void RefreshGuards() {
                dg.Rows.Clear();
                foreach (var g in neurai.CampusSecurity.Guards)
                    dg.Rows.Add($"SEC-{g.BadgeNumber:D3}", g.Name, g.Shift);
            }
            RefreshGuards();
            gcard.Controls.Add(dg);
            s.Controls.Add(gcard);

            // Patrol floor
            var pcard = Card(680, 86, 400, 180, "Dispatch Patrol to Floor");
            pcard.Controls.Add(Lbl("Floor (1–5):", FBold, TextGrey, 14, 44));
            var tbFloor = TB(110, 40, 60); pcard.Controls.Add(tbFloor);
            var patBtn = Btn("🚶 Patrol", AccentBlue, 14, 82, 130, 36);
            var patResult = Lbl("", FBold, TextGrey, 14, 130, 370); pcard.Controls.Add(patResult);
            patBtn.Click += (s2,e2) => {
                if (int.TryParse(tbFloor.Text, out int fn) && fn>=1 && fn<=5) {
                    neurai.CampusSecurity.PatrolFloor(fn, neurai.Floors);
                    bool op = neurai.Floors[fn-1].IsOperating;
                    patResult.Text = $"Floor {fn}: {(op ? "✅ Clear and Safe" : "🚫 Restricted")}";
                    patResult.ForeColor = op ? AccentGrn : AccentRed;
                } else patResult.Text = "Enter floor 1–5.";
            };
            pcard.Controls.Add(patBtn);
            s.Controls.Add(pcard);

            // Hire substitute guard
            var hcard = Card(0, 420, 660, 180, "➕ Hire Substitute Guard");
            hcard.Controls.Add(Lbl("Name:", FBold, TextGrey, 14, 42));
            var tbGnm = TB(70, 38, 210); hcard.Controls.Add(tbGnm);
            hcard.Controls.Add(Lbl("Shift:", FBold, TextGrey, 298, 42));
            var cbShift = CB(348, 38, 120, new[]{"Day","Evening","Night"}); hcard.Controls.Add(cbShift);
            var hgBtn = Btn("Hire Guard", AccentGrn, 14, 90, 130, 36);
            hgBtn.Click += (s2,e2) => {
                string nm = tbGnm.Text.Trim(); string sh = cbShift.SelectedItem?.ToString() ?? "Day";
                if (string.IsNullOrWhiteSpace(nm)) { MessageBox.Show("Enter a name."); return; }
                neurai.CampusSecurity.HireSubstituteGuard(nm, sh);
                RefreshGuards();
                MessageBox.Show($"Guard '{nm}' hired for {sh} shift.", "Hired ✅");
                tbGnm.Clear();
            };
            hcard.Controls.Add(hgBtn);
            s.Controls.Add(hcard);

            return page;
        }

        // ═════════════════════════════════════════════════════
        //  PAGE: STAFF  (Employees / Nurses / Pharmacists)
        // ═════════════════════════════════════════════════════
        Panel PageStaff()
        {
            var page = ScrollPage("Staff Management", "Employees, nurses, pharmacists");
            var s = GetScroll(page);

            // Tab buttons
            var tabBar = new Panel { Location=new Point(0,0), Size=new Size(1080,44), BackColor=PageBg };
            Panel activeTab = null;

            Panel EmpTab() {
                var t = new Panel { BackColor=PageBg, Size=new Size(1080,400) };
                var c = Card(0,0,1080,380, $"Employees  ({Employee.employees.Count})");
                var g = Grid(14,34,1052,330);
                g.Columns.Add("id","ID"); g.Columns.Add("name","Name"); g.Columns.Add("age","Age");
                g.Columns.Add("email","Email"); g.Columns.Add("phone","Phone"); g.Columns.Add("sal","Salary"); g.Columns.Add("exp","Exp");
                foreach (var e in Employee.employees)
                    g.Rows.Add(e.EmployeeId, e.Name, e.Age, e.Email, e.PhoneNumber, $"{e.Salary:C}", $"{e.ExperienceYears}y");
                c.Controls.Add(g); t.Controls.Add(c); return t;
            }

            Panel NurseTab() {
                var t = new Panel { BackColor=PageBg, Size=new Size(1080,400) };
                var c = Card(0,0,1080,380, $"Nurses  ({Nurse.nurses.Count})");
                var g = Grid(14,34,1052,330);
                g.Columns.Add("name","Name"); g.Columns.Add("lic","License"); g.Columns.Add("spec","Speciality");
                g.Columns.Add("ward","Ward"); g.Columns.Add("call","On Call"); g.Columns.Add("load","Patient Load");
                foreach (var n in Nurse.nurses)
                    g.Rows.Add(n.Name, n.LicenseNumber, n.Speciality, n.AssignedWard, n.IsOnCall?"✅":"–", n.CurrentPatientLoad);
                c.Controls.Add(g); t.Controls.Add(c); return t;
            }

            Panel PharmTab() {
                var t = new Panel { BackColor=PageBg, Size=new Size(1080,400) };
                var c = Card(0,0,1080,380, $"Pharmacists  ({PharmacyStaff.pharmacists.Count})");
                var g = Grid(14,34,1052,330);
                g.Columns.Add("id","ID"); g.Columns.Add("name","Name"); g.Columns.Add("role","Role"); g.Columns.Add("sal","Salary");
                foreach (var p in PharmacyStaff.pharmacists)
                    g.Rows.Add(p.PharmacyStaffId, p.Name, p.Role, p.Salary.ToString("C"));
                c.Controls.Add(g); t.Controls.Add(c); return t;
            }

            void ShowTab(Panel tab) {
                if (activeTab != null) s.Controls.Remove(activeTab);
                tab.Location = new Point(0, 50); s.Controls.Add(tab); activeTab = tab;
            }

            string[] tabs = { "Employees", "Nurses", "Pharmacists" };
            int tx = 0;
            foreach (var tab in tabs) {
                string t2 = tab;
                var tb = Btn(t2, AccentBlue, tx, 4, 140, 36);
                tb.Click += (s2,e2) => ShowTab(t2=="Employees" ? EmpTab() : t2=="Nurses" ? NurseTab() : PharmTab());
                tabBar.Controls.Add(tb); tx += 148;
            }
            s.Controls.Add(tabBar);
            ShowTab(EmpTab());

            // Check-in/out
            var ccard = Card(0, 460, 560, 180, "👤 Employee Check-In / Check-Out");
            ccard.Controls.Add(Lbl("Employee ID:", FBold, TextGrey, 14, 42));
            var tbEid = TB(110, 38, 100); ccard.Controls.Add(tbEid);
            var ciBtn = Btn("Check IN",  AccentGrn, 14,  84, 120, 36);
            var coBtn = Btn("Check OUT", AccentRed, 142, 84, 120, 36);
            var ciLbl = Lbl("", FNorm, TextGrey, 14, 132, 520); ccard.Controls.Add(ciLbl);
            ciBtn.Click += (s2,e2) => {
                if (!int.TryParse(tbEid.Text, out int eid)) return;
                var emp = Employee.employees.FirstOrDefault(e=>e.EmployeeId==eid);
                if (emp==null) { ciLbl.Text="Employee not found."; ciLbl.ForeColor=AccentRed; return; }
                emp.CheckIn(); ciLbl.Text=$"✅ {emp.Name} checked in at {emp.CheckInTime:HH:mm:ss}"; ciLbl.ForeColor=AccentGrn;
            };
            coBtn.Click += (s2,e2) => {
                if (!int.TryParse(tbEid.Text, out int eid)) return;
                var emp = Employee.employees.FirstOrDefault(e=>e.EmployeeId==eid);
                if (emp==null) { ciLbl.Text="Employee not found."; ciLbl.ForeColor=AccentRed; return; }
                emp.CheckOut(); ciLbl.Text=$"🚪 {emp.Name} checked out."; ciLbl.ForeColor=TextGrey;
            };
            ccard.Controls.Add(ciBtn); ccard.Controls.Add(coBtn);
            s.Controls.Add(ccard);

            return page;
        }

        // ═════════════════════════════════════════════════════
        //  SAVE & EXIT
        // ═════════════════════════════════════════════════════
        void SaveAndExit()
        {
            HospitalData.SaveEmployees();
            HospitalData.SaveDoctors();
            HospitalData.SaveNurses();
            HospitalData.SavePharmacists();
            HospitalData.SaveSecurity();
            MessageBox.Show("All data saved successfully!", "Saved ✅", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            HospitalData.SaveEmployees();
            HospitalData.SaveDoctors();
            HospitalData.SaveNurses();
            HospitalData.SavePharmacists();
            HospitalData.SaveSecurity();
            base.OnFormClosed(e);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            // FIX: Changed from (282, 253) to a standard desktop resolution
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.MinimumSize = new System.Drawing.Size(1024, 600); // Prevents it from being squished again
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "MainForm";
            this.Text = "Hospital Management System"; // Added a window title
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}

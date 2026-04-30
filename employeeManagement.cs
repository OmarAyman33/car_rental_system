using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace car_rental_system
{
    public partial class employeeManagement : Form
    {
        private string currentFilter = "All";

        private readonly List<EmployeeRecord> employees = new List<EmployeeRecord>
        {
            new EmployeeRecord { Name = "Ahmed Hassan",  Id = "EMP-001", Role = "Manager",           Branch = "Cairo - Nasr City", Status = "Active"    },
            new EmployeeRecord { Name = "Mohamed Ali",   Id = "EMP-002", Role = "Sales Agent",       Branch = "Cairo - Nasr City", Status = "Active"    },
            new EmployeeRecord { Name = "Sara Ibrahim",  Id = "EMP-003", Role = "Fleet Coordinator", Branch = "Cairo - Nasr City", Status = "Active"    },
            new EmployeeRecord { Name = "Karim Mostafa", Id = "EMP-004", Role = "Sales Agent",       Branch = "Cairo - Nasr City", Status = "Active"    },
            new EmployeeRecord { Name = "Nour Saleh",    Id = "EMP-005", Role = "Support Agent",     Branch = "Cairo - Nasr City", Status = "Suspended" },
            new EmployeeRecord { Name = "Tarek Fouad",   Id = "EMP-006", Role = "Fleet Coordinator", Branch = "Cairo - Nasr City", Status = "Suspended" },
        };

        public employeeManagement()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            IEnumerable<EmployeeRecord> filtered = employees;

            if (currentFilter == "Active")
                filtered = filtered.Where(e => e.Status == "Active");
            else if (currentFilter == "Suspended")
                filtered = filtered.Where(e => e.Status == "Suspended");

            string search = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
                filtered = filtered.Where(e =>
                    e.Name.ToLower().Contains(search) ||
                    e.Id.ToLower().Contains(search) ||
                    e.Role.ToLower().Contains(search));

            dataGridView1.Rows.Clear();
            foreach (var emp in filtered)
            {
                int idx = dataGridView1.Rows.Add(
                    emp.Name, emp.Id, emp.Role, emp.Branch,
                    emp.Status,
                    emp.Status == "Active" ? "Suspend" : "Reinstate");
                dataGridView1.Rows[idx].Tag = emp;
            }

            RefreshCounts();
        }

        private void RefreshCounts()
        {
            int total     = employees.Count;
            int active    = employees.Count(e => e.Status == "Active");
            int suspended = employees.Count(e => e.Status == "Suspended");

            btnTabAll.Text       = $"All ({total})";
            btnTabActive.Text    = $"Active ({active})";
            btnTabSuspended.Text = $"Suspended ({suspended})";
            label9.Text          = $"{total} Employees";
            lblFooter.Text       = $"Showing {total} employees  ·  {active} active  ·  {suspended} suspended";
        }

        private void SetActiveTab(Button selected)
        {
            foreach (var btn in new[] { btnTabAll, btnTabActive, btnTabSuspended })
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.FromArgb(60, 60, 60);
                btn.FlatAppearance.BorderColor = Color.FromArgb(210, 210, 210);
                btn.Font = new Font("Segoe UI", 9F);
            }
            selected.BackColor = Color.FromArgb(30, 30, 30);
            selected.ForeColor = Color.White;
            selected.FlatAppearance.BorderColor = Color.FromArgb(30, 30, 30);
            selected.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void btnTabAll_Click(object sender, EventArgs e)
        {
            currentFilter = "All";
            SetActiveTab(btnTabAll);
            LoadEmployees();
        }

        private void btnTabActive_Click(object sender, EventArgs e)
        {
            currentFilter = "Active";
            SetActiveTab(btnTabActive);
            LoadEmployees();
        }

        private void btnTabSuspended_Click(object sender, EventArgs e)
        {
            currentFilter = "Suspended";
            SetActiveTab(btnTabSuspended);
            LoadEmployees();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == 4) // Status badge
            {
                e.PaintBackground(e.ClipBounds, true);

                string status = e.Value?.ToString() ?? "";
                bool isActive = status == "Active";
                Color bg  = isActive ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 226, 226);
                Color fg  = isActive ? Color.FromArgb(22, 101, 52)   : Color.FromArgb(153, 27,  27);

                using var font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                SizeF sz  = e.Graphics.MeasureString(status, font);
                int px = 10, py = 3;
                int bw = (int)sz.Width + px * 2;
                int bh = (int)sz.Height + py * 2;
                int bx = e.CellBounds.X + (e.CellBounds.Width  - bw) / 2;
                int by = e.CellBounds.Y + (e.CellBounds.Height - bh) / 2;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var gp = new GraphicsPath())
                {
                    AddRoundedRect(gp, bx, by, bw, bh, 8);
                    e.Graphics.FillPath(new SolidBrush(bg), gp);
                }

                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(status, font, new SolidBrush(fg), new RectangleF(bx, by, bw, bh), sf);
                e.Handled = true;
            }
            else if (e.ColumnIndex == 5) // Action button
            {
                e.PaintBackground(e.ClipBounds, true);

                string actionText = e.Value?.ToString() ?? "Suspend";
                bool isSuspend = actionText == "Suspend";
                Color btnBg = isSuspend ? Color.FromArgb(220, 38, 38) : Color.FromArgb(22, 163, 74);

                int bw = 90, bh = 28;
                int bx = e.CellBounds.X + (e.CellBounds.Width  - bw) / 2;
                int by = e.CellBounds.Y + (e.CellBounds.Height - bh) / 2;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var gp = new GraphicsPath())
                {
                    AddRoundedRect(gp, bx, by, bw, bh, 6);
                    e.Graphics.FillPath(new SolidBrush(btnBg), gp);
                }

                using var font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(actionText, font, Brushes.White, new RectangleF(bx, by, bw, bh), sf);
                e.Handled = true;
            }
        }

        private static void AddRoundedRect(GraphicsPath gp, int x, int y, int w, int h, int r)
        {
            gp.AddArc(x,         y,         r, r, 180, 90);
            gp.AddArc(x + w - r, y,         r, r, 270, 90);
            gp.AddArc(x + w - r, y + h - r, r, r,   0, 90);
            gp.AddArc(x,         y + h - r, r, r,  90, 90);
            gp.CloseAllFigures();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 5 && e.RowIndex >= 0)
            {
                if (dataGridView1.Rows[e.RowIndex].Tag is EmployeeRecord emp)
                {
                    emp.Status = emp.Status == "Active" ? "Suspended" : "Active";
                    LoadEmployees();
                }
            }
        }

        private void dataGridView1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 5 && e.RowIndex >= 0)
                dataGridView1.Cursor = Cursors.Hand;
        }

        private void dataGridView1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.Cursor = Cursors.Default;
        }

        private void label3_Click(object sender, EventArgs e) { }
    }

    public class EmployeeRecord
    {
        public string Name   { get; set; }
        public string Id     { get; set; }
        public string Role   { get; set; }
        public string Branch { get; set; }
        public string Status { get; set; }
    }
}

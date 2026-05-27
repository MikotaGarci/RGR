using System;
using System.Drawing;
using System.Windows.Forms;

namespace RGR
{
    public partial class Form1 : Form
    {
        private DataGridView islandGrid;
        private Timer simTimer;
        private Button btnStart, btnPause, btnRestart, btnClear;
        private Label lblStats;
        private Island island;

        public Form1()
        {
            this.Text = "РГР: Вовчий острів";
            this.Size = new Size(680, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            InitializeUI();
            StartNewGame();
        }

        private void InitializeUI()
        {
            islandGrid = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(400, 400),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeColumns = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                ColumnHeadersVisible = false,
                ScrollBars = ScrollBars.None,
                ColumnCount = 20,
                RowCount = 20,
                BackgroundColor = Color.White,
                CellBorderStyle = DataGridViewCellBorderStyle.None,
                BorderStyle = BorderStyle.None
            };

            islandGrid.DefaultCellStyle.SelectionBackColor = islandGrid.DefaultCellStyle.BackColor;
            islandGrid.DefaultCellStyle.SelectionForeColor = islandGrid.DefaultCellStyle.ForeColor;

            foreach (DataGridViewColumn col in islandGrid.Columns) col.Width = 20;
            foreach (DataGridViewRow row in islandGrid.Rows) row.Height = 20;

            islandGrid.CellMouseClick += IslandGrid_CellMouseClick;

            btnStart = CreateButton("▶ Старт", 440, 20, Color.FromArgb(76, 175, 80));
            btnStart.Click += (s, e) => simTimer.Start();

            btnPause = CreateButton("⏸ Пауза", 440, 65, Color.FromArgb(255, 152, 0));
            btnPause.Click += (s, e) => simTimer.Stop();

            btnRestart = CreateButton("🔄 Рестарт", 440, 110, Color.FromArgb(33, 150, 243));
            btnRestart.Click += (s, e) => StartNewGame();

            btnClear = CreateButton("💣 Очистити карту", 440, 155, Color.FromArgb(244, 67, 54));
            btnClear.Click += (s, e) => { island.ClearAnimals(); UpdateVisuals(); };

            lblStats = new Label
            {
                Location = new Point(440, 200),
                Size = new Size(220, 280),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular)
            };

            simTimer = new Timer { Interval = 400 };
            simTimer.Tick += SimTimer_Tick;

            this.Controls.Add(islandGrid);
            this.Controls.Add(btnStart);
            this.Controls.Add(btnPause);
            this.Controls.Add(btnRestart);
            this.Controls.Add(btnClear);
            this.Controls.Add(lblStats);
        }

        private Button CreateButton(string text, int x, int y, Color bg)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(180, 38),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        private void IslandGrid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (ModifierKeys == Keys.Shift)
                {
                    island.Animals.RemoveAll(a => a.X == e.ColumnIndex && a.Y == e.RowIndex);
                }
                else if (e.Button == MouseButtons.Left)
                    island.Animals.Add(new Rabbit(e.ColumnIndex, e.RowIndex));
                else if (e.Button == MouseButtons.Right)
                    island.Animals.Add(new Wolf(e.ColumnIndex, e.RowIndex));
                else if (e.Button == MouseButtons.Middle)
                    island.Animals.Add(new SheWolf(e.ColumnIndex, e.RowIndex));

                UpdateVisuals();
            }
        }

        private void StartNewGame()
        {
            simTimer.Stop();
            island = new Island();
            UpdateVisuals();
        }

        private void SimTimer_Tick(object sender, EventArgs e)
        {
            island.MakeTurn();
            UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            for (int y = 0; y < 20; y++)
            {
                for (int x = 0; x < 20; x++)
                {
                    if (Math.Abs(x - 10) >= island.SafeZoneRadius || Math.Abs(y - 10) >= island.SafeZoneRadius)
                        islandGrid.Rows[y].Cells[x].Style.BackColor = Color.FromArgb(170, 190, 255);
                    else
                        islandGrid.Rows[y].Cells[x].Style.BackColor = Color.FromArgb(100, 200, 100);
                }
            }

            foreach (var w in island.Waters)
                islandGrid.Rows[w.Y].Cells[w.X].Style.BackColor = Color.DeepSkyBlue;

            foreach (var c in island.Carrots)
                islandGrid.Rows[c.Y].Cells[c.X].Style.BackColor = Color.Orange;

            int rabbitCount = 0, wolfCount = 0, sheWolfCount = 0;

            foreach (var animal in island.Animals)
            {
                if (animal is Rabbit) { islandGrid.Rows[animal.Y].Cells[animal.X].Style.BackColor = Color.White; rabbitCount++; }
                else if (animal is Wolf) { islandGrid.Rows[animal.Y].Cells[animal.X].Style.BackColor = Color.DimGray; wolfCount++; }
                else if (animal is SheWolf) { islandGrid.Rows[animal.Y].Cells[animal.X].Style.BackColor = Color.FromArgb(40, 40, 40); sheWolfCount++; }
            }

            lblStats.Text = $"ПОТОЧНА СТАТИСТИКА:\n\n" +
                            $"■ Кролики: {rabbitCount} (білі)\n" +
                            $"■ Вовки: {wolfCount} (темно-сірі)\n" +
                            $"■ Вовчиці: {sheWolfCount} (чорні)\n\n" +
                            $"~ Озера: {island.Waters.Count} (сині)\n" +
                            $"▲ Лут (Морква): {island.Carrots.Count} (оранж.)\n\n" +
                            $"⚡ Радіус зони: {island.SafeZoneRadius}\n\n" +
                            $"(ЛКМ - спавн кролика)\n" +
                            $"(ПКМ - спавн вовка)\n" +
                            $"(Коліщатко - спавн вовчиці)\n" +
                            $"(Shift + Клік - видалити)";

            islandGrid.ClearSelection();
        }
    }
}
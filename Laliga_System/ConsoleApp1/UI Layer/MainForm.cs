using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LaLigaApp.Logic;
using LaLigaApp.Models;
using LaLigaSystem.Common;

namespace LaLigaApp.UI
{
    public class MainForm : Form
    {
        private readonly team_service _teamService = new team_service();
        private readonly player_service _playerService = new player_service();
        private readonly match_service _matchService = new match_service();

        // Teams Controls
        private DataGridView dgvTeams;
        private TextBox txtTeamId, txtTeamName, txtTeamPoints;
        private TextBox txtTeamSearch, txtPointsMin, txtPointsMax;

        // Players Controls
        private DataGridView dgvPlayers;
        private TextBox txtPlayerId, txtPlayerName, txtPlayerSearch;
        private ComboBox cmbPlayerPosition, cmbPlayerTeam;

        // Matches Controls
        private DataGridView dgvMatches;
        private ComboBox cmbHomeTeam, cmbAwayTeam;
        private NumericUpDown numHomeGoals, numAwayGoals;
        private TextBox txtSelectedMatchId;

        public MainForm()
        {
            Text = "LaLiga Management System (SQL Server Desktop Edition)";
            Size = new Size(980, 620);
            MinimumSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            TabControl tabControl = new TabControl
            {
                Dock = DockStyle.Fill
            };

            tabControl.TabPages.Add(CreateTeamsTab());
            tabControl.TabPages.Add(CreatePlayersTab());
            tabControl.TabPages.Add(CreateMatchesTab());

            Controls.Add(tabControl);

            Load += (s, e) => RefreshAllData();
        }

        private TabPage CreateTeamsTab()
        {
            TabPage tab = new TabPage("Teams & Standings") { BackColor = Color.WhiteSmoke };

            GroupBox grpManage = new GroupBox
            {
                Text = "Manage Team",
                Location = new Point(15, 15),
                Size = new Size(290, 250)
            };

            txtTeamId = new TextBox { Location = new Point(105, 30), Width = 165, ReadOnly = true, BackColor = Color.Gainsboro };
            txtTeamName = new TextBox { Location = new Point(105, 65), Width = 165 };
            txtTeamPoints = new TextBox { Location = new Point(105, 100), Width = 165, Text = "0" };

            Button btnAddTeam = new Button { Text = "Add Team", Location = new Point(15, 145), Size = new Size(120, 32), BackColor = Color.FromArgb(30, 110, 210), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnUpdateTeam = new Button { Text = "Update Team", Location = new Point(150, 145), Size = new Size(120, 32) };
            Button btnDeleteTeam = new Button { Text = "Delete Selected", Location = new Point(15, 185), Size = new Size(120, 32), BackColor = Color.FromArgb(200, 55, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnClearTeam = new Button { Text = "Clear", Location = new Point(150, 185), Size = new Size(120, 32) };

            btnAddTeam.Click += (s, e) => ExecuteSafe(() =>
            {
                _teamService.CreateTeam(txtTeamName.Text);
                ClearTeamInputs();
                RefreshAllData();
                MessageBox.Show("Team added to SQL Server successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            btnUpdateTeam.Click += (s, e) => ExecuteSafe(() =>
            {
                if (!int.TryParse(txtTeamId.Text, out int id))
                    throw new LeagueException("Select a team from the table first.");
                if (!int.TryParse(txtTeamPoints.Text, out int pts))
                    throw new LeagueException("Points must be a valid integer.");

                _teamService.UpdateTeam(new Team { Id = id, Name = txtTeamName.Text, Points = pts });
                RefreshAllData();
                MessageBox.Show("Team updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            btnDeleteTeam.Click += (s, e) => ExecuteSafe(() =>
            {
                if (!int.TryParse(txtTeamId.Text, out int id))
                    throw new LeagueException("Select a team from the table first.");

                _teamService.DeleteTeam(id);
                ClearTeamInputs();
                RefreshAllData();
                MessageBox.Show("Team deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            btnClearTeam.Click += (s, e) => ClearTeamInputs();

            grpManage.Controls.AddRange(new Control[]
            {
                new Label { Text = "Team ID:", Location = new Point(15, 33), AutoSize = true }, txtTeamId,
                new Label { Text = "Team Name:", Location = new Point(15, 68), AutoSize = true }, txtTeamName,
                new Label { Text = "Points:", Location = new Point(15, 103), AutoSize = true }, txtTeamPoints,
                btnAddTeam, btnUpdateTeam, btnDeleteTeam, btnClearTeam
            });

            GroupBox grpSearch = new GroupBox
            {
                Text = "Search & Filter Teams",
                Location = new Point(15, 275),
                Size = new Size(290, 250)
            };

            txtTeamSearch = new TextBox { Location = new Point(15, 45), Width = 255 };
            Button btnExactTeam = new Button { Text = "Exact Match", Location = new Point(15, 78), Size = new Size(122, 30) };
            Button btnPartialTeam = new Button { Text = "Partial Match", Location = new Point(148, 78), Size = new Size(122, 30) };

            txtPointsMin = new TextBox { Location = new Point(60, 145), Width = 65, Text = "0" };
            txtPointsMax = new TextBox { Location = new Point(170, 145), Width = 65, Text = "100" };
            Button btnFilterPoints = new Button { Text = "Filter by Points Range", Location = new Point(15, 178), Size = new Size(255, 30) };
            Button btnResetTeams = new Button { Text = "Show All Standings", Location = new Point(15, 212), Size = new Size(255, 30) };

            btnExactTeam.Click += (s, e) => ExecuteSafe(() =>
            {
                var found = _teamService.SearchTeam(txtTeamSearch.Text);
                dgvTeams.DataSource = found != null ? new List<Team> { found } : new List<Team>();
            });

            btnPartialTeam.Click += (s, e) => ExecuteSafe(() =>
            {
                dgvTeams.DataSource = _teamService.SearchTeamByLetters(txtTeamSearch.Text);
            });

            btnFilterPoints.Click += (s, e) => ExecuteSafe(() =>
            {
                if (!int.TryParse(txtPointsMin.Text, out int n1) || !int.TryParse(txtPointsMax.Text, out int n2))
                    throw new LeagueException("Enter valid integers for min and max points.");
                dgvTeams.DataSource = _teamService.SearchByPoints(n1, n2);
            });

            btnResetTeams.Click += (s, e) => ExecuteSafe(RefreshTeamsGrid);

            grpSearch.Controls.AddRange(new Control[]
            {
                new Label { Text = "Team Name:", Location = new Point(15, 23), AutoSize = true },
                txtTeamSearch, btnExactTeam, btnPartialTeam,
                new Label { Text = "Points strictly between:", Location = new Point(15, 122), AutoSize = true },
                new Label { Text = "Min:", Location = new Point(15, 148), AutoSize = true }, txtPointsMin,
                new Label { Text = "Max:", Location = new Point(132, 148), AutoSize = true }, txtPointsMax,
                btnFilterPoints, btnResetTeams
            });

            dgvTeams = CreateStyledGrid(new Point(320, 22), new Size(620, 503));
            dgvTeams.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvTeams.Rows[e.RowIndex].DataBoundItem is Team t)
                {
                    txtTeamId.Text = t.Id.ToString();
                    txtTeamName.Text = t.Name;
                    txtTeamPoints.Text = t.Points.ToString();
                }
            };

            tab.Controls.AddRange(new Control[] { grpManage, grpSearch, dgvTeams });
            return tab;
        }

        private TabPage CreatePlayersTab()
        {
            TabPage tab = new TabPage("Players") { BackColor = Color.WhiteSmoke };

            GroupBox grpManage = new GroupBox
            {
                Text = "Manage Player",
                Location = new Point(15, 15),
                Size = new Size(290, 280)
            };

            txtPlayerId = new TextBox { Location = new Point(105, 30), Width = 165, ReadOnly = true, BackColor = Color.Gainsboro };
            txtPlayerName = new TextBox { Location = new Point(105, 65), Width = 165 };
            cmbPlayerPosition = new ComboBox { Location = new Point(105, 100), Width = 165, DropDownStyle = ComboBoxStyle.DropDown };
            cmbPlayerPosition.Items.AddRange(new object[] { "Goalkeeper", "Defender", "Midfielder", "Forward", "gk", "def", "rb", "lb", "cm", "lw", "rw", "st" });
            cmbPlayerPosition.SelectedIndex = 0;

            cmbPlayerTeam = new ComboBox { Location = new Point(105, 135), Width = 165, DropDownStyle = ComboBoxStyle.DropDownList };

            Button btnAddPlayer = new Button { Text = "Add Player", Location = new Point(15, 180), Size = new Size(120, 32), BackColor = Color.FromArgb(30, 110, 210), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnUpdatePlayer = new Button { Text = "Update Player", Location = new Point(150, 180), Size = new Size(120, 32) };
            Button btnDeletePlayer = new Button { Text = "Delete Selected", Location = new Point(15, 220), Size = new Size(120, 32), BackColor = Color.FromArgb(200, 55, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnClearPlayer = new Button { Text = "Clear", Location = new Point(150, 220), Size = new Size(120, 32) };

            btnAddPlayer.Click += (s, e) => ExecuteSafe(() =>
            {
                if (cmbPlayerTeam.SelectedValue == null)
                    throw new LeagueException("Please select a team.");

                int teamId = (int)cmbPlayerTeam.SelectedValue;
                _playerService.AddPlayer(txtPlayerName.Text, cmbPlayerPosition.Text, teamId);
                ClearPlayerInputs();
                RefreshPlayersGrid();
                MessageBox.Show("Player added to SQL Server successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            btnUpdatePlayer.Click += (s, e) => ExecuteSafe(() =>
            {
                if (!int.TryParse(txtPlayerId.Text, out int id))
                    throw new LeagueException("Select a player from the table first.");
                if (cmbPlayerTeam.SelectedValue == null)
                    throw new LeagueException("Please select a team.");

                _playerService.UpdatePlayer(new Player
                {
                    Id = id,
                    Name = txtPlayerName.Text,
                    Position = cmbPlayerPosition.Text,
                    TeamId = (int)cmbPlayerTeam.SelectedValue
                });
                RefreshPlayersGrid();
                MessageBox.Show("Player updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            btnDeletePlayer.Click += (s, e) => ExecuteSafe(() =>
            {
                if (!int.TryParse(txtPlayerId.Text, out int id))
                    throw new LeagueException("Select a player from the table first.");

                _playerService.DeletePlayer(id);
                ClearPlayerInputs();
                RefreshPlayersGrid();
                MessageBox.Show("Player deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            btnClearPlayer.Click += (s, e) => ClearPlayerInputs();

            grpManage.Controls.AddRange(new Control[]
            {
                new Label { Text = "Player ID:", Location = new Point(15, 33), AutoSize = true }, txtPlayerId,
                new Label { Text = "Name:", Location = new Point(15, 68), AutoSize = true }, txtPlayerName,
                new Label { Text = "Position:", Location = new Point(15, 103), AutoSize = true }, cmbPlayerPosition,
                new Label { Text = "Team:", Location = new Point(15, 138), AutoSize = true }, cmbPlayerTeam,
                btnAddPlayer, btnUpdatePlayer, btnDeletePlayer, btnClearPlayer
            });

            GroupBox grpSearch = new GroupBox
            {
                Text = "Search Players",
                Location = new Point(15, 305),
                Size = new Size(290, 175)
            };

            txtPlayerSearch = new TextBox { Location = new Point(15, 45), Width = 255 };
            Button btnExactPlayer = new Button { Text = "Exact Match", Location = new Point(15, 80), Size = new Size(122, 30) };
            Button btnPartialPlayer = new Button { Text = "Partial Match", Location = new Point(148, 80), Size = new Size(122, 30) };
            Button btnResetPlayers = new Button { Text = "Show All Players", Location = new Point(15, 120), Size = new Size(255, 30) };

            btnExactPlayer.Click += (s, e) => ExecuteSafe(() =>
            {
                var found = _playerService.SearchPlayer(txtPlayerSearch.Text);
                BindPlayersGrid(found != null ? new List<Player> { found } : new List<Player>());
            });

            btnPartialPlayer.Click += (s, e) => ExecuteSafe(() =>
            {
                BindPlayersGrid(_playerService.SearchPlayerByLetters(txtPlayerSearch.Text));
            });

            btnResetPlayers.Click += (s, e) => ExecuteSafe(RefreshPlayersGrid);

            grpSearch.Controls.AddRange(new Control[]
            {
                new Label { Text = "Player Name:", Location = new Point(15, 23), AutoSize = true },
                txtPlayerSearch, btnExactPlayer, btnPartialPlayer, btnResetPlayers
            });

            dgvPlayers = CreateStyledGrid(new Point(320, 22), new Size(620, 503));
            dgvPlayers.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    var row = dgvPlayers.Rows[e.RowIndex];
                    txtPlayerId.Text = row.Cells["Id"].Value?.ToString();
                    txtPlayerName.Text = row.Cells["Name"].Value?.ToString();
                    cmbPlayerPosition.Text = row.Cells["Position"].Value?.ToString();
                    if (int.TryParse(row.Cells["TeamId"].Value?.ToString(), out int tId))
                    {
                        cmbPlayerTeam.SelectedValue = tId;
                    }
                }
            };

            tab.Controls.AddRange(new Control[] { grpManage, grpSearch, dgvPlayers });
            return tab;
        }

        private TabPage CreateMatchesTab()
        {
            TabPage tab = new TabPage("Matches & Results") { BackColor = Color.WhiteSmoke };

            GroupBox grpRecord = new GroupBox
            {
                Text = "Record Match Result",
                Location = new Point(15, 15),
                Size = new Size(290, 260)
            };

            cmbHomeTeam = new ComboBox { Location = new Point(115, 30), Width = 155, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbAwayTeam = new ComboBox { Location = new Point(115, 65), Width = 155, DropDownStyle = ComboBoxStyle.DropDownList };
            numHomeGoals = new NumericUpDown { Location = new Point(115, 100), Width = 155, Minimum = 0, Maximum = 50 };
            numAwayGoals = new NumericUpDown { Location = new Point(115, 135), Width = 155, Minimum = 0, Maximum = 50 };

            Button btnRecordMatch = new Button
            {
                Text = "Record Match & Update Points",
                Location = new Point(15, 185),
                Size = new Size(255, 36),
                BackColor = Color.FromArgb(30, 140, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnRecordMatch.Click += (s, e) => ExecuteSafe(() =>
            {
                if (cmbHomeTeam.SelectedValue == null || cmbAwayTeam.SelectedValue == null)
                    throw new LeagueException("Please select both Home and Away teams.");

                int homeId = (int)cmbHomeTeam.SelectedValue;
                int awayId = (int)cmbAwayTeam.SelectedValue;
                _matchService.RecordMatch(homeId, awayId, (int)numHomeGoals.Value, (int)numAwayGoals.Value);
                numHomeGoals.Value = 0;
                numAwayGoals.Value = 0;
                RefreshAllData();
                MessageBox.Show("Match recorded and league standings updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            grpRecord.Controls.AddRange(new Control[]
            {
                new Label { Text = "Home Team:", Location = new Point(15, 33), AutoSize = true }, cmbHomeTeam,
                new Label { Text = "Away Team:", Location = new Point(15, 68), AutoSize = true }, cmbAwayTeam,
                new Label { Text = "Home Goals:", Location = new Point(15, 103), AutoSize = true }, numHomeGoals,
                new Label { Text = "Away Goals:", Location = new Point(15, 138), AutoSize = true }, numAwayGoals,
                btnRecordMatch
            });

            GroupBox grpDelete = new GroupBox
            {
                Text = "Manage Match History",
                Location = new Point(15, 285),
                Size = new Size(290, 145)
            };

            txtSelectedMatchId = new TextBox { Location = new Point(115, 32), Width = 155, ReadOnly = true, BackColor = Color.Gainsboro };
            Button btnDeleteMatch = new Button
            {
                Text = "Delete Selected Match",
                Location = new Point(15, 75),
                Size = new Size(255, 34),
                BackColor = Color.FromArgb(200, 55, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnDeleteMatch.Click += (s, e) => ExecuteSafe(() =>
            {
                if (!int.TryParse(txtSelectedMatchId.Text, out int id))
                    throw new LeagueException("Select a match from the table first.");

                _matchService.DeleteMatch(id);
                txtSelectedMatchId.Clear();
                RefreshMatchesGrid();
                MessageBox.Show("Match deleted (Note: League points were not reverted).", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            grpDelete.Controls.AddRange(new Control[]
            {
                new Label { Text = "Match ID:", Location = new Point(15, 35), AutoSize = true },
                txtSelectedMatchId, btnDeleteMatch
            });

            dgvMatches = CreateStyledGrid(new Point(320, 22), new Size(620, 503));
            dgvMatches.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    txtSelectedMatchId.Text = dgvMatches.Rows[e.RowIndex].Cells["Id"].Value?.ToString();
                }
            };

            tab.Controls.AddRange(new Control[] { grpRecord, grpDelete, dgvMatches });
            return tab;
        }

        private DataGridView CreateStyledGrid(Point location, Size size)
        {
            return new DataGridView
            {
                Location = location,
                Size = size,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false
            };
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(311, 280);
            this.Name = "MainForm";
            this.ResumeLayout(false);

        }

        private void RefreshAllData()
        {
            ExecuteSafe(() =>
            {
                RefreshTeamsGrid();
                RefreshTeamDropdowns();
                RefreshPlayersGrid();
                RefreshMatchesGrid();
            });
        }

        private void RefreshTeamsGrid()
        {
            dgvTeams.DataSource = null;
            dgvTeams.DataSource = _teamService.GetStandings();
        }

        private void RefreshTeamDropdowns()
        {
            var teams = _teamService.GetAllTeams();

            cmbPlayerTeam.DataSource = null;
            cmbPlayerTeam.DisplayMember = "Name";
            cmbPlayerTeam.ValueMember = "Id";
            cmbPlayerTeam.DataSource = new List<Team>(teams);

            cmbHomeTeam.DataSource = null;
            cmbHomeTeam.DisplayMember = "Name";
            cmbHomeTeam.ValueMember = "Id";
            cmbHomeTeam.DataSource = new List<Team>(teams);

            cmbAwayTeam.DataSource = null;
            cmbAwayTeam.DisplayMember = "Name";
            cmbAwayTeam.ValueMember = "Id";
            cmbAwayTeam.DataSource = new List<Team>(teams);
        }

        private void RefreshPlayersGrid()
        {
            BindPlayersGrid(_playerService.GetAllPlayers());
        }

        private void BindPlayersGrid(List<Player> players)
        {
            var teams = _teamService.GetAllTeams().ToDictionary(t => t.Id, t => t.Name);
            var displayList = players.Select(p => new
            {
                p.Id,
                p.Name,
                p.Position,
                p.TeamId,
                TeamName = teams.ContainsKey(p.TeamId) ? teams[p.TeamId] : "Unknown"
            }).ToList();

            dgvPlayers.DataSource = null;
            dgvPlayers.DataSource = displayList;
        }

        private void RefreshMatchesGrid()
        {
            var teams = _teamService.GetAllTeams().ToDictionary(t => t.Id, t => t.Name);
            var matches = _matchService.GetAllMatches();
            var displayList = matches.Select(m => new
            {
                m.Id,
                HomeTeam = teams.ContainsKey(m.HomeTeamId) ? teams[m.HomeTeamId] : $"Team #{m.HomeTeamId}",
                m.HomeGoals,
                m.AwayGoals,
                AwayTeam = teams.ContainsKey(m.AwayTeamId) ? teams[m.AwayTeamId] : $"Team #{m.AwayTeamId}"
            }).ToList();

            dgvMatches.DataSource = null;
            dgvMatches.DataSource = displayList;
        }

        private void ClearTeamInputs()
        {
            txtTeamId.Clear();
            txtTeamName.Clear();
            txtTeamPoints.Text = "0";
        }

        private void ClearPlayerInputs()
        {
            txtPlayerId.Clear();
            txtPlayerName.Clear();
            if (cmbPlayerPosition.Items.Count > 0) cmbPlayerPosition.SelectedIndex = 0;
        }

        private void ExecuteSafe(Action action)
        {
            try
            {
                action();
            }
            catch (LeagueException ex)
            {
                MessageBox.Show(ex.Message, "Validation Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
    }
}

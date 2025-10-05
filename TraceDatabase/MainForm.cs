using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // MySql.Data.dll 8.0.23.0
using System.Globalization;   // untuk Invariant


namespace TraceDatabase
{
    public partial class MainForm : Form
    {
        private MySqlConnection _conn;
        private string _host, _user, _pass;
        private string _selectedDb;

        public MainForm()
        {
            InitializeComponent();
            WireHandlers();
            ApplyMonoCjkFont();

        }

        private void WireHandlers()
        {
            btnConnect.Click += BtnConnectOrDisconnect_Click;
            btnSelectDb.Click += BtnSelectDb_Click;
            btnTrace.Click += BtnTrace_Click;

            btnSelectAll.Click += (s, e) => { rtbOutput.SelectAll(); rtbOutput.Focus(); };
            btnCopyAll.Click += (s, e) => { rtbOutput.SelectAll(); rtbOutput.Copy(); };
            btnClear.Click += (s, e) => { rtbOutput.Clear(); };

            SetUiStates(false, false);
        }

        // Build connection string (read Port from txtPort)
        private string BuildConnStr(string host, string user, string pass, string db = null)
        {
            uint port = 3306;
            if (uint.TryParse(txtPort.Text.Trim(), out var p) && p > 0) port = p;

            var csb = new MySqlConnectionStringBuilder
            {
                Server = host,
                Port = port,
                UserID = user,
                Password = pass,
                SslMode = MySqlSslMode.None,
                CharacterSet = UseGbk ? "gbk" : "utf8mb4",   // <-- di sini
                AllowPublicKeyRetrieval = true
            };
            if (!string.IsNullOrWhiteSpace(db))
                csb.Database = db;
            return csb.ConnectionString;
        }


        private void SetUiStates(bool connected, bool dbSelected)
        {
            // kekal nampak, enable ikut status
            gbDbSelect.Visible = true;
            cbDatabases.Enabled = connected;
            btnSelectDb.Enabled = connected;

            gbTrace.Visible = true;
            txtNpcActionId.Enabled = dbSelected;
            btnTrace.Enabled = dbSelected;

            btnConnect.Text = connected ? "Disconnect" : "Connect";

            txtHost.Enabled = !connected;
            txtPort.Enabled = !connected;
            txtUser.Enabled = !connected;
            txtPass.Enabled = !connected;

            var portText = txtPort.Text.Trim();
            lblConnStatus.Text = connected
                ? (dbSelected
                    ? $"Status: Connected to {_selectedDb} on {_host}:{(string.IsNullOrWhiteSpace(portText) ? "3306" : portText)}"
                    : $"Status: Connected to server {_host}:{(string.IsNullOrWhiteSpace(portText) ? "3306" : portText)} (no DB selected)")
                : "Status: Not connected";
        }

        // Toggle connect/disconnect
        private void BtnConnectOrDisconnect_Click(object sender, EventArgs e)
        {
            if (_conn != null && _conn.State == ConnectionState.Open)
            {
                try { _conn?.Close(); } catch { }
                _conn?.Dispose();
                _conn = null;
                _selectedDb = null;
                cbDatabases.DataSource = null;
                SetUiStates(false, false);
                return;
            }

            _host = txtHost.Text.Trim();
            _user = txtUser.Text.Trim();
            _pass = txtPass.Text;

            if (string.IsNullOrWhiteSpace(_host) || string.IsNullOrWhiteSpace(_user))
            {
                MessageBox.Show("Host/User required.");
                return;
            }

            try
            {
                _conn?.Dispose();
                _conn = new MySqlConnection(BuildConnStr(_host, _user, _pass));
                _conn.Open();
                InitSessionEncoding(); // <-- tambah baris ni

                using var cmd = _conn.CreateCommand();
                cmd.CommandText = "SHOW DATABASES";
                using var rd = cmd.ExecuteReader();
                var list = new List<string>();
                while (rd.Read())
                {
                    var db = rd.GetString(0);
                    if (!new[] { "information_schema", "mysql", "performance_schema", "sys" }
                        .Contains(db, StringComparer.OrdinalIgnoreCase))
                        list.Add(db);
                }
                cbDatabases.DataSource = list;

                _selectedDb = null;
                SetUiStates(true, false);
            }
            catch (Exception ex)
            {
                _conn = null;
                MessageBox.Show("Connect failed: " + ex.Message);
                SetUiStates(false, false);
            }
        }

        private void BtnSelectDb_Click(object sender, EventArgs e)
        {
            if (_conn == null || _conn.State != ConnectionState.Open)
            {
                MessageBox.Show("Connect to server first.");
                return;
            }
            var db = cbDatabases.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(db))
            {
                MessageBox.Show("Please select a database.");
                return;
            }

            try
            {
                _conn.Dispose();
                _conn = new MySqlConnection(BuildConnStr(_host, _user, _pass, db));
                _conn.Open();
                InitSessionEncoding(); // <-- tambah baris ni

                _selectedDb = db;
                SetUiStates(true, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Select DB failed: " + ex.Message);
                SetUiStates(true, false);
            }
        }

        private void BtnTrace_Click(object sender, EventArgs e)
        {
            if (_conn == null || _conn.State != ConnectionState.Open || string.IsNullOrWhiteSpace(_selectedDb))
            {
                MessageBox.Show("Connect & select database first.");
                return;
            }
            if (!int.TryParse(txtNpcActionId.Text.Trim(), out var rootId) || rootId <= 0)
            {
                MessageBox.Show("Invalid NPC Action ID.");
                return;
            }

            rtbOutput.Clear();
            try
            {
                var sql = TraceActionsPhpStyle(rootId);
                rtbOutput.Text = sql.Length == 0 ? "-- No data found" : sql;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Trace failed: " + ex.Message);
            }
        }

        // ===== PHP-style trace: habiskan main chain (id_next*) dulu, kemudian sub (types + id_nextfail). Akhir sekali append cq_task =====
        private string TraceActionsPhpStyle(int startId)
        {
            var cols = GetColumns("cq_action");
            if (cols.Count == 0) throw new Exception("Table cq_action not found.");

            var hasIdNext = cols.Any(c => c.Equals("id_next", StringComparison.OrdinalIgnoreCase));
            var hasIdNextFail = cols.Any(c => c.Equals("id_nextfail", StringComparison.OrdinalIgnoreCase));
            var moreNextCols = cols.Where(c => c.StartsWith("id_next", StringComparison.OrdinalIgnoreCase)
                                             && !c.Equals("id_next", StringComparison.OrdinalIgnoreCase)
                                             && !c.Equals("id_nextfail", StringComparison.OrdinalIgnoreCase))
                                    .ToList();

            var traceTypes = new HashSet<string>(StringComparer.Ordinal)
            { "0102","2012","0122","0188","1412","0134","2020","8000","8001","8002","8003","8005","8006" };

            var visited = new HashSet<long>();
            var visitOrder = new List<long>(); // order untuk cq_task
            var queued = new HashSet<long>();
            var mainQ = new Queue<long>(); // id_next priority
            var auxQ = new Queue<long>(); // sub (types & id_nextfail)

            void EnqMain(long x) { if (x > 0 && !visited.Contains(x) && queued.Add(x)) mainQ.Enqueue(x); }
            void EnqAux(long x) { if (x > 0 && !visited.Contains(x) && queued.Add(x)) auxQ.Enqueue(x); }

            bool Exists(long x)
            {
                using var cmd = _conn.CreateCommand();
                cmd.CommandText = "SELECT 1 FROM `cq_action` WHERE `id`=@i LIMIT 1";
                cmd.Parameters.AddWithValue("@i", x);
                return cmd.ExecuteScalar() != null;
            }

            EnqMain(startId);

            var sb = new StringBuilder();
            sb.AppendLine("-- Generated by TraceDatabase");
            sb.AppendLine($"-- Root ID: {startId}");

            bool lastDequeuedWasMain = true;

            while (mainQ.Count > 0 || auxQ.Count > 0)
            {
                bool fromMain = mainQ.Count > 0;
                var id = fromMain ? mainQ.Dequeue() : auxQ.Dequeue();

                // Selit baris kosong bila mula proses sub-chain
                if (!fromMain && lastDequeuedWasMain)
                    sb.AppendLine();

                lastDequeuedWasMain = fromMain;

                if (!visited.Add(id)) continue;
                visitOrder.Add(id);

                var row = GetRowById("cq_action", "id", id);
                if (row == null) continue;

                // Output: REPLACE VALUES (ikut order kolum sebenar jadual)
                sb.AppendLine(BuildReplaceSql("cq_action", cols, row));

                // --- MAIN: id_next + id_next* lain ---
                if (hasIdNext && row.TryGetValue("id_next", out var vNext) && vNext != null
                    && long.TryParse(Convert.ToString(vNext), out var idNext) && idNext > 0 && Exists(idNext))
                    EnqMain(idNext);

                foreach (var c in moreNextCols)
                {
                    if (!row.TryGetValue(c, out var v) || v == null) continue;
                    if (long.TryParse(Convert.ToString(v), out var n) && n > 0 && Exists(n))
                        EnqMain(n);
                }

                // --- AUX: id_nextfail ---
                if (hasIdNextFail && row.TryGetValue("id_nextfail", out var vFail) && vFail != null
                    && long.TryParse(Convert.ToString(vFail), out var idFail) && idFail > 0 && Exists(idFail))
                    EnqAux(idFail);

                // --- AUX: type-based click action ikut PHP snippet ---
                var typeStr = GetTypeAsFourDigits(row, "type");
                var param = row.TryGetValue("param", out var pv) && pv != null ? Convert.ToString(pv) ?? "" : "";

                if (traceTypes.Contains(typeStr))
                {
                    if (typeStr == "0122")
                    {
                        foreach (var tok in SplitWs(param))
                            if (long.TryParse(tok, out var n) && n > 0 && Exists(n)) EnqAux(n);
                    }
                    else if (typeStr == "1412" || typeStr == "8000" || typeStr == "8001" ||
                             typeStr == "8002" || typeStr == "8003" || typeStr == "8005" || typeStr == "8006")
                    {
                        var tok = param.Trim();
                        if (long.TryParse(tok, out var n) && n > 0 && Exists(n)) EnqAux(n);
                    }
                    else if (typeStr == "2020")
                    {
                        var parts = SplitWs(param).ToList();
                        if (parts.Count >= 6 && long.TryParse(parts[5], out var n) && n > 0 && Exists(n))
                            EnqAux(n);
                    }
                    else if (typeStr == "2012")
                    {
                        var parts = SplitWs(param).ToList();
                        if (parts.Count >= 2 && long.TryParse(parts[1], out var n) && n > 0 && Exists(n))
                            EnqAux(n);
                    }
                    else if (typeStr == "0188")
                    {
                        foreach (var entry in (param ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            var parts = SplitWs(entry).ToList();
                            if (parts.Count >= 3 && long.TryParse(parts[2], out var n) && n > 0 && Exists(n))
                                EnqAux(n);
                        }
                    }
                    else if (typeStr == "0134")
                    {
                        var parts = SplitWs(param).ToList();
                        if (parts.Count >= 1 && long.TryParse(parts[0], out var n) && n > 0 && Exists(n))
                            EnqAux(n);
                    }
                    else
                    {
                        var m = Regex.Match(param ?? "", @"(\d{6,})$");
                        if (m.Success && long.TryParse(m.Groups[1].Value, out var n) && n > 0 && Exists(n))
                            EnqAux(n);
                    }
                }
            }

            // ===== Append cq_task di bawah ikut turutan visitOrder =====
            var taskCols = GetColumns("cq_task"); // ikut order sebenar jadual
            if (taskCols.Count > 0)
            {
                bool firstTask = true;
                foreach (var id in visitOrder)
                {
                    var trow = GetRowById("cq_task", "id", id);
                    if (trow == null) continue;

                    if (firstTask)
                    {
                        sb.AppendLine();
                        sb.AppendLine("-- Related cq_task rows");
                        firstTask = false;
                    }

                    sb.AppendLine(BuildInsertSqlNoColumns("cq_task", taskCols, trow));
                }
            }

            return sb.ToString();
        }

        // === DB helpers ===

        // Kekalkan order kolum (untuk VALUES tanpa senarai kolum)
        private List<string> GetColumns(string table)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = $"SHOW COLUMNS FROM `{table}`";
            var list = new List<string>();
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
                list.Add(rd.GetString("Field"));
            return list;
        }

        private Dictionary<string, object> GetRowById(string table, string key, long id)
        {
            var cols = GetColumnsWithType(table);

            // bina SELECT list: text columns => CONVERT(CAST(col AS BINARY) USING gbk)
            var exprs = cols.Select(c =>
            {
                string col = "`" + c.Name + "`";
                if (IsTextualType((c.Type ?? "").ToLowerInvariant()))
                    return "CONVERT(CAST(" + col + " AS BINARY) USING gbk) AS " + col;
                return col;
            });
            string selectList = string.Join(", ", exprs);

            using (var cmd = _conn.CreateCommand())
            {
                cmd.CommandText = "SELECT " + selectList + " FROM `" + table + "` WHERE `" + key + "`=@id LIMIT 1";
                cmd.Parameters.AddWithValue("@id", id);
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    var dict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                    for (int i = 0; i < rd.FieldCount; i++)
                        dict[rd.GetName(i)] = rd.IsDBNull(i) ? null : rd.GetValue(i);
                    return dict;
                }
            }
        }


        // ===== SQL builders =====

        // REPLACE ... VALUES (...) tanpa column list (ikut order jadual)
        private string BuildReplaceSql(string table, List<string> cols, Dictionary<string, object> row)
        {
            var vals = cols.Select(c => SqlLiteral(row.ContainsKey(c) ? row[c] : null));
            return $"REPLACE INTO `{table}` VALUES ({string.Join(", ", vals)});";
        }

        // INSERT ... VALUES (...) tanpa column list (untuk cq_task)
        private string BuildInsertSqlNoColumns(string table, List<string> cols, Dictionary<string, object> row)
        {
            var vals = cols.Select(c => SqlLiteral(row.ContainsKey(c) ? row[c] : null));
            return $"REPLACE INTO `{table}` VALUES ({string.Join(", ", vals)});";
        }

        private string SqlLiteral(object v)
        {
            if (v == null || v == DBNull.Value) return "NULL";

            switch (Type.GetTypeCode(v.GetType()))
            {
                case TypeCode.Boolean:
                    return (bool)v ? "1" : "0";
                case TypeCode.Byte:
                case TypeCode.SByte:
                case TypeCode.Int16:
                case TypeCode.UInt16:
                case TypeCode.Int32:
                case TypeCode.UInt32:
                case TypeCode.Int64:
                case TypeCode.UInt64:
                case TypeCode.Decimal:
                case TypeCode.Double:
                case TypeCode.Single:
                    return Convert.ToString(v, CultureInfo.InvariantCulture);
                case TypeCode.DateTime:
                    return "'" + ((DateTime)v).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + "'";
                default:
                    string s = v.ToString() ?? "";
                    // kekalkan CJK; escape asas
                    s = s.Replace("\\", "\\\\").Replace("'", "\\'");
                    return "'" + s + "'";
            }
        }

       

        // === misc helpers ===
        private string GetTypeAsFourDigits(Dictionary<string, object> row, string key)
        {
            if (!row.TryGetValue(key, out var v) || v == null) return "";
            var str = Convert.ToString(v)?.Trim() ?? "";
            if (int.TryParse(str, out var num)) return num.ToString("D4");
            if (str.Length == 4 && str.All(char.IsDigit)) return str;
            var digits = new string(str.Where(char.IsDigit).ToArray());
            if (digits.Length >= 4) return digits[^4..];
            return digits;
        }

        private IEnumerable<string> SplitWs(string input)
            => (input ?? "").Split((char[])null, StringSplitOptions.RemoveEmptyEntries);


        private bool UseGbk
        {
            get
            {
                var chk = this.Controls.Find("chkUseGbk", true).FirstOrDefault() as CheckBox;
                return chk != null && chk.Checked;
            }
        }

        private void InitSessionEncoding()
        {
            try
            {
                using var cmd = _conn.CreateCommand();
                cmd.CommandText = UseGbk ? "SET NAMES gbk" : "SET NAMES utf8mb4";
                cmd.ExecuteNonQuery();

                // Optional (kadang berguna pada tools lama)
                try
                {
                    cmd.CommandText = UseGbk ? "SET character_set_results=gbk" : "SET character_set_results=utf8mb4";
                    cmd.ExecuteNonQuery();
                }
                catch { /* ignore */ }
            }
            catch
            {
                // fallback ke utf8mb4 kalau gbk tak tersedia
                try { using var cmd = _conn.CreateCommand(); cmd.CommandText = "SET NAMES utf8mb4"; cmd.ExecuteNonQuery(); } catch { }
            }
        }

        // di MainForm.cs (atas GetColumns / DB helpers)
        private List<(string Name, string Type)> GetColumnsWithType(string table)
        {
            var list = new List<(string, string)>();
            using (var cmd = _conn.CreateCommand())
            {
                cmd.CommandText = "SHOW COLUMNS FROM `" + table + "`";
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        string name = rd.GetString(0); // Field
                        string type = rd.GetString(1); // Type e.g. varchar(255)
                        list.Add((name, type));
                    }
                }
            }
            return list;
        }

        private static bool IsTextualType(string mysqlTypeLower)
        {
            // cukup untuk cq_action/cq_task (EO)
            return mysqlTypeLower.Contains("char") || mysqlTypeLower.Contains("text");
        }

        private void ApplyMonoCjkFont()
        {
            // Matikan auto-fallback supaya tak campur-campur font
            rtbOutput.LanguageOption &= ~RichTextBoxLanguageOptions.DualFont;
            rtbOutput.LanguageOption &= ~RichTextBoxLanguageOptions.AutoFont;
            rtbOutput.LanguageOption &= ~RichTextBoxLanguageOptions.AutoFontSizeAdjust;

            // Editor feel
            rtbOutput.WordWrap = false;
            rtbOutput.ScrollBars = RichTextBoxScrollBars.Both;
            rtbOutput.DetectUrls = false;

            // Cuba pilih font mono CJK terbaik yang ada di mesin
            var candidates = new[] {
        "SimSun",                 // fixed-pitch CN (ok)
    };

            foreach (var name in candidates)
            {
                try
                {
                    using var t = new System.Drawing.Font(name, 10f);
                    if (t.Name == name) { rtbOutput.Font = new System.Drawing.Font(name, 10f); return; }
                }
                catch { /* try next */ }
            }
        }

    }
}

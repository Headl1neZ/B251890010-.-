using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TechNest
{
    public partial class Form1 : Form
    {
        // ===== Тохиргоо =====
        string server = "";
        const string DB = "TechNestDB";
        string[] servers = { @"DESKTOP-3PD2I45\SQLEXPRESS", ".", @"(localdb)\MSSQLLocalDB" };

        // Бараа + ангиллын зураг, нэр хамт авах баганууд
        const string PRODUCT_COLUMNS = " p.*, ISNULL(p.Image, c.Image) AS Pic, c.Name AS CatName FROM Products p JOIN Categories c ON c.Code = p.Cat ";

        // ===== Програмын төлөв =====
        Dictionary<int, int> cart = new Dictionary<int, int>();   // барааны Id → тоо
        List<int> wish = new List<int>();
        List<int> compare = new List<int>();
        int currentId = 0;

        // Нэвтэрсэн хэрэглэгч (userId = 0 бол нэвтрээгүй)
        int userId = 0;
        string userName = "", userEmail = "", userPhone = "", userAddress = "";
        bool isAdmin = false;

        // Жагсаалтын нөхцөл
        string listWhere = "1 = 1";
        string listSearch = "";
        bool loading = false;

        // Админы барааны хүснэгт
        SqlDataAdapter adapter;
        DataTable adminProducts;

        public Form1()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                Connect();
                CreateDatabase();
                LoadCategoryImages();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Өгөгдлийн санд холбогдож чадсангүй.\n\n" + ex.Message, "MSSQL");
                Close();
                return;
            }
            cmbSort.SelectedIndex = 0;
            cmbPay.SelectedIndex = 0;
            cmbCService.SelectedIndex = 0;
            BuildPcBuild();
            LoadNews();
            UpdateNav();
            ShowHome();
        }

        // ================= ӨГӨГДЛИЙН САН =================

        string ConnectionString(string database)
        {
            return "Server=" + server + ";Database=" + database + ";Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=8";
        }

        // Ажиллаж буй SQL Server-ийг олно
        void Connect()
        {
            string errors = "";
            foreach (string s in servers)
            {
                server = s;
                try
                {
                    SqlConnection con = new SqlConnection(ConnectionString("master"));
                    con.Open();
                    con.Close();
                    return;
                }
                catch (Exception ex)
                {
                    errors += s + " → " + ex.Message + "\n";
                }
            }
            throw new Exception("SQL Server олдсонгүй:\n" + errors);
        }

        // TechNestDB байхгүй бол TechNestDB.sql скриптийг ажиллуулна
        void CreateDatabase()
        {
            SqlConnection con = new SqlConnection(ConnectionString("master"));
            con.Open();
            SqlCommand check = new SqlCommand("SELECT DB_ID('" + DB + "')", con);
            if (check.ExecuteScalar() == DBNull.Value)
            {
                string script = File.ReadAllText(Path.Combine(Application.StartupPath, "TechNestDB.sql"));
                script = script.Replace("\r\n", "\n");
                string[] batches = script.Split(new string[] { "\nGO\n" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string batch in batches)
                {
                    if (batch.Trim() == "" || batch.Trim() == "GO") continue;
                    SqlCommand cmd = new SqlCommand(batch, con);
                    cmd.CommandTimeout = 120;
                    cmd.ExecuteNonQuery();
                }
            }
            con.Close();
        }

        // Зураггүй ангилалд Images/<Code>.png файлыг оруулна
        void LoadCategoryImages()
        {
            string folder = Path.Combine(Application.StartupPath, "Images");
            if (!Directory.Exists(folder)) return;
            foreach (string file in Directory.GetFiles(folder, "*.png"))
            {
                string code = Path.GetFileNameWithoutExtension(file);
                Exec("UPDATE Categories SET Image = @p0 WHERE Code = @p1 AND Image IS NULL", File.ReadAllBytes(file), code);
            }
        }

        // @p0, @p1 ... параметртэй команд үүсгэнэ
        SqlCommand MakeCommand(string sql, SqlConnection con, object[] values)
        {
            SqlCommand cmd = new SqlCommand(sql, con);
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] == null) cmd.Parameters.AddWithValue("@p" + i, DBNull.Value);
                else cmd.Parameters.AddWithValue("@p" + i, values[i]);
            }
            return cmd;
        }

        // SELECT → хүснэгт
        DataTable Query(string sql, params object[] values)
        {
            SqlConnection con = new SqlConnection(ConnectionString(DB));
            SqlDataAdapter da = new SqlDataAdapter(MakeCommand(sql, con, values));
            DataTable table = new DataTable();
            da.Fill(table);
            return table;
        }

        // SELECT → нэг утга
        object Scalar(string sql, params object[] values)
        {
            SqlConnection con = new SqlConnection(ConnectionString(DB));
            con.Open();
            object result = MakeCommand(sql, con, values).ExecuteScalar();
            con.Close();
            return result;
        }

        // INSERT, UPDATE, DELETE
        void Exec(string sql, params object[] values)
        {
            SqlConnection con = new SqlConnection(ConnectionString(DB));
            con.Open();
            MakeCommand(sql, con, values).ExecuteNonQuery();
            con.Close();
        }

        // ================= ТУСЛАХ ФУНКЦУУД =================

        string Money(object value)
        {
            return Convert.ToDecimal(value).ToString("N0") + "₮";
        }

        Image ToImage(object value)
        {
            if (value == DBNull.Value || value == null) return null;
            return Image.FromStream(new MemoryStream((byte[])value));
        }

        // Нууц үгийг SHA-256 болгоно (SQL-ийн HASHBYTES-тэй ижил)
        string Hash(string text)
        {
            SHA256 sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.Unicode.GetBytes(text));
            return BitConverter.ToString(bytes).Replace("-", "");
        }

        void Go(TabPage page)
        {
            tabMain.SelectedTab = page;
        }

        void UpdateNav()
        {
            int count = 0;
            foreach (int qty in cart.Values) count += qty;
            btnNavCart.Text = "Сагс (" + count + ")";
            btnNavWish.Text = "♡ Хадгалсан (" + wish.Count + ")";
            btnNavCompare.Text = "⇄ Харьцуулах (" + compare.Count + ")";
            if (userId == 0) btnNavUser.Text = "Нэвтрэх";
            else btnNavUser.Text = userName;
            btnNavAdmin.Visible = isAdmin;
        }

        void ClearPanel(FlowLayoutPanel panel)
        {
            while (panel.Controls.Count > 0) panel.Controls[0].Dispose();
        }

        // ================= БАРААНЫ КАРТ =================

        ProductCard CreateCard(DataRow r)
        {
            int id = (int)r["Id"];
            ProductCard card = new ProductCard();
            card.picImage.Image = ToImage(r["Pic"]);
            card.lblName.Text = r["Name"].ToString();
            card.lblRate.Text = "★ " + r["Rating"] + "    " + r["Brand"];
            card.lblPrice.Text = Money(r["Price"]);
            card.lblOld.Text = "";
            if (r["OldPrice"] != DBNull.Value)
            {
                card.lblOld.Text = Money(r["OldPrice"]);
                card.lblDiscount.Text = "-" + Math.Round((1 - (decimal)r["Price"] / (decimal)r["OldPrice"]) * 100) + "%";
                card.lblDiscount.Visible = true;
            }
            if (wish.Contains(id)) card.btnWish.Text = "♥";

            // Аль барааных болохыг Tag-д хадгална
            card.picImage.Tag = id;
            card.lblName.Tag = id;
            card.btnCart.Tag = id;
            card.btnWish.Tag = id;
            card.btnCompare.Tag = id;

            card.picImage.Click += Card_Click;
            card.lblName.Click += Card_Click;
            card.btnCart.Click += CardCart_Click;
            card.btnWish.Click += CardWish_Click;
            card.btnCompare.Click += CardCompare_Click;
            return card;
        }

        void ShowCards(FlowLayoutPanel panel, DataTable table)
        {
            panel.SuspendLayout();
            ClearPanel(panel);
            foreach (DataRow r in table.Rows)
                panel.Controls.Add(CreateCard(r));
            panel.ResumeLayout();
        }

        private void Card_Click(object sender, EventArgs e)
        {
            ShowDetail((int)((Control)sender).Tag);
        }

        private void CardCart_Click(object sender, EventArgs e)
        {
            AddToCart((int)((Button)sender).Tag, 1, true);
        }

        private void CardWish_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (ToggleWish((int)b.Tag)) b.Text = "♥";
            else b.Text = "♡";
        }

        private void CardCompare_Click(object sender, EventArgs e)
        {
            AddCompare((int)((Button)sender).Tag);
        }

        // ================= ЦЭС, НҮҮР ХУУДАС =================

        private void Menu_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            string tag = b.Tag.ToString();
            if (tag == "home") ShowHome();
            else if (tag == "all") ShowList("Бүх бараа", "1 = 1");
            else if (tag == "promo") ShowList("Урамшуулалтай бараа", "p.OldPrice IS NOT NULL");
            else if (tag == "build") Go(tpBuild);
            else if (tag == "info") Go(tpInfo);
            else ShowList(b.Text, "p.Cat = '" + tag + "'");
        }

        void ShowHome()
        {
            ShowCards(flowSale, Query("SELECT TOP 4" + PRODUCT_COLUMNS + "WHERE p.OldPrice IS NOT NULL ORDER BY p.Id"));
            ShowCards(flowNew, Query("SELECT TOP 4" + PRODUCT_COLUMNS + "ORDER BY p.Id DESC"));
            Go(tpHome);
        }

        private void lblLogo_Click(object sender, EventArgs e)
        {
            ShowHome();
        }

        private void lblBanner_Click(object sender, EventArgs e)
        {
            ShowList("Урамшуулалтай бараа", "p.OldPrice IS NOT NULL");
        }

        // ================= БАРААНЫ ЖАГСААЛТ, ШҮҮЛТ, ХАЙЛТ =================

        void ShowList(string title, string where)
        {
            lblListTitle.Text = title;
            listWhere = where;
            loading = true;
            cmbBrand.Items.Clear();
            cmbBrand.Items.Add("Бүх брэнд");
            DataTable brands = Query("SELECT DISTINCT p.Brand FROM Products p WHERE " + listWhere + " ORDER BY p.Brand", listSearch);
            foreach (DataRow r in brands.Rows)
                cmbBrand.Items.Add(r["Brand"].ToString());
            cmbBrand.SelectedIndex = 0;
            numMax.Value = 0;
            loading = false;
            DrawList();
            Go(tpList);
        }

        void DrawList()
        {
            string sql = "SELECT" + PRODUCT_COLUMNS + "WHERE " + listWhere;
            if (cmbBrand.SelectedIndex > 0) sql += " AND p.Brand = @p1";
            if (numMax.Value > 0) sql += " AND p.Price <= @p2";
            if (cmbSort.SelectedIndex == 1) sql += " ORDER BY p.Price";
            else if (cmbSort.SelectedIndex == 2) sql += " ORDER BY p.Price DESC";
            else if (cmbSort.SelectedIndex == 3) sql += " ORDER BY p.Rating DESC";
            else sql += " ORDER BY p.Id";

            DataTable table = Query(sql, listSearch, cmbBrand.Text, numMax.Value);
            lblCount.Text = table.Rows.Count + " бараа";
            if (numMax.Value == 0) lblCount.Text += "   (дээд үнэ 0 = хязгааргүй)";
            ShowCards(flowList, table);
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (!loading && tabMain.SelectedTab == tpList) DrawList();
        }

        void Search()
        {
            listSearch = "%" + txtSearch.Text.Trim() + "%";
            ShowList("Хайлт: " + txtSearch.Text.Trim(), "(p.Name LIKE @p0 OR p.Brand LIKE @p0 OR p.Specs LIKE @p0)");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Search();
            }
        }

        // ================= БАРААНЫ ДЭЛГЭРЭНГҮЙ =================

        void ShowDetail(int id)
        {
            currentId = id;
            DataRow r = Query("SELECT" + PRODUCT_COLUMNS + "WHERE p.Id = @p0", id).Rows[0];
            picDetail.Image = ToImage(r["Pic"]);
            lblDName.Text = r["Name"].ToString();

            string stock = "Дууссан";
            if ((int)r["Stock"] > 0) stock = "Үлдэгдэл: " + r["Stock"];
            lblDInfo.Text = r["Brand"] + "   •   ★ " + r["Rating"] + "   •   " + r["CatName"] + "   •   " + stock;

            lblDPrice.Text = Money(r["Price"]);
            lblDOld.Text = "";
            if (r["OldPrice"] != DBNull.Value) lblDOld.Text = Money(r["OldPrice"]);

            string specs = r["Specs"].ToString().Replace("\r", "").Replace("\n", "\r\n• ");
            txtDDesc.Text = r["Descr"] + "\r\n\r\nҮзүүлэлт:\r\n• " + specs;
            numQty.Value = 1;

            if (wish.Contains(id)) btnDWish.Text = "♥ Хадгалсан";
            else btnDWish.Text = "♡ Хадгалах";

            ShowCards(flowSimilar, Query("SELECT TOP 5" + PRODUCT_COLUMNS + "WHERE p.Cat = @p0 AND p.Id <> @p1", r["Cat"], id));
            Go(tpDetail);
        }

        private void btnDCart_Click(object sender, EventArgs e)
        {
            AddToCart(currentId, (int)numQty.Value, true);
        }

        private void btnDWish_Click(object sender, EventArgs e)
        {
            if (ToggleWish(currentId)) btnDWish.Text = "♥ Хадгалсан";
            else btnDWish.Text = "♡ Хадгалах";
        }

        private void btnDCompare_Click(object sender, EventArgs e)
        {
            AddCompare(currentId);
        }

        // ================= ХАДГАЛСАН, ХАРЬЦУУЛАХ =================

        // Хадгалсан бол хасна, хадгалаагүй бол нэмнэ. Одоо хадгалсан эсэхийг буцаана.
        bool ToggleWish(int id)
        {
            if (wish.Contains(id)) wish.Remove(id);
            else wish.Add(id);
            UpdateNav();
            return wish.Contains(id);
        }

        string IdList(List<int> ids)
        {
            string text = "";
            foreach (int id in ids)
            {
                if (text != "") text += ",";
                text += id;
            }
            return text;
        }

        private void btnNavWish_Click(object sender, EventArgs e)
        {
            if (wish.Count == 0) ShowList("Хадгалсан бараа", "1 = 0");
            else ShowList("Хадгалсан бараа", "p.Id IN (" + IdList(wish) + ")");
        }

        void AddCompare(int id)
        {
            if (!compare.Contains(id))
            {
                if (compare.Count == 4) compare.RemoveAt(0);
                compare.Add(id);
            }
            UpdateNav();
            ShowCompare();
        }

        void AddCompareRow(DataTable table, string title, string column)
        {
            object[] values = new object[5];
            values[0] = title;
            for (int i = 0; i < table.Rows.Count; i++)
                values[i + 1] = table.Rows[i][column].ToString().Replace("\n", "\r\n");
            dgvCompare.Rows.Add(values);
        }

        void ShowCompare()
        {
            dgvCompare.Rows.Clear();
            DataGridViewColumn[] columns = { colCmp1, colCmp2, colCmp3, colCmp4 };
            foreach (DataGridViewColumn c in columns) c.Visible = false;

            if (compare.Count > 0)
            {
                DataTable t = Query(@"SELECT p.Name, FORMAT(p.Price, 'N0') + N'₮' AS Price, p.Brand, N'★ ' + CAST(p.Rating AS NVARCHAR(10)) AS Rating,
                                      c.Name AS CatName, p.Stock, p.Specs, p.Descr
                                      FROM Products p JOIN Categories c ON c.Code = p.Cat WHERE p.Id IN (" + IdList(compare) + ")");
                for (int i = 0; i < t.Rows.Count; i++)
                {
                    columns[i].HeaderText = t.Rows[i]["Name"].ToString();
                    columns[i].Visible = true;
                }
                AddCompareRow(t, "Үнэ", "Price");
                AddCompareRow(t, "Брэнд", "Brand");
                AddCompareRow(t, "Үнэлгээ", "Rating");
                AddCompareRow(t, "Ангилал", "CatName");
                AddCompareRow(t, "Үлдэгдэл", "Stock");
                AddCompareRow(t, "Үзүүлэлт", "Specs");
                AddCompareRow(t, "Тайлбар", "Descr");
            }
            Go(tpCompare);
        }

        private void btnNavCompare_Click(object sender, EventArgs e)
        {
            ShowCompare();
        }

        private void btnCompareClear_Click(object sender, EventArgs e)
        {
            compare.Clear();
            UpdateNav();
            ShowCompare();
        }

        // ================= PC BUILD =================

        // ComboBox бүрийн Tag-д эд ангийн код байна (designer дээр)
        void BuildPcBuild()
        {
            foreach (Control c in tlpBuild.Controls)
            {
                ComboBox cmb = c as ComboBox;
                if (cmb == null) continue;
                cmb.DisplayMember = "Txt";
                cmb.ValueMember = "Id";
                cmb.DataSource = Query(@"SELECT 0 AS Id, N'— Сонгоно уу —' AS Txt, CAST(0 AS DECIMAL(12,0)) AS Price
                                         UNION ALL
                                         SELECT Id, Name + N'  —  ' + FORMAT(Price, 'N0') + N'₮', Price FROM Products WHERE Part = @p0", cmb.Tag);
            }
            lblBuildTotal.Text = "Нийт: 0₮";
        }

        private void Build_Changed(object sender, EventArgs e)
        {
            decimal total = 0;
            foreach (Control c in tlpBuild.Controls)
            {
                ComboBox cmb = c as ComboBox;
                if (cmb != null && cmb.SelectedIndex > 0)
                    total += Convert.ToDecimal(((DataRowView)cmb.SelectedItem)["Price"]);
            }
            lblBuildTotal.Text = "Нийт: " + Money(total);
        }

        private void btnBuildCart_Click(object sender, EventArgs e)
        {
            int added = 0;
            foreach (Control c in tlpBuild.Controls)
            {
                ComboBox cmb = c as ComboBox;
                if (cmb != null && cmb.SelectedIndex > 0)
                {
                    AddToCart((int)cmb.SelectedValue, 1, false);
                    added++;
                }
            }
            if (added == 0) MessageBox.Show("Эд анги сонгоогүй байна.");
            else ShowCart();
        }

        // ================= САГС =================

        void AddToCart(int id, int qty, bool showMessage)
        {
            DataRow r = Query("SELECT Name, Stock FROM Products WHERE Id = @p0", id).Rows[0];
            int stock = (int)r["Stock"];
            int have = 0;
            if (cart.ContainsKey(id)) have = cart[id];

            if (have + qty > stock)
            {
                MessageBox.Show("«" + r["Name"] + "» барааны үлдэгдэл хүрэлцэхгүй байна (үлдэгдэл: " + stock + ").");
                return;
            }
            cart[id] = have + qty;
            UpdateNav();
            if (showMessage) MessageBox.Show("Сагсанд нэмэгдлээ.", "ТехНест");
        }

        decimal CartTotal()
        {
            decimal total = 0;
            foreach (int id in cart.Keys)
                total += Convert.ToDecimal(Scalar("SELECT Price FROM Products WHERE Id = @p0", id)) * cart[id];
            return total;
        }

        void ShowCart()
        {
            dgvCart.Rows.Clear();
            foreach (int id in cart.Keys)
            {
                DataRow r = Query("SELECT Name, Price FROM Products WHERE Id = @p0", id).Rows[0];
                decimal price = (decimal)r["Price"];
                dgvCart.Rows.Add(id, r["Name"], Money(price), cart[id], Money(price * cart[id]));
            }
            lblCartTotal.Text = "Нийт: " + Money(CartTotal());
            if (userId != 0 && txtAddress.Text == "") txtAddress.Text = userAddress;
            if (userId != 0 && txtPhone.Text == "") txtPhone.Text = userPhone;
            Go(tpCart);
        }

        private void btnNavCart_Click(object sender, EventArgs e)
        {
            ShowCart();
        }

        // Тоог өөрчлөхөд
        private void dgvCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            int id = (int)dgvCart.Rows[e.RowIndex].Cells["colId"].Value;
            int qty = 0;
            int.TryParse(Convert.ToString(dgvCart.Rows[e.RowIndex].Cells["colQty"].Value), out qty);
            int stock = (int)Scalar("SELECT Stock FROM Products WHERE Id = @p0", id);

            if (qty <= 0) cart.Remove(id);
            else if (qty > stock) cart[id] = stock;
            else cart[id] = qty;

            UpdateNav();
            BeginInvoke(new MethodInvoker(ShowCart));
        }

        // «Хасах» товч
        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCart.Columns[e.ColumnIndex].Name != "colDel") return;
            cart.Remove((int)dgvCart.Rows[e.RowIndex].Cells["colId"].Value);
            UpdateNav();
            ShowCart();
        }

        // ================= ЗАХИАЛГА =================

        // Orders, OrderItems-д бичиж, үлдэгдлийг хасна. Алдаа гарвал бүгдийг буцаана (transaction).
        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Сагс хоосон байна.");
                return;
            }
            if (userId == 0)
            {
                MessageBox.Show("Захиалга хийхийн тулд нэвтэрнэ үү.");
                Go(tpLogin);
                return;
            }
            if (txtAddress.Text.Trim() == "" || txtPhone.Text.Trim() == "")
            {
                MessageBox.Show("Хаяг, утсаа бөглөнө үү.");
                return;
            }

            decimal total = CartTotal();
            int orderId = 0;
            SqlConnection con = new SqlConnection(ConnectionString(DB));
            con.Open();
            SqlTransaction tr = con.BeginTransaction();
            try
            {
                SqlCommand cmd = MakeCommand("INSERT INTO Orders(UserId, Total, Address, Phone, Payment) OUTPUT INSERTED.Id VALUES(@p0, @p1, @p2, @p3, @p4)",
                    con, new object[] { userId, total, txtAddress.Text.Trim(), txtPhone.Text.Trim(), cmbPay.Text });
                cmd.Transaction = tr;
                orderId = (int)cmd.ExecuteScalar();

                foreach (int id in cart.Keys)
                {
                    SqlCommand stock = MakeCommand("UPDATE Products SET Stock = Stock - @p0 WHERE Id = @p1 AND Stock >= @p0", con, new object[] { cart[id], id });
                    stock.Transaction = tr;
                    if (stock.ExecuteNonQuery() == 0)
                        throw new Exception("Барааны үлдэгдэл хүрэлцэхгүй байна (Id = " + id + ").");

                    SqlCommand item = MakeCommand("INSERT INTO OrderItems(OrderId, ProductId, Qty, Price) SELECT @p0, Id, @p1, Price FROM Products WHERE Id = @p2",
                        con, new object[] { orderId, cart[id], id });
                    item.Transaction = tr;
                    item.ExecuteNonQuery();
                }
                tr.Commit();
            }
            catch (Exception ex)
            {
                tr.Rollback();
                con.Close();
                MessageBox.Show(ex.Message, "Захиалга амжилтгүй");
                return;
            }
            con.Close();

            cart.Clear();
            UpdateNav();
            MessageBox.Show("Захиалга амжилттай!\n\nЗахиалгын дугаар: " + orderId + "\nНийт дүн: " + Money(total), "ТехНест");
            ShowProfile();
        }

        // ================= НЭВТРЭХ, БҮРТГҮҮЛЭХ, ПРОФАЙЛ =================

        void SetUser(DataRow r)
        {
            userId = (int)r["Id"];
            userName = r["Name"].ToString();
            userEmail = r["Email"].ToString();
            userPhone = r["Phone"].ToString();
            userAddress = r["Address"].ToString();
            isAdmin = (bool)r["IsAdmin"];
            UpdateNav();
        }

        private void btnNavUser_Click(object sender, EventArgs e)
        {
            if (userId == 0) Go(tpLogin);
            else ShowProfile();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            DataTable t = Query("SELECT * FROM Users WHERE Email = @p0 AND PassHash = @p1", txtLEmail.Text.Trim(), Hash(txtLPass.Text));
            if (t.Rows.Count == 0)
            {
                MessageBox.Show("И-мэйл эсвэл нууц үг буруу байна.");
                return;
            }
            txtLPass.Clear();
            SetUser(t.Rows[0]);
            ShowProfile();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtRName.Text.Trim();
            string email = txtREmail.Text.Trim();
            if (name == "" || !email.Contains("@") || txtRPass.Text.Length < 6)
            {
                MessageBox.Show("Нэр, зөв и-мэйл, 6+ тэмдэгттэй нууц үг оруулна уу.");
                return;
            }
            if ((int)Scalar("SELECT COUNT(*) FROM Users WHERE Email = @p0", email) > 0)
            {
                MessageBox.Show("Энэ и-мэйлээр бүртгэл үүссэн байна.");
                return;
            }
            Exec("INSERT INTO Users(Name, Email, Phone, PassHash) VALUES(@p0, @p1, @p2, @p3)", name, email, txtRPhone.Text.Trim(), Hash(txtRPass.Text));
            SetUser(Query("SELECT * FROM Users WHERE Email = @p0", email).Rows[0]);
            txtRName.Clear();
            txtREmail.Clear();
            txtRPhone.Clear();
            txtRPass.Clear();
            MessageBox.Show("Бүртгэл амжилттай үүслээ.");
            ShowProfile();
        }

        void ShowProfile()
        {
            txtPName.Text = userName;
            txtPEmail.Text = userEmail;
            txtPPhone.Text = userPhone;
            txtPAddr.Text = userAddress;
            txtPPass.Clear();
            dgvOrders.DataSource = Query(@"SELECT o.Id AS [Дугаар], CONVERT(VARCHAR(10), o.OrderDate, 120) AS [Огноо],
                    (SELECT STRING_AGG(p.Name + N' ×' + CAST(i.Qty AS NVARCHAR(10)), N', ')
                       FROM OrderItems i JOIN Products p ON p.Id = i.ProductId WHERE i.OrderId = o.Id) AS [Бараа],
                    FORMAT(o.Total, 'N0') + N'₮' AS [Дүн], o.Payment AS [Төлбөр], o.Status AS [Төлөв]
                FROM Orders o WHERE o.UserId = @p0 ORDER BY o.Id DESC", userId);
            Go(tpProfile);
        }

        private void btnPSave_Click(object sender, EventArgs e)
        {
            if (txtPPass.Text != "" && txtPPass.Text.Length < 6)
            {
                MessageBox.Show("Нууц үг 6+ тэмдэгт байна.");
                return;
            }
            Exec("UPDATE Users SET Name = @p0, Phone = @p1, Address = @p2 WHERE Id = @p3", txtPName.Text.Trim(), txtPPhone.Text.Trim(), txtPAddr.Text.Trim(), userId);
            if (txtPPass.Text != "")
                Exec("UPDATE Users SET PassHash = @p0 WHERE Id = @p1", Hash(txtPPass.Text), userId);
            SetUser(Query("SELECT * FROM Users WHERE Id = @p0", userId).Rows[0]);
            txtPPass.Clear();
            MessageBox.Show("Хадгалагдлаа.");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            userId = 0;
            userName = "";
            isAdmin = false;
            txtAddress.Clear();
            txtPhone.Clear();
            UpdateNav();
            ShowHome();
        }

        // ================= МЭДЭЭ, PC CARE =================

        void LoadNews()
        {
            lstNews.DisplayMember = "Title";
            lstNews.DataSource = Query("SELECT Title, NewsDate, Body FROM News ORDER BY NewsDate DESC");
        }

        private void lstNews_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView r = lstNews.SelectedItem as DataRowView;
            if (r == null) return;
            txtNews.Text = r["Title"] + "\r\n" + Convert.ToDateTime(r["NewsDate"]).ToString("yyyy-MM-dd") + "\r\n\r\n" + r["Body"];
        }

        private void btnCareSend_Click(object sender, EventArgs e)
        {
            if (txtCName.Text.Trim() == "" || txtCPhone.Text.Trim() == "")
            {
                MessageBox.Show("Нэр, утсаа бөглөнө үү.");
                return;
            }
            Exec("INSERT INTO ServiceRequests(Name, Phone, Service, VisitDate, Note) VALUES(@p0, @p1, @p2, @p3, @p4)",
                txtCName.Text.Trim(), txtCPhone.Text.Trim(), cmbCService.Text, dtpCDate.Value.Date, txtCNote.Text.Trim());
            txtCName.Clear();
            txtCPhone.Clear();
            txtCNote.Clear();
            MessageBox.Show("Цаг захиалга бүртгэгдлээ. Бид тантай холбогдоно.");
        }

        // ================= АДМИН =================

        private void btnNavAdmin_Click(object sender, EventArgs e)
        {
            Go(tpAdmin);
            LoadAdmin();
        }

        private void tabAdmin_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAdmin();
        }

        void LoadAdmin()
        {
            if (tabAdmin.SelectedTab == tpADash)
            {
                lblStatProducts.Text = "Бараа\r\n" + Scalar("SELECT COUNT(*) FROM Products");
                lblStatOrders.Text = "Захиалга\r\n" + Scalar("SELECT COUNT(*) FROM Orders");
                lblStatRevenue.Text = "Борлуулалт\r\n" + Money(Scalar("SELECT ISNULL(SUM(Total), 0) FROM Orders WHERE Status <> N'Цуцалсан'"));
                lblStatCustomers.Text = "Үйлчлүүлэгч\r\n" + Scalar("SELECT COUNT(*) FROM Users WHERE IsAdmin = 0");
                dgvDash.DataSource = Query(@"SELECT TOP 10 p.Name AS [Бараа], SUM(i.Qty) AS [Зарагдсан], FORMAT(SUM(i.Qty * i.Price), 'N0') + N'₮' AS [Орлого], p.Stock AS [Үлдэгдэл]
                    FROM OrderItems i JOIN Products p ON p.Id = i.ProductId GROUP BY p.Name, p.Stock ORDER BY SUM(i.Qty) DESC");
            }
            else if (tabAdmin.SelectedTab == tpAProducts)
            {
                adapter = new SqlDataAdapter("SELECT Id, Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs, Image FROM Products ORDER BY Id", ConnectionString(DB));
                new SqlCommandBuilder(adapter);   // INSERT, UPDATE, DELETE командуудыг автоматаар үүсгэнэ
                adminProducts = new DataTable();
                adapter.Fill(adminProducts);
                dgvAProducts.DataSource = adminProducts;
            }
            else if (tabAdmin.SelectedTab == tpAOrders)
            {
                dgvAOrders.DataSource = Query(@"SELECT o.Id AS [Дугаар], CONVERT(VARCHAR(16), o.OrderDate, 120) AS [Огноо], u.Name AS [Үйлчлүүлэгч],
                        o.Phone AS [Утас], o.Address AS [Хаяг], FORMAT(o.Total, 'N0') + N'₮' AS [Дүн], o.Payment AS [Төлбөр], o.Status AS [Төлөв]
                    FROM Orders o JOIN Users u ON u.Id = o.UserId ORDER BY o.Id DESC");
            }
            else if (tabAdmin.SelectedTab == tpACustomers)
            {
                dgvACustomers.DataSource = Query(@"SELECT u.Id, u.Name AS [Нэр], u.Email AS [И-мэйл], u.Phone AS [Утас], u.Address AS [Хаяг],
                        CONVERT(VARCHAR(10), u.Created, 120) AS [Бүртгүүлсэн], COUNT(o.Id) AS [Захиалга], FORMAT(ISNULL(SUM(o.Total), 0), 'N0') + N'₮' AS [Нийт худалдан авалт]
                    FROM Users u LEFT JOIN Orders o ON o.UserId = u.Id WHERE u.IsAdmin = 0
                    GROUP BY u.Id, u.Name, u.Email, u.Phone, u.Address, u.Created ORDER BY u.Id");
            }
            else if (tabAdmin.SelectedTab == tpAServices)
            {
                dgvAServices.DataSource = Query(@"SELECT Id, Name AS [Нэр], Phone AS [Утас], Service AS [Үйлчилгээ], CONVERT(VARCHAR(10), VisitDate, 120) AS [Очих өдөр],
                        Note AS [Тайлбар], CONVERT(VARCHAR(16), Created, 120) AS [Бүртгэсэн] FROM ServiceRequests ORDER BY Id DESC");
            }
        }

        // Буруу утга оруулахад гарах алдааны цонхыг хаана
        private void dgvAProducts_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void btnAImage_Click(object sender, EventArgs e)
        {
            if (dgvAProducts.CurrentRow == null) return;
            DataRowView r = dgvAProducts.CurrentRow.DataBoundItem as DataRowView;
            if (r == null) return;

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Зураг|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() != DialogResult.OK) return;

            // Зургийг 400px хүртэл жижигрүүлж PNG болгоно
            Image src = Image.FromFile(ofd.FileName);
            double k = Math.Min(1.0, 400.0 / Math.Max(src.Width, src.Height));
            Bitmap small = new Bitmap(src, (int)(src.Width * k), (int)(src.Height * k));
            MemoryStream ms = new MemoryStream();
            small.Save(ms, ImageFormat.Png);
            src.Dispose();
            r["Image"] = ms.ToArray();
        }

        private void btnASave_Click(object sender, EventArgs e)
        {
            dgvAProducts.EndEdit();
            try
            {
                adapter.Update(adminProducts);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Хадгалж чадсангүй:\n" + ex.Message + "\n\n(Захиалгад орсон барааг устгах боломжгүй.)");
                return;
            }
            BuildPcBuild();
            LoadAdmin();
            MessageBox.Show("Хадгалагдлаа.");
        }

        private void btnAStatus_Click(object sender, EventArgs e)
        {
            if (dgvAOrders.CurrentRow == null || cmbAStatus.SelectedIndex < 0) return;
            Exec("UPDATE Orders SET Status = @p0 WHERE Id = @p1", cmbAStatus.Text, dgvAOrders.CurrentRow.Cells["Дугаар"].Value);
            LoadAdmin();
        }
    }
}

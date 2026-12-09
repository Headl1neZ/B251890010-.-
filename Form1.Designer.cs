using System.Drawing;
using System.Windows.Forms;

namespace TechNest
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabMain = new TabControl();
            this.flowMenu = new FlowLayoutPanel();
            this.btnMenuHome = new Button();
            this.btnMenuAll = new Button();
            this.btnMenuPc = new Button();
            this.btnMenuComp = new Button();
            this.btnMenuLaptop = new Button();
            this.btnMenuPeriph = new Button();
            this.btnMenuFurn = new Button();
            this.btnMenuConsole = new Button();
            this.btnMenuPhone = new Button();
            this.btnMenuNet = new Button();
            this.btnMenuPromo = new Button();
            this.btnMenuBuild = new Button();
            this.btnMenuInfo = new Button();
            this.pnlHeader = new Panel();
            this.pnlSearch = new Panel();
            this.txtSearch = new TextBox();
            this.btnSearch = new Button();
            this.lblLogo = new Label();
            this.flowNav = new FlowLayoutPanel();
            this.btnNavWish = new Button();
            this.btnNavCompare = new Button();
            this.btnNavCart = new Button();
            this.btnNavUser = new Button();
            this.btnNavAdmin = new Button();
            this.tpHome = new TabPage();
            this.pnlHome = new Panel();
            this.flowNew = new FlowLayoutPanel();
            this.lblNewTitle = new Label();
            this.flowSale = new FlowLayoutPanel();
            this.lblSaleTitle = new Label();
            this.lblBanner = new Label();
            this.tpList = new TabPage();
            this.flowList = new FlowLayoutPanel();
            this.flowFilter = new FlowLayoutPanel();
            this.lblListTitle = new Label();
            this.lblBrand = new Label();
            this.cmbBrand = new ComboBox();
            this.lblMax = new Label();
            this.numMax = new NumericUpDown();
            this.lblSort = new Label();
            this.cmbSort = new ComboBox();
            this.lblCount = new Label();
            this.tpDetail = new TabPage();
            this.flowSimilar = new FlowLayoutPanel();
            this.lblSimilar = new Label();
            this.pnlDetail = new Panel();
            this.picDetail = new PictureBox();
            this.lblDName = new Label();
            this.lblDInfo = new Label();
            this.lblDPrice = new Label();
            this.lblDOld = new Label();
            this.txtDDesc = new TextBox();
            this.numQty = new NumericUpDown();
            this.btnDCart = new Button();
            this.btnDWish = new Button();
            this.btnDCompare = new Button();
            this.tpBuild = new TabPage();
            this.pnlBuild = new Panel();
            this.lblBuildTitle = new Label();
            this.lblBuildHint = new Label();
            this.tlpBuild = new TableLayoutPanel();
            this.lblBuildCase = new Label();
            this.cmbBuildCase = new ComboBox();
            this.lblBuildCpu = new Label();
            this.cmbBuildCpu = new ComboBox();
            this.lblBuildBoard = new Label();
            this.cmbBuildBoard = new ComboBox();
            this.lblBuildRam = new Label();
            this.cmbBuildRam = new ComboBox();
            this.lblBuildSsd = new Label();
            this.cmbBuildSsd = new ComboBox();
            this.lblBuildGpu = new Label();
            this.cmbBuildGpu = new ComboBox();
            this.lblBuildCooler = new Label();
            this.cmbBuildCooler = new ComboBox();
            this.lblBuildPsu = new Label();
            this.cmbBuildPsu = new ComboBox();
            this.lblBuildTotal = new Label();
            this.btnBuildCart = new Button();
            this.tpCart = new TabPage();
            this.colId = new DataGridViewTextBoxColumn();
            this.colName = new DataGridViewTextBoxColumn();
            this.colPrice = new DataGridViewTextBoxColumn();
            this.colQty = new DataGridViewTextBoxColumn();
            this.colSum = new DataGridViewTextBoxColumn();
            this.colDel = new DataGridViewButtonColumn();
            this.dgvCart = new DataGridView();
            this.pnlCheckout = new Panel();
            this.lblCheckTitle = new Label();
            this.lblCartTotal = new Label();
            this.lblAddr = new Label();
            this.txtAddress = new TextBox();
            this.lblPhone = new Label();
            this.txtPhone = new TextBox();
            this.lblPay = new Label();
            this.cmbPay = new ComboBox();
            this.btnOrder = new Button();
            this.tpLogin = new TabPage();
            this.grpLogin = new GroupBox();
            this.lblLEmail = new Label();
            this.txtLEmail = new TextBox();
            this.lblLPass = new Label();
            this.txtLPass = new TextBox();
            this.btnLogin = new Button();
            this.lblLHint = new Label();
            this.grpRegister = new GroupBox();
            this.lblRName = new Label();
            this.txtRName = new TextBox();
            this.lblREmail = new Label();
            this.txtREmail = new TextBox();
            this.lblRPhone = new Label();
            this.txtRPhone = new TextBox();
            this.lblRPass = new Label();
            this.txtRPass = new TextBox();
            this.btnRegister = new Button();
            this.tpProfile = new TabPage();
            this.colOId = new DataGridViewTextBoxColumn();
            this.colODate = new DataGridViewTextBoxColumn();
            this.colOItems = new DataGridViewTextBoxColumn();
            this.colOTotal = new DataGridViewTextBoxColumn();
            this.colOPay = new DataGridViewTextBoxColumn();
            this.colOStatus = new DataGridViewTextBoxColumn();
            this.dgvOrders = new DataGridView();
            this.lblOrdersTitle = new Label();
            this.pnlProfile = new Panel();
            this.grpProfile = new GroupBox();
            this.lblPName = new Label();
            this.txtPName = new TextBox();
            this.lblPEmail = new Label();
            this.txtPEmail = new TextBox();
            this.lblPPhone = new Label();
            this.txtPPhone = new TextBox();
            this.lblPAddr = new Label();
            this.txtPAddr = new TextBox();
            this.lblPPass = new Label();
            this.txtPPass = new TextBox();
            this.btnPSave = new Button();
            this.btnLogout = new Button();
            this.tpCompare = new TabPage();
            this.colCmpKey = new DataGridViewTextBoxColumn();
            this.colCmp1 = new DataGridViewTextBoxColumn();
            this.colCmp2 = new DataGridViewTextBoxColumn();
            this.colCmp3 = new DataGridViewTextBoxColumn();
            this.colCmp4 = new DataGridViewTextBoxColumn();
            this.dgvCompare = new DataGridView();
            this.pnlCompareTop = new Panel();
            this.lblCompareTitle = new Label();
            this.btnCompareClear = new Button();
            this.tpInfo = new TabPage();
            this.tabInfo = new TabControl();
            this.tpNews = new TabPage();
            this.txtNews = new TextBox();
            this.lstNews = new ListBox();
            this.tpCare = new TabPage();
            this.lblCareTitle = new Label();
            this.lblCareInfo = new Label();
            this.lblCName = new Label();
            this.txtCName = new TextBox();
            this.lblCPhone = new Label();
            this.txtCPhone = new TextBox();
            this.lblCService = new Label();
            this.cmbCService = new ComboBox();
            this.lblCDate = new Label();
            this.dtpCDate = new DateTimePicker();
            this.lblCNote = new Label();
            this.txtCNote = new TextBox();
            this.btnCareSend = new Button();
            this.tpHelp = new TabPage();
            this.txtHelp = new TextBox();
            this.tpAbout = new TabPage();
            this.txtAbout = new TextBox();
            this.tpAdmin = new TabPage();
            this.tabAdmin = new TabControl();
            this.tpADash = new TabPage();
            this.dgvDash = new DataGridView();
            this.lblDashTitle = new Label();
            this.flowStats = new FlowLayoutPanel();
            this.lblStatProducts = new Label();
            this.lblStatOrders = new Label();
            this.lblStatRevenue = new Label();
            this.lblStatCustomers = new Label();
            this.tpAProducts = new TabPage();
            this.colAId = new DataGridViewTextBoxColumn();
            this.colACat = new DataGridViewTextBoxColumn();
            this.colAPart = new DataGridViewTextBoxColumn();
            this.colAName = new DataGridViewTextBoxColumn();
            this.colABrand = new DataGridViewTextBoxColumn();
            this.colAPrice = new DataGridViewTextBoxColumn();
            this.colAOldPrice = new DataGridViewTextBoxColumn();
            this.colARating = new DataGridViewTextBoxColumn();
            this.colAStock = new DataGridViewTextBoxColumn();
            this.colADescr = new DataGridViewTextBoxColumn();
            this.colASpecs = new DataGridViewTextBoxColumn();
            this.colAImage = new DataGridViewImageColumn();
            this.dgvAProducts = new DataGridView();
            this.pnlAProducts = new Panel();
            this.btnAImage = new Button();
            this.btnASave = new Button();
            this.lblAHint = new Label();
            this.tpAOrders = new TabPage();
            this.dgvAOrders = new DataGridView();
            this.pnlAOrders = new Panel();
            this.cmbAStatus = new ComboBox();
            this.btnAStatus = new Button();
            this.tpACustomers = new TabPage();
            this.dgvACustomers = new DataGridView();
            this.tpAServices = new TabPage();
            this.dgvAServices = new DataGridView();
            this.SuspendLayout();

            // tabMain
            this.tabMain.Dock = DockStyle.Fill;
            this.tabMain.Appearance = TabAppearance.FlatButtons;
            this.tabMain.ItemSize = new Size(0, 1);
            this.tabMain.SizeMode = TabSizeMode.Fixed;
            this.tabMain.Font = new Font("Segoe UI", 10F);
            this.Controls.Add(this.tabMain);

            // flowMenu
            this.flowMenu.Dock = DockStyle.Top;
            this.flowMenu.AutoSize = true;
            this.flowMenu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.flowMenu.MinimumSize = new Size(0, 42);
            this.flowMenu.BackColor = Color.FromArgb(15, 23, 42);
            this.flowMenu.Padding = new Padding(12, 4, 0, 0);
            this.Controls.Add(this.flowMenu);

            // btnMenuHome
            this.btnMenuHome.Text = "Нүүр";
            this.btnMenuHome.Tag = "home";
            this.btnMenuHome.AutoSize = true;
            this.btnMenuHome.Height = 32;
            this.btnMenuHome.FlatStyle = FlatStyle.Flat;
            this.btnMenuHome.ForeColor = Color.White;
            this.btnMenuHome.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuHome.Cursor = Cursors.Hand;
            this.btnMenuHome.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuHome.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuHome.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuHome);

            // btnMenuAll
            this.btnMenuAll.Text = "Бүх бараа";
            this.btnMenuAll.Tag = "all";
            this.btnMenuAll.AutoSize = true;
            this.btnMenuAll.Height = 32;
            this.btnMenuAll.FlatStyle = FlatStyle.Flat;
            this.btnMenuAll.ForeColor = Color.White;
            this.btnMenuAll.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuAll.Cursor = Cursors.Hand;
            this.btnMenuAll.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuAll.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuAll.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuAll);

            // btnMenuPc
            this.btnMenuPc.Text = "Бэлэн компьютер";
            this.btnMenuPc.Tag = "pc";
            this.btnMenuPc.AutoSize = true;
            this.btnMenuPc.Height = 32;
            this.btnMenuPc.FlatStyle = FlatStyle.Flat;
            this.btnMenuPc.ForeColor = Color.White;
            this.btnMenuPc.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuPc.Cursor = Cursors.Hand;
            this.btnMenuPc.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuPc.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuPc.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuPc);

            // btnMenuComp
            this.btnMenuComp.Text = "Эд анги";
            this.btnMenuComp.Tag = "comp";
            this.btnMenuComp.AutoSize = true;
            this.btnMenuComp.Height = 32;
            this.btnMenuComp.FlatStyle = FlatStyle.Flat;
            this.btnMenuComp.ForeColor = Color.White;
            this.btnMenuComp.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuComp.Cursor = Cursors.Hand;
            this.btnMenuComp.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuComp.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuComp.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuComp);

            // btnMenuLaptop
            this.btnMenuLaptop.Text = "Зөөврийн компьютер";
            this.btnMenuLaptop.Tag = "laptop";
            this.btnMenuLaptop.AutoSize = true;
            this.btnMenuLaptop.Height = 32;
            this.btnMenuLaptop.FlatStyle = FlatStyle.Flat;
            this.btnMenuLaptop.ForeColor = Color.White;
            this.btnMenuLaptop.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuLaptop.Cursor = Cursors.Hand;
            this.btnMenuLaptop.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuLaptop.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuLaptop.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuLaptop);

            // btnMenuPeriph
            this.btnMenuPeriph.Text = "Дагалдах хэрэгсэл";
            this.btnMenuPeriph.Tag = "periph";
            this.btnMenuPeriph.AutoSize = true;
            this.btnMenuPeriph.Height = 32;
            this.btnMenuPeriph.FlatStyle = FlatStyle.Flat;
            this.btnMenuPeriph.ForeColor = Color.White;
            this.btnMenuPeriph.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuPeriph.Cursor = Cursors.Hand;
            this.btnMenuPeriph.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuPeriph.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuPeriph.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuPeriph);

            // btnMenuFurn
            this.btnMenuFurn.Text = "Гейминг сандал, ширээ";
            this.btnMenuFurn.Tag = "furn";
            this.btnMenuFurn.AutoSize = true;
            this.btnMenuFurn.Height = 32;
            this.btnMenuFurn.FlatStyle = FlatStyle.Flat;
            this.btnMenuFurn.ForeColor = Color.White;
            this.btnMenuFurn.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuFurn.Cursor = Cursors.Hand;
            this.btnMenuFurn.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuFurn.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuFurn.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuFurn);

            // btnMenuConsole
            this.btnMenuConsole.Text = "Консол, тоглоом";
            this.btnMenuConsole.Tag = "console";
            this.btnMenuConsole.AutoSize = true;
            this.btnMenuConsole.Height = 32;
            this.btnMenuConsole.FlatStyle = FlatStyle.Flat;
            this.btnMenuConsole.ForeColor = Color.White;
            this.btnMenuConsole.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuConsole.Cursor = Cursors.Hand;
            this.btnMenuConsole.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuConsole.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuConsole.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuConsole);

            // btnMenuPhone
            this.btnMenuPhone.Text = "Гар утас, гаджет";
            this.btnMenuPhone.Tag = "phone";
            this.btnMenuPhone.AutoSize = true;
            this.btnMenuPhone.Height = 32;
            this.btnMenuPhone.FlatStyle = FlatStyle.Flat;
            this.btnMenuPhone.ForeColor = Color.White;
            this.btnMenuPhone.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuPhone.Cursor = Cursors.Hand;
            this.btnMenuPhone.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuPhone.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuPhone.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuPhone);

            // btnMenuNet
            this.btnMenuNet.Text = "Сүлжээний төхөөрөмж";
            this.btnMenuNet.Tag = "net";
            this.btnMenuNet.AutoSize = true;
            this.btnMenuNet.Height = 32;
            this.btnMenuNet.FlatStyle = FlatStyle.Flat;
            this.btnMenuNet.ForeColor = Color.White;
            this.btnMenuNet.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuNet.Cursor = Cursors.Hand;
            this.btnMenuNet.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuNet.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuNet.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuNet);

            // btnMenuPromo
            this.btnMenuPromo.Text = "Урамшуулал";
            this.btnMenuPromo.Tag = "promo";
            this.btnMenuPromo.AutoSize = true;
            this.btnMenuPromo.Height = 32;
            this.btnMenuPromo.FlatStyle = FlatStyle.Flat;
            this.btnMenuPromo.ForeColor = Color.White;
            this.btnMenuPromo.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuPromo.Cursor = Cursors.Hand;
            this.btnMenuPromo.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuPromo.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuPromo.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuPromo);

            // btnMenuBuild
            this.btnMenuBuild.Text = "PC Build";
            this.btnMenuBuild.Tag = "build";
            this.btnMenuBuild.AutoSize = true;
            this.btnMenuBuild.Height = 32;
            this.btnMenuBuild.FlatStyle = FlatStyle.Flat;
            this.btnMenuBuild.ForeColor = Color.White;
            this.btnMenuBuild.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuBuild.Cursor = Cursors.Hand;
            this.btnMenuBuild.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuBuild.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuBuild.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuBuild);

            // btnMenuInfo
            this.btnMenuInfo.Text = "Мэдээлэл";
            this.btnMenuInfo.Tag = "info";
            this.btnMenuInfo.AutoSize = true;
            this.btnMenuInfo.Height = 32;
            this.btnMenuInfo.FlatStyle = FlatStyle.Flat;
            this.btnMenuInfo.ForeColor = Color.White;
            this.btnMenuInfo.BackColor = Color.FromArgb(15, 23, 42);
            this.btnMenuInfo.Cursor = Cursors.Hand;
            this.btnMenuInfo.Margin = new Padding(2, 0, 2, 0);
            this.btnMenuInfo.Click += new System.EventHandler(this.Menu_Click);
            this.btnMenuInfo.FlatAppearance.BorderSize = 0;
            this.flowMenu.Controls.Add(this.btnMenuInfo);

            // pnlHeader
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 72;
            this.pnlHeader.BackColor = Color.White;
            this.pnlHeader.Padding = new Padding(16, 0, 16, 0);
            this.Controls.Add(this.pnlHeader);

            // pnlSearch
            this.pnlSearch.Dock = DockStyle.Fill;
            this.pnlSearch.Padding = new Padding(20, 20, 20, 20);
            this.pnlHeader.Controls.Add(this.pnlSearch);

            // txtSearch
            this.txtSearch.Dock = DockStyle.Fill;
            this.txtSearch.Font = new Font("Segoe UI", 12F);
            this.txtSearch.KeyDown += new KeyEventHandler(this.txtSearch_KeyDown);
            this.pnlSearch.Controls.Add(this.txtSearch);

            // btnSearch
            this.btnSearch.Dock = DockStyle.Right;
            this.btnSearch.Width = 90;
            this.btnSearch.Text = "Хайх";
            this.btnSearch.BackColor = Color.FromArgb(13, 148, 136);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.Cursor = Cursors.Hand;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.pnlSearch.Controls.Add(this.btnSearch);

            // lblLogo
            this.lblLogo.Dock = DockStyle.Left;
            this.lblLogo.Width = 190;
            this.lblLogo.Text = "ТехНест";
            this.lblLogo.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            this.lblLogo.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblLogo.Cursor = Cursors.Hand;
            this.lblLogo.Click += new System.EventHandler(this.lblLogo_Click);
            this.pnlHeader.Controls.Add(this.lblLogo);

            // flowNav
            this.flowNav.Dock = DockStyle.Right;
            this.flowNav.AutoSize = true;
            this.flowNav.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.flowNav.WrapContents = false;
            this.flowNav.Padding = new Padding(0, 18, 0, 0);
            this.pnlHeader.Controls.Add(this.flowNav);

            // btnNavWish
            this.btnNavWish.AutoSize = true;
            this.btnNavWish.Height = 36;
            this.btnNavWish.Text = "♡ Хадгалсан";
            this.btnNavWish.Font = new Font("Segoe UI", 10F);
            this.btnNavWish.FlatStyle = FlatStyle.Flat;
            this.btnNavWish.Cursor = Cursors.Hand;
            this.btnNavWish.BackColor = Color.White;
            this.btnNavWish.ForeColor = Color.FromArgb(15, 23, 42);
            this.btnNavWish.Visible = true;
            this.btnNavWish.Click += new System.EventHandler(this.btnNavWish_Click);
            this.btnNavWish.FlatAppearance.BorderSize = 0;
            this.flowNav.Controls.Add(this.btnNavWish);

            // btnNavCompare
            this.btnNavCompare.AutoSize = true;
            this.btnNavCompare.Height = 36;
            this.btnNavCompare.Text = "⇄ Харьцуулах";
            this.btnNavCompare.Font = new Font("Segoe UI", 10F);
            this.btnNavCompare.FlatStyle = FlatStyle.Flat;
            this.btnNavCompare.Cursor = Cursors.Hand;
            this.btnNavCompare.BackColor = Color.White;
            this.btnNavCompare.ForeColor = Color.FromArgb(15, 23, 42);
            this.btnNavCompare.Visible = true;
            this.btnNavCompare.Click += new System.EventHandler(this.btnNavCompare_Click);
            this.btnNavCompare.FlatAppearance.BorderSize = 0;
            this.flowNav.Controls.Add(this.btnNavCompare);

            // btnNavCart
            this.btnNavCart.AutoSize = true;
            this.btnNavCart.Height = 36;
            this.btnNavCart.Text = "Сагс (0)";
            this.btnNavCart.Font = new Font("Segoe UI", 10F);
            this.btnNavCart.FlatStyle = FlatStyle.Flat;
            this.btnNavCart.Cursor = Cursors.Hand;
            this.btnNavCart.BackColor = Color.FromArgb(13, 148, 136);
            this.btnNavCart.ForeColor = Color.White;
            this.btnNavCart.Visible = true;
            this.btnNavCart.Click += new System.EventHandler(this.btnNavCart_Click);
            this.btnNavCart.FlatAppearance.BorderSize = 0;
            this.flowNav.Controls.Add(this.btnNavCart);

            // btnNavUser
            this.btnNavUser.AutoSize = true;
            this.btnNavUser.Height = 36;
            this.btnNavUser.Text = "Нэвтрэх";
            this.btnNavUser.Font = new Font("Segoe UI", 10F);
            this.btnNavUser.FlatStyle = FlatStyle.Flat;
            this.btnNavUser.Cursor = Cursors.Hand;
            this.btnNavUser.BackColor = Color.White;
            this.btnNavUser.ForeColor = Color.FromArgb(15, 23, 42);
            this.btnNavUser.Visible = true;
            this.btnNavUser.Click += new System.EventHandler(this.btnNavUser_Click);
            this.btnNavUser.FlatAppearance.BorderSize = 0;
            this.flowNav.Controls.Add(this.btnNavUser);

            // btnNavAdmin
            this.btnNavAdmin.AutoSize = true;
            this.btnNavAdmin.Height = 36;
            this.btnNavAdmin.Text = "Админ";
            this.btnNavAdmin.Font = new Font("Segoe UI", 10F);
            this.btnNavAdmin.FlatStyle = FlatStyle.Flat;
            this.btnNavAdmin.Cursor = Cursors.Hand;
            this.btnNavAdmin.BackColor = Color.White;
            this.btnNavAdmin.ForeColor = Color.FromArgb(15, 23, 42);
            this.btnNavAdmin.Visible = false;
            this.btnNavAdmin.Click += new System.EventHandler(this.btnNavAdmin_Click);
            this.btnNavAdmin.FlatAppearance.BorderSize = 0;
            this.flowNav.Controls.Add(this.btnNavAdmin);

            // tpHome
            this.tpHome.Text = "Нүүр";
            this.tpHome.BackColor = Color.FromArgb(243, 246, 249);
            this.tpHome.UseVisualStyleBackColor = false;
            this.tabMain.Controls.Add(this.tpHome);

            // pnlHome
            this.pnlHome.Dock = DockStyle.Fill;
            this.pnlHome.AutoScroll = true;
            this.pnlHome.Padding = new Padding(10, 0, 10, 10);
            this.tpHome.Controls.Add(this.pnlHome);

            // flowNew
            this.flowNew.Dock = DockStyle.Top;
            this.flowNew.AutoSize = true;
            this.flowNew.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.pnlHome.Controls.Add(this.flowNew);

            // lblNewTitle
            this.lblNewTitle.Dock = DockStyle.Top;
            this.lblNewTitle.Height = 44;
            this.lblNewTitle.Text = "Шинэ бараа";
            this.lblNewTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblNewTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblNewTitle.TextAlign = ContentAlignment.BottomLeft;
            this.pnlHome.Controls.Add(this.lblNewTitle);

            // flowSale
            this.flowSale.Dock = DockStyle.Top;
            this.flowSale.AutoSize = true;
            this.flowSale.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.pnlHome.Controls.Add(this.flowSale);

            // lblSaleTitle
            this.lblSaleTitle.Dock = DockStyle.Top;
            this.lblSaleTitle.Height = 44;
            this.lblSaleTitle.Text = "Хямдралтай бараа";
            this.lblSaleTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblSaleTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblSaleTitle.TextAlign = ContentAlignment.BottomLeft;
            this.pnlHome.Controls.Add(this.lblSaleTitle);

            // lblBanner
            this.lblBanner.Dock = DockStyle.Top;
            this.lblBanner.Height = 150;
            this.lblBanner.BackColor = Color.FromArgb(13, 148, 136);
            this.lblBanner.ForeColor = Color.White;
            this.lblBanner.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblBanner.TextAlign = ContentAlignment.MiddleCenter;
            this.lblBanner.Cursor = Cursors.Hand;
            this.lblBanner.Text = "Шинэ жилийн урамшуулал\r\nБэлэн компьютер, эд анги, дагалдах хэрэгсэлд 20% хүртэл хямдрал";
            this.lblBanner.Click += new System.EventHandler(this.lblBanner_Click);
            this.tpHome.Controls.Add(this.lblBanner);

            // tpList
            this.tpList.Text = "Бараа";
            this.tpList.BackColor = Color.FromArgb(243, 246, 249);
            this.tpList.UseVisualStyleBackColor = false;
            this.tabMain.Controls.Add(this.tpList);

            // flowList
            this.flowList.Dock = DockStyle.Fill;
            this.flowList.AutoScroll = true;
            this.flowList.Padding = new Padding(10);
            this.tpList.Controls.Add(this.flowList);

            // flowFilter
            this.flowFilter.Dock = DockStyle.Top;
            this.flowFilter.Height = 56;
            this.flowFilter.BackColor = Color.White;
            this.flowFilter.Padding = new Padding(10, 12, 10, 0);
            this.flowFilter.WrapContents = false;
            this.tpList.Controls.Add(this.flowFilter);

            // lblListTitle
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblListTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblListTitle.Margin = new Padding(0, 0, 30, 0);
            this.lblListTitle.Text = "Бүх бараа";
            this.flowFilter.Controls.Add(this.lblListTitle);

            // lblBrand
            this.lblBrand.AutoSize = true;
            this.lblBrand.Margin = new Padding(0, 6, 4, 0);
            this.lblBrand.Text = "Брэнд:";
            this.flowFilter.Controls.Add(this.lblBrand);

            // cmbBrand
            this.cmbBrand.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBrand.Width = 160;
            this.cmbBrand.Margin = new Padding(0, 2, 20, 0);
            this.cmbBrand.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            this.flowFilter.Controls.Add(this.cmbBrand);

            // lblMax
            this.lblMax.AutoSize = true;
            this.lblMax.Margin = new Padding(0, 6, 4, 0);
            this.lblMax.Text = "Дээд үнэ:";
            this.flowFilter.Controls.Add(this.lblMax);

            // numMax
            this.numMax.Width = 130;
            this.numMax.Maximum = new decimal(new int[] { 20000000, 0, 0, 0 });
            this.numMax.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numMax.ThousandsSeparator = true;
            this.numMax.Margin = new Padding(0, 2, 20, 0);
            this.numMax.ValueChanged += new System.EventHandler(this.Filter_Changed);
            this.flowFilter.Controls.Add(this.numMax);

            // lblSort
            this.lblSort.AutoSize = true;
            this.lblSort.Margin = new Padding(0, 6, 4, 0);
            this.lblSort.Text = "Эрэмбэ:";
            this.flowFilter.Controls.Add(this.lblSort);

            // cmbSort
            this.cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSort.Width = 160;
            this.cmbSort.Margin = new Padding(0, 2, 20, 0);
            this.cmbSort.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            this.cmbSort.Items.AddRange(new object[] { "Санал болгох", "Үнэ өсөхөөр", "Үнэ буурахаар", "Үнэлгээгээр" });
            this.flowFilter.Controls.Add(this.cmbSort);

            // lblCount
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = Color.Gray;
            this.lblCount.Margin = new Padding(0, 6, 0, 0);
            this.flowFilter.Controls.Add(this.lblCount);

            // tpDetail
            this.tpDetail.Text = "Дэлгэрэнгүй";
            this.tpDetail.BackColor = Color.FromArgb(243, 246, 249);
            this.tpDetail.UseVisualStyleBackColor = false;
            this.tabMain.Controls.Add(this.tpDetail);

            // flowSimilar
            this.flowSimilar.Dock = DockStyle.Fill;
            this.flowSimilar.AutoScroll = true;
            this.tpDetail.Controls.Add(this.flowSimilar);

            // lblSimilar
            this.lblSimilar.Dock = DockStyle.Top;
            this.lblSimilar.Height = 40;
            this.lblSimilar.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblSimilar.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblSimilar.Text = "Ижил төстэй бараа";
            this.lblSimilar.TextAlign = ContentAlignment.BottomLeft;
            this.tpDetail.Controls.Add(this.lblSimilar);

            // pnlDetail
            this.pnlDetail.Dock = DockStyle.Top;
            this.pnlDetail.Height = 340;
            this.pnlDetail.BackColor = Color.White;
            this.tpDetail.Controls.Add(this.pnlDetail);

            // picDetail
            this.picDetail.Location = new Point(20, 20);
            this.picDetail.Size = new Size(320, 260);
            this.picDetail.SizeMode = PictureBoxSizeMode.Zoom;
            this.picDetail.BackColor = Color.FromArgb(243, 246, 249);
            this.pnlDetail.Controls.Add(this.picDetail);

            // lblDName
            this.lblDName.Location = new Point(370, 20);
            this.lblDName.Size = new Size(720, 64);
            this.lblDName.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            this.lblDName.ForeColor = Color.FromArgb(15, 23, 42);
            this.pnlDetail.Controls.Add(this.lblDName);

            // lblDInfo
            this.lblDInfo.AutoSize = true;
            this.lblDInfo.Location = new Point(370, 88);
            this.lblDInfo.Text = "";
            this.lblDInfo.ForeColor = Color.Gray;
            this.lblDInfo.Font = new Font("Segoe UI", 11F);
            this.pnlDetail.Controls.Add(this.lblDInfo);

            // lblDPrice
            this.lblDPrice.AutoSize = true;
            this.lblDPrice.Location = new Point(370, 115);
            this.lblDPrice.Text = "";
            this.lblDPrice.ForeColor = Color.FromArgb(13, 148, 136);
            this.lblDPrice.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.pnlDetail.Controls.Add(this.lblDPrice);

            // lblDOld
            this.lblDOld.AutoSize = true;
            this.lblDOld.Location = new Point(370, 158);
            this.lblDOld.Text = "";
            this.lblDOld.ForeColor = Color.Gray;
            this.lblDOld.Font = new Font("Segoe UI", 11F, FontStyle.Strikeout);
            this.pnlDetail.Controls.Add(this.lblDOld);

            // txtDDesc
            this.txtDDesc.Location = new Point(370, 185);
            this.txtDDesc.Size = new Size(720, 90);
            this.txtDDesc.Multiline = true;
            this.txtDDesc.ReadOnly = true;
            this.txtDDesc.BorderStyle = BorderStyle.None;
            this.txtDDesc.BackColor = Color.White;
            this.txtDDesc.Font = new Font("Segoe UI", 11F);
            this.txtDDesc.ScrollBars = ScrollBars.Vertical;
            this.pnlDetail.Controls.Add(this.txtDDesc);

            // numQty
            this.numQty.Location = new Point(370, 290);
            this.numQty.Size = new Size(70, 27);
            this.numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQty.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numQty.Font = new Font("Segoe UI", 11F);
            this.pnlDetail.Controls.Add(this.numQty);

            // btnDCart
            this.btnDCart.Location = new Point(450, 285);
            this.btnDCart.Size = new Size(170, 38);
            this.btnDCart.Text = "Сагсанд нэмэх";
            this.btnDCart.BackColor = Color.FromArgb(13, 148, 136);
            this.btnDCart.ForeColor = Color.White;
            this.btnDCart.FlatStyle = FlatStyle.Flat;
            this.btnDCart.Cursor = Cursors.Hand;
            this.btnDCart.Click += new System.EventHandler(this.btnDCart_Click);
            this.btnDCart.FlatAppearance.BorderSize = 0;
            this.pnlDetail.Controls.Add(this.btnDCart);

            // btnDWish
            this.btnDWish.Location = new Point(630, 285);
            this.btnDWish.Size = new Size(130, 38);
            this.btnDWish.Text = "♡ Хадгалах";
            this.btnDWish.BackColor = Color.FromArgb(243, 246, 249);
            this.btnDWish.ForeColor = Color.FromArgb(15, 23, 42);
            this.btnDWish.FlatStyle = FlatStyle.Flat;
            this.btnDWish.Cursor = Cursors.Hand;
            this.btnDWish.Click += new System.EventHandler(this.btnDWish_Click);
            this.btnDWish.FlatAppearance.BorderSize = 0;
            this.pnlDetail.Controls.Add(this.btnDWish);

            // btnDCompare
            this.btnDCompare.Location = new Point(770, 285);
            this.btnDCompare.Size = new Size(150, 38);
            this.btnDCompare.Text = "⇄ Харьцуулах";
            this.btnDCompare.BackColor = Color.FromArgb(243, 246, 249);
            this.btnDCompare.ForeColor = Color.FromArgb(15, 23, 42);
            this.btnDCompare.FlatStyle = FlatStyle.Flat;
            this.btnDCompare.Cursor = Cursors.Hand;
            this.btnDCompare.Click += new System.EventHandler(this.btnDCompare_Click);
            this.btnDCompare.FlatAppearance.BorderSize = 0;
            this.pnlDetail.Controls.Add(this.btnDCompare);

            // tpBuild
            this.tpBuild.Text = "PC Build";
            this.tpBuild.BackColor = Color.FromArgb(243, 246, 249);
            this.tpBuild.UseVisualStyleBackColor = false;
            this.tabMain.Controls.Add(this.tpBuild);

            // pnlBuild
            this.pnlBuild.Dock = DockStyle.Fill;
            this.pnlBuild.BackColor = Color.White;
            this.pnlBuild.AutoScroll = true;
            this.tpBuild.Controls.Add(this.pnlBuild);

            // lblBuildTitle
            this.lblBuildTitle.AutoSize = true;
            this.lblBuildTitle.Location = new Point(20, 15);
            this.lblBuildTitle.Text = "PC Build – компьютер угсрах";
            this.lblBuildTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblBuildTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.pnlBuild.Controls.Add(this.lblBuildTitle);

            // lblBuildHint
            this.lblBuildHint.AutoSize = true;
            this.lblBuildHint.Location = new Point(22, 55);
            this.lblBuildHint.Text = "Эд анги бүрээс сонгоход нийт үнэ автоматаар бодогдоно.";
            this.lblBuildHint.ForeColor = Color.Gray;
            this.pnlBuild.Controls.Add(this.lblBuildHint);

            // tlpBuild
            this.tlpBuild.Location = new Point(20, 90);
            this.tlpBuild.Size = new Size(900, 370);
            this.tlpBuild.ColumnCount = 2;
            this.tlpBuild.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            this.tlpBuild.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpBuild.RowCount = 8;
            this.tlpBuild.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.tlpBuild.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.tlpBuild.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.tlpBuild.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.tlpBuild.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.tlpBuild.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.tlpBuild.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.tlpBuild.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            this.pnlBuild.Controls.Add(this.tlpBuild);

            // lblBuildCase
            this.lblBuildCase.Text = "Корпус";
            this.lblBuildCase.Dock = DockStyle.Fill;
            this.lblBuildCase.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblBuildCase.TextAlign = ContentAlignment.MiddleLeft;
            this.tlpBuild.Controls.Add(this.lblBuildCase, 0, 0);

            // cmbBuildCase
            this.cmbBuildCase.Tag = "case";
            this.cmbBuildCase.Dock = DockStyle.Fill;
            this.cmbBuildCase.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBuildCase.Font = new Font("Segoe UI", 11F);
            this.cmbBuildCase.SelectedIndexChanged += new System.EventHandler(this.Build_Changed);
            this.tlpBuild.Controls.Add(this.cmbBuildCase, 1, 0);

            // lblBuildCpu
            this.lblBuildCpu.Text = "Процессор";
            this.lblBuildCpu.Dock = DockStyle.Fill;
            this.lblBuildCpu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblBuildCpu.TextAlign = ContentAlignment.MiddleLeft;
            this.tlpBuild.Controls.Add(this.lblBuildCpu, 0, 1);

            // cmbBuildCpu
            this.cmbBuildCpu.Tag = "cpu";
            this.cmbBuildCpu.Dock = DockStyle.Fill;
            this.cmbBuildCpu.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBuildCpu.Font = new Font("Segoe UI", 11F);
            this.cmbBuildCpu.SelectedIndexChanged += new System.EventHandler(this.Build_Changed);
            this.tlpBuild.Controls.Add(this.cmbBuildCpu, 1, 1);

            // lblBuildBoard
            this.lblBuildBoard.Text = "Эх хавтан";
            this.lblBuildBoard.Dock = DockStyle.Fill;
            this.lblBuildBoard.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblBuildBoard.TextAlign = ContentAlignment.MiddleLeft;
            this.tlpBuild.Controls.Add(this.lblBuildBoard, 0, 2);

            // cmbBuildBoard
            this.cmbBuildBoard.Tag = "motherboard";
            this.cmbBuildBoard.Dock = DockStyle.Fill;
            this.cmbBuildBoard.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBuildBoard.Font = new Font("Segoe UI", 11F);
            this.cmbBuildBoard.SelectedIndexChanged += new System.EventHandler(this.Build_Changed);
            this.tlpBuild.Controls.Add(this.cmbBuildBoard, 1, 2);

            // lblBuildRam
            this.lblBuildRam.Text = "Санах ой";
            this.lblBuildRam.Dock = DockStyle.Fill;
            this.lblBuildRam.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblBuildRam.TextAlign = ContentAlignment.MiddleLeft;
            this.tlpBuild.Controls.Add(this.lblBuildRam, 0, 3);

            // cmbBuildRam
            this.cmbBuildRam.Tag = "ram";
            this.cmbBuildRam.Dock = DockStyle.Fill;
            this.cmbBuildRam.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBuildRam.Font = new Font("Segoe UI", 11F);
            this.cmbBuildRam.SelectedIndexChanged += new System.EventHandler(this.Build_Changed);
            this.tlpBuild.Controls.Add(this.cmbBuildRam, 1, 3);

            // lblBuildSsd
            this.lblBuildSsd.Text = "SSD";
            this.lblBuildSsd.Dock = DockStyle.Fill;
            this.lblBuildSsd.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblBuildSsd.TextAlign = ContentAlignment.MiddleLeft;
            this.tlpBuild.Controls.Add(this.lblBuildSsd, 0, 4);

            // cmbBuildSsd
            this.cmbBuildSsd.Tag = "ssd";
            this.cmbBuildSsd.Dock = DockStyle.Fill;
            this.cmbBuildSsd.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBuildSsd.Font = new Font("Segoe UI", 11F);
            this.cmbBuildSsd.SelectedIndexChanged += new System.EventHandler(this.Build_Changed);
            this.tlpBuild.Controls.Add(this.cmbBuildSsd, 1, 4);

            // lblBuildGpu
            this.lblBuildGpu.Text = "Дэлгэцийн карт";
            this.lblBuildGpu.Dock = DockStyle.Fill;
            this.lblBuildGpu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblBuildGpu.TextAlign = ContentAlignment.MiddleLeft;
            this.tlpBuild.Controls.Add(this.lblBuildGpu, 0, 5);

            // cmbBuildGpu
            this.cmbBuildGpu.Tag = "gpu";
            this.cmbBuildGpu.Dock = DockStyle.Fill;
            this.cmbBuildGpu.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBuildGpu.Font = new Font("Segoe UI", 11F);
            this.cmbBuildGpu.SelectedIndexChanged += new System.EventHandler(this.Build_Changed);
            this.tlpBuild.Controls.Add(this.cmbBuildGpu, 1, 5);

            // lblBuildCooler
            this.lblBuildCooler.Text = "Хөргөгч";
            this.lblBuildCooler.Dock = DockStyle.Fill;
            this.lblBuildCooler.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblBuildCooler.TextAlign = ContentAlignment.MiddleLeft;
            this.tlpBuild.Controls.Add(this.lblBuildCooler, 0, 6);

            // cmbBuildCooler
            this.cmbBuildCooler.Tag = "cooler";
            this.cmbBuildCooler.Dock = DockStyle.Fill;
            this.cmbBuildCooler.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBuildCooler.Font = new Font("Segoe UI", 11F);
            this.cmbBuildCooler.SelectedIndexChanged += new System.EventHandler(this.Build_Changed);
            this.tlpBuild.Controls.Add(this.cmbBuildCooler, 1, 6);

            // lblBuildPsu
            this.lblBuildPsu.Text = "Тэжээлийн блок";
            this.lblBuildPsu.Dock = DockStyle.Fill;
            this.lblBuildPsu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblBuildPsu.TextAlign = ContentAlignment.MiddleLeft;
            this.tlpBuild.Controls.Add(this.lblBuildPsu, 0, 7);

            // cmbBuildPsu
            this.cmbBuildPsu.Tag = "psu";
            this.cmbBuildPsu.Dock = DockStyle.Fill;
            this.cmbBuildPsu.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBuildPsu.Font = new Font("Segoe UI", 11F);
            this.cmbBuildPsu.SelectedIndexChanged += new System.EventHandler(this.Build_Changed);
            this.tlpBuild.Controls.Add(this.cmbBuildPsu, 1, 7);

            // lblBuildTotal
            this.lblBuildTotal.AutoSize = true;
            this.lblBuildTotal.Location = new Point(20, 485);
            this.lblBuildTotal.Text = "Нийт: 0₮";
            this.lblBuildTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblBuildTotal.ForeColor = Color.FromArgb(13, 148, 136);
            this.pnlBuild.Controls.Add(this.lblBuildTotal);

            // btnBuildCart
            this.btnBuildCart.Location = new Point(420, 480);
            this.btnBuildCart.Size = new Size(240, 44);
            this.btnBuildCart.Text = "Бүгдийг сагсанд нэмэх";
            this.btnBuildCart.BackColor = Color.FromArgb(13, 148, 136);
            this.btnBuildCart.ForeColor = Color.White;
            this.btnBuildCart.FlatStyle = FlatStyle.Flat;
            this.btnBuildCart.Cursor = Cursors.Hand;
            this.btnBuildCart.Click += new System.EventHandler(this.btnBuildCart_Click);
            this.btnBuildCart.FlatAppearance.BorderSize = 0;
            this.pnlBuild.Controls.Add(this.btnBuildCart);

            // tpCart
            this.tpCart.Text = "Сагс";
            this.tpCart.BackColor = Color.FromArgb(243, 246, 249);
            this.tpCart.UseVisualStyleBackColor = false;
            this.tabMain.Controls.Add(this.tpCart);

            // colId
            this.colId.Name = "colId";
            this.colId.HeaderText = "Id";
            this.colId.Visible = false;

            // colName
            this.colName.Name = "colName";
            this.colName.HeaderText = "Бараа";
            this.colName.ReadOnly = true;
            this.colName.FillWeight = 300F;

            // colPrice
            this.colPrice.Name = "colPrice";
            this.colPrice.HeaderText = "Үнэ";
            this.colPrice.ReadOnly = true;

            // colQty
            this.colQty.Name = "colQty";
            this.colQty.HeaderText = "Тоо";

            // colSum
            this.colSum.Name = "colSum";
            this.colSum.HeaderText = "Дүн";
            this.colSum.ReadOnly = true;

            // colDel
            this.colDel.Name = "colDel";
            this.colDel.HeaderText = "";
            this.colDel.Text = "Хасах";
            this.colDel.UseColumnTextForButtonValue = true;

            // dgvCart
            this.dgvCart.Dock = DockStyle.Fill;
            this.dgvCart.BackgroundColor = Color.White;
            this.dgvCart.BorderStyle = BorderStyle.None;
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.ReadOnly = false;
            this.dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.CellEndEdit += new DataGridViewCellEventHandler(this.dgvCart_CellEndEdit);
            this.dgvCart.CellContentClick += new DataGridViewCellEventHandler(this.dgvCart_CellContentClick);
            this.dgvCart.RowTemplate.Height = 34;
            this.dgvCart.Columns.AddRange(new DataGridViewColumn[] { this.colId, this.colName, this.colPrice, this.colQty, this.colSum, this.colDel });
            this.tpCart.Controls.Add(this.dgvCart);

            // pnlCheckout
            this.pnlCheckout.Dock = DockStyle.Right;
            this.pnlCheckout.Width = 380;
            this.pnlCheckout.BackColor = Color.White;
            this.tpCart.Controls.Add(this.pnlCheckout);

            // lblCheckTitle
            this.lblCheckTitle.AutoSize = true;
            this.lblCheckTitle.Location = new Point(20, 15);
            this.lblCheckTitle.Text = "Төлбөр, хүргэлт";
            this.lblCheckTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblCheckTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.pnlCheckout.Controls.Add(this.lblCheckTitle);

            // lblCartTotal
            this.lblCartTotal.AutoSize = true;
            this.lblCartTotal.Location = new Point(20, 55);
            this.lblCartTotal.Text = "Нийт: 0₮";
            this.lblCartTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblCartTotal.ForeColor = Color.FromArgb(13, 148, 136);
            this.pnlCheckout.Controls.Add(this.lblCartTotal);

            // lblAddr
            this.lblAddr.AutoSize = true;
            this.lblAddr.Location = new Point(20, 105);
            this.lblAddr.Text = "Хүргэлтийн хаяг";
            this.pnlCheckout.Controls.Add(this.lblAddr);

            // txtAddress
            this.txtAddress.Location = new Point(20, 128);
            this.txtAddress.Size = new Size(330, 27);
            this.txtAddress.Multiline = true;
            this.txtAddress.Height = 60;
            this.pnlCheckout.Controls.Add(this.txtAddress);

            // lblPhone
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new Point(20, 198);
            this.lblPhone.Text = "Утас";
            this.pnlCheckout.Controls.Add(this.lblPhone);

            // txtPhone
            this.txtPhone.Location = new Point(20, 221);
            this.txtPhone.Size = new Size(330, 27);
            this.pnlCheckout.Controls.Add(this.txtPhone);

            // lblPay
            this.lblPay.AutoSize = true;
            this.lblPay.Location = new Point(20, 260);
            this.lblPay.Text = "Төлбөрийн хэлбэр";
            this.pnlCheckout.Controls.Add(this.lblPay);

            // cmbPay
            this.cmbPay.Location = new Point(20, 283);
            this.cmbPay.Width = 330;
            this.cmbPay.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPay.Items.AddRange(new object[] { "Бэлэн", "Карт", "QPay", "Дансаар" });
            this.pnlCheckout.Controls.Add(this.cmbPay);

            // btnOrder
            this.btnOrder.Location = new Point(20, 335);
            this.btnOrder.Size = new Size(330, 48);
            this.btnOrder.Text = "Захиалга баталгаажуулах";
            this.btnOrder.BackColor = Color.FromArgb(245, 158, 11);
            this.btnOrder.ForeColor = Color.FromArgb(15, 23, 42);
            this.btnOrder.FlatStyle = FlatStyle.Flat;
            this.btnOrder.Cursor = Cursors.Hand;
            this.btnOrder.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            this.btnOrder.FlatAppearance.BorderSize = 0;
            this.pnlCheckout.Controls.Add(this.btnOrder);

            // tpLogin
            this.tpLogin.Text = "Нэвтрэх";
            this.tpLogin.BackColor = Color.FromArgb(243, 246, 249);
            this.tpLogin.UseVisualStyleBackColor = false;
            this.tabMain.Controls.Add(this.tpLogin);

            // grpLogin
            this.grpLogin.Location = new Point(40, 30);
            this.grpLogin.Size = new Size(420, 290);
            this.grpLogin.Text = "Нэвтрэх";
            this.grpLogin.Font = new Font("Segoe UI", 11F);
            this.grpLogin.BackColor = Color.White;
            this.tpLogin.Controls.Add(this.grpLogin);

            // lblLEmail
            this.lblLEmail.AutoSize = true;
            this.lblLEmail.Location = new Point(20, 40);
            this.lblLEmail.Text = "И-мэйл";
            this.grpLogin.Controls.Add(this.lblLEmail);

            // txtLEmail
            this.txtLEmail.Location = new Point(20, 63);
            this.txtLEmail.Size = new Size(370, 27);
            this.grpLogin.Controls.Add(this.txtLEmail);

            // lblLPass
            this.lblLPass.AutoSize = true;
            this.lblLPass.Location = new Point(20, 103);
            this.lblLPass.Text = "Нууц үг";
            this.grpLogin.Controls.Add(this.lblLPass);

            // txtLPass
            this.txtLPass.Location = new Point(20, 126);
            this.txtLPass.Size = new Size(370, 27);
            this.txtLPass.PasswordChar = '●';
            this.grpLogin.Controls.Add(this.txtLPass);

            // btnLogin
            this.btnLogin.Location = new Point(20, 175);
            this.btnLogin.Size = new Size(370, 44);
            this.btnLogin.Text = "Нэвтрэх";
            this.btnLogin.BackColor = Color.FromArgb(13, 148, 136);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.grpLogin.Controls.Add(this.btnLogin);

            // lblLHint
            this.lblLHint.AutoSize = true;
            this.lblLHint.Location = new Point(20, 235);
            this.lblLHint.Text = "Туршилт: admin@technest.mn / admin123";
            this.lblLHint.ForeColor = Color.Gray;
            this.lblLHint.Font = new Font("Segoe UI", 9F);
            this.grpLogin.Controls.Add(this.lblLHint);

            // grpRegister
            this.grpRegister.Location = new Point(500, 30);
            this.grpRegister.Size = new Size(420, 380);
            this.grpRegister.Text = "Бүртгүүлэх";
            this.grpRegister.Font = new Font("Segoe UI", 11F);
            this.grpRegister.BackColor = Color.White;
            this.tpLogin.Controls.Add(this.grpRegister);

            // lblRName
            this.lblRName.AutoSize = true;
            this.lblRName.Location = new Point(20, 40);
            this.lblRName.Text = "Нэр";
            this.grpRegister.Controls.Add(this.lblRName);

            // txtRName
            this.txtRName.Location = new Point(20, 63);
            this.txtRName.Size = new Size(370, 27);
            this.grpRegister.Controls.Add(this.txtRName);

            // lblREmail
            this.lblREmail.AutoSize = true;
            this.lblREmail.Location = new Point(20, 103);
            this.lblREmail.Text = "И-мэйл";
            this.grpRegister.Controls.Add(this.lblREmail);

            // txtREmail
            this.txtREmail.Location = new Point(20, 126);
            this.txtREmail.Size = new Size(370, 27);
            this.grpRegister.Controls.Add(this.txtREmail);

            // lblRPhone
            this.lblRPhone.AutoSize = true;
            this.lblRPhone.Location = new Point(20, 166);
            this.lblRPhone.Text = "Утас";
            this.grpRegister.Controls.Add(this.lblRPhone);

            // txtRPhone
            this.txtRPhone.Location = new Point(20, 189);
            this.txtRPhone.Size = new Size(370, 27);
            this.grpRegister.Controls.Add(this.txtRPhone);

            // lblRPass
            this.lblRPass.AutoSize = true;
            this.lblRPass.Location = new Point(20, 229);
            this.lblRPass.Text = "Нууц үг (6+ тэмдэгт)";
            this.grpRegister.Controls.Add(this.lblRPass);

            // txtRPass
            this.txtRPass.Location = new Point(20, 252);
            this.txtRPass.Size = new Size(370, 27);
            this.txtRPass.PasswordChar = '●';
            this.grpRegister.Controls.Add(this.txtRPass);

            // btnRegister
            this.btnRegister.Location = new Point(20, 310);
            this.btnRegister.Size = new Size(370, 44);
            this.btnRegister.Text = "Бүртгүүлэх";
            this.btnRegister.BackColor = Color.FromArgb(15, 23, 42);
            this.btnRegister.ForeColor = Color.White;
            this.btnRegister.FlatStyle = FlatStyle.Flat;
            this.btnRegister.Cursor = Cursors.Hand;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.grpRegister.Controls.Add(this.btnRegister);

            // tpProfile
            this.tpProfile.Text = "Профайл";
            this.tpProfile.BackColor = Color.FromArgb(243, 246, 249);
            this.tpProfile.UseVisualStyleBackColor = false;
            this.tabMain.Controls.Add(this.tpProfile);

            // colOId
            this.colOId.Name = "colOId";
            this.colOId.HeaderText = "Дугаар";
            this.colOId.DataPropertyName = "Дугаар";
            this.colOId.FillWeight = 60F;

            // colODate
            this.colODate.Name = "colODate";
            this.colODate.HeaderText = "Огноо";
            this.colODate.DataPropertyName = "Огноо";
            this.colODate.FillWeight = 80F;

            // colOItems
            this.colOItems.Name = "colOItems";
            this.colOItems.HeaderText = "Бараа";
            this.colOItems.DataPropertyName = "Бараа";
            this.colOItems.FillWeight = 300F;

            // colOTotal
            this.colOTotal.Name = "colOTotal";
            this.colOTotal.HeaderText = "Дүн";
            this.colOTotal.DataPropertyName = "Дүн";
            this.colOTotal.FillWeight = 80F;

            // colOPay
            this.colOPay.Name = "colOPay";
            this.colOPay.HeaderText = "Төлбөр";
            this.colOPay.DataPropertyName = "Төлбөр";
            this.colOPay.FillWeight = 70F;

            // colOStatus
            this.colOStatus.Name = "colOStatus";
            this.colOStatus.HeaderText = "Төлөв";
            this.colOStatus.DataPropertyName = "Төлөв";
            this.colOStatus.FillWeight = 90F;

            // dgvOrders
            this.dgvOrders.Dock = DockStyle.Fill;
            this.dgvOrders.BackgroundColor = Color.White;
            this.dgvOrders.BorderStyle = BorderStyle.None;
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.RowTemplate.Height = 34;
            this.dgvOrders.Columns.AddRange(new DataGridViewColumn[] { this.colOId, this.colODate, this.colOItems, this.colOTotal, this.colOPay, this.colOStatus });
            this.tpProfile.Controls.Add(this.dgvOrders);

            // lblOrdersTitle
            this.lblOrdersTitle.Dock = DockStyle.Top;
            this.lblOrdersTitle.Height = 40;
            this.lblOrdersTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblOrdersTitle.Text = "Миний захиалгууд";
            this.lblOrdersTitle.TextAlign = ContentAlignment.MiddleLeft;
            this.tpProfile.Controls.Add(this.lblOrdersTitle);

            // pnlProfile
            this.pnlProfile.Dock = DockStyle.Left;
            this.pnlProfile.Width = 430;
            this.tpProfile.Controls.Add(this.pnlProfile);

            // grpProfile
            this.grpProfile.Location = new Point(10, 10);
            this.grpProfile.Size = new Size(400, 410);
            this.grpProfile.Text = "Хувийн мэдээлэл";
            this.grpProfile.Font = new Font("Segoe UI", 11F);
            this.grpProfile.BackColor = Color.White;
            this.pnlProfile.Controls.Add(this.grpProfile);

            // lblPName
            this.lblPName.AutoSize = true;
            this.lblPName.Location = new Point(20, 35);
            this.lblPName.Text = "Нэр";
            this.grpProfile.Controls.Add(this.lblPName);

            // txtPName
            this.txtPName.Location = new Point(20, 58);
            this.txtPName.Size = new Size(360, 27);
            this.grpProfile.Controls.Add(this.txtPName);

            // lblPEmail
            this.lblPEmail.AutoSize = true;
            this.lblPEmail.Location = new Point(20, 95);
            this.lblPEmail.Text = "И-мэйл";
            this.grpProfile.Controls.Add(this.lblPEmail);

            // txtPEmail
            this.txtPEmail.Location = new Point(20, 118);
            this.txtPEmail.Size = new Size(360, 27);
            this.txtPEmail.ReadOnly = true;
            this.grpProfile.Controls.Add(this.txtPEmail);

            // lblPPhone
            this.lblPPhone.AutoSize = true;
            this.lblPPhone.Location = new Point(20, 155);
            this.lblPPhone.Text = "Утас";
            this.grpProfile.Controls.Add(this.lblPPhone);

            // txtPPhone
            this.txtPPhone.Location = new Point(20, 178);
            this.txtPPhone.Size = new Size(360, 27);
            this.grpProfile.Controls.Add(this.txtPPhone);

            // lblPAddr
            this.lblPAddr.AutoSize = true;
            this.lblPAddr.Location = new Point(20, 215);
            this.lblPAddr.Text = "Хаяг";
            this.grpProfile.Controls.Add(this.lblPAddr);

            // txtPAddr
            this.txtPAddr.Location = new Point(20, 238);
            this.txtPAddr.Size = new Size(360, 27);
            this.grpProfile.Controls.Add(this.txtPAddr);

            // lblPPass
            this.lblPPass.AutoSize = true;
            this.lblPPass.Location = new Point(20, 275);
            this.lblPPass.Text = "Шинэ нууц үг (заавал биш)";
            this.grpProfile.Controls.Add(this.lblPPass);

            // txtPPass
            this.txtPPass.Location = new Point(20, 298);
            this.txtPPass.Size = new Size(360, 27);
            this.txtPPass.PasswordChar = '●';
            this.grpProfile.Controls.Add(this.txtPPass);

            // btnPSave
            this.btnPSave.Location = new Point(20, 345);
            this.btnPSave.Size = new Size(175, 40);
            this.btnPSave.Text = "Хадгалах";
            this.btnPSave.BackColor = Color.FromArgb(13, 148, 136);
            this.btnPSave.ForeColor = Color.White;
            this.btnPSave.FlatStyle = FlatStyle.Flat;
            this.btnPSave.Cursor = Cursors.Hand;
            this.btnPSave.Click += new System.EventHandler(this.btnPSave_Click);
            this.btnPSave.FlatAppearance.BorderSize = 0;
            this.grpProfile.Controls.Add(this.btnPSave);

            // btnLogout
            this.btnLogout.Location = new Point(205, 345);
            this.btnLogout.Size = new Size(175, 40);
            this.btnLogout.Text = "Гарах";
            this.btnLogout.BackColor = Color.FromArgb(243, 246, 249);
            this.btnLogout.ForeColor = Color.FromArgb(15, 23, 42);
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.grpProfile.Controls.Add(this.btnLogout);

            // tpCompare
            this.tpCompare.Text = "Харьцуулах";
            this.tpCompare.BackColor = Color.FromArgb(243, 246, 249);
            this.tpCompare.UseVisualStyleBackColor = false;
            this.tabMain.Controls.Add(this.tpCompare);

            // colCmpKey
            this.colCmpKey.Name = "colCmpKey";
            this.colCmpKey.HeaderText = "";
            this.colCmpKey.FillWeight = 40F;
            this.colCmpKey.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // colCmp1
            this.colCmp1.Name = "colCmp1";
            this.colCmp1.HeaderText = "";
            this.colCmp1.Visible = false;

            // colCmp2
            this.colCmp2.Name = "colCmp2";
            this.colCmp2.HeaderText = "";
            this.colCmp2.Visible = false;

            // colCmp3
            this.colCmp3.Name = "colCmp3";
            this.colCmp3.HeaderText = "";
            this.colCmp3.Visible = false;

            // colCmp4
            this.colCmp4.Name = "colCmp4";
            this.colCmp4.HeaderText = "";
            this.colCmp4.Visible = false;

            // dgvCompare
            this.dgvCompare.Dock = DockStyle.Fill;
            this.dgvCompare.BackgroundColor = Color.White;
            this.dgvCompare.BorderStyle = BorderStyle.None;
            this.dgvCompare.AllowUserToAddRows = false;
            this.dgvCompare.RowHeadersVisible = false;
            this.dgvCompare.ReadOnly = true;
            this.dgvCompare.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCompare.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCompare.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvCompare.RowTemplate.Height = 34;
            this.dgvCompare.Columns.AddRange(new DataGridViewColumn[] { this.colCmpKey, this.colCmp1, this.colCmp2, this.colCmp3, this.colCmp4 });
            this.dgvCompare.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvCompare.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.tpCompare.Controls.Add(this.dgvCompare);

            // pnlCompareTop
            this.pnlCompareTop.Dock = DockStyle.Top;
            this.pnlCompareTop.Height = 54;
            this.tpCompare.Controls.Add(this.pnlCompareTop);

            // lblCompareTitle
            this.lblCompareTitle.AutoSize = true;
            this.lblCompareTitle.Location = new Point(10, 12);
            this.lblCompareTitle.Text = "Бараа харьцуулах (4 хүртэл)";
            this.lblCompareTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblCompareTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.pnlCompareTop.Controls.Add(this.lblCompareTitle);

            // btnCompareClear
            this.btnCompareClear.Location = new Point(360, 10);
            this.btnCompareClear.Size = new Size(120, 34);
            this.btnCompareClear.Text = "Цэвэрлэх";
            this.btnCompareClear.BackColor = Color.FromArgb(243, 246, 249);
            this.btnCompareClear.ForeColor = Color.FromArgb(15, 23, 42);
            this.btnCompareClear.FlatStyle = FlatStyle.Flat;
            this.btnCompareClear.Cursor = Cursors.Hand;
            this.btnCompareClear.Click += new System.EventHandler(this.btnCompareClear_Click);
            this.btnCompareClear.FlatAppearance.BorderSize = 0;
            this.pnlCompareTop.Controls.Add(this.btnCompareClear);

            // tpInfo
            this.tpInfo.Text = "Мэдээлэл";
            this.tpInfo.BackColor = Color.FromArgb(243, 246, 249);
            this.tpInfo.UseVisualStyleBackColor = false;
            this.tabMain.Controls.Add(this.tpInfo);

            // tabInfo
            this.tabInfo.Dock = DockStyle.Fill;
            this.tabInfo.Font = new Font("Segoe UI", 11F);
            this.tpInfo.Controls.Add(this.tabInfo);

            // tpNews
            this.tpNews.Text = "Мэдээ, зөвлөгөө";
            this.tpNews.BackColor = Color.FromArgb(243, 246, 249);
            this.tpNews.UseVisualStyleBackColor = false;
            this.tabInfo.Controls.Add(this.tpNews);

            // txtNews
            this.txtNews.Dock = DockStyle.Fill;
            this.txtNews.Multiline = true;
            this.txtNews.ReadOnly = true;
            this.txtNews.BackColor = Color.White;
            this.txtNews.Font = new Font("Segoe UI", 12F);
            this.txtNews.ScrollBars = ScrollBars.Vertical;
            this.txtNews.BorderStyle = BorderStyle.None;
            this.tpNews.Controls.Add(this.txtNews);

            // lstNews
            this.lstNews.Dock = DockStyle.Left;
            this.lstNews.Width = 340;
            this.lstNews.Font = new Font("Segoe UI", 11F);
            this.lstNews.IntegralHeight = false;
            this.lstNews.SelectedIndexChanged += new System.EventHandler(this.lstNews_SelectedIndexChanged);
            this.tpNews.Controls.Add(this.lstNews);

            // tpCare
            this.tpCare.Text = "PC Care";
            this.tpCare.BackColor = Color.FromArgb(243, 246, 249);
            this.tpCare.UseVisualStyleBackColor = false;
            this.tabInfo.Controls.Add(this.tpCare);

            // lblCareTitle
            this.lblCareTitle.AutoSize = true;
            this.lblCareTitle.Location = new Point(20, 15);
            this.lblCareTitle.Text = "PC Care – засвар, цэвэрлэгээ, шинэчлэлт";
            this.lblCareTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblCareTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.tpCare.Controls.Add(this.lblCareTitle);

            // lblCareInfo
            this.lblCareInfo.AutoSize = true;
            this.lblCareInfo.Location = new Point(22, 50);
            this.lblCareInfo.Text = "• Цэвэрлэгээ, термо тос солих – 45,000₮\r\n• Windows суулгах – 35,000₮\r\n• Эд анги шинэчлэх – 25,000₮ + эд анги\r\n• Оношилгоо – үнэгүй";
            this.tpCare.Controls.Add(this.lblCareInfo);

            // lblCName
            this.lblCName.AutoSize = true;
            this.lblCName.Location = new Point(20, 150);
            this.lblCName.Text = "Нэр";
            this.tpCare.Controls.Add(this.lblCName);

            // txtCName
            this.txtCName.Location = new Point(20, 173);
            this.txtCName.Size = new Size(350, 27);
            this.tpCare.Controls.Add(this.txtCName);

            // lblCPhone
            this.lblCPhone.AutoSize = true;
            this.lblCPhone.Location = new Point(20, 210);
            this.lblCPhone.Text = "Утас";
            this.tpCare.Controls.Add(this.lblCPhone);

            // txtCPhone
            this.txtCPhone.Location = new Point(20, 233);
            this.txtCPhone.Size = new Size(350, 27);
            this.tpCare.Controls.Add(this.txtCPhone);

            // lblCService
            this.lblCService.AutoSize = true;
            this.lblCService.Location = new Point(20, 270);
            this.lblCService.Text = "Үйлчилгээ";
            this.tpCare.Controls.Add(this.lblCService);

            // cmbCService
            this.cmbCService.Location = new Point(20, 293);
            this.cmbCService.Width = 350;
            this.cmbCService.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCService.Items.AddRange(new object[] { "Цэвэрлэгээ", "Windows суулгах", "Эд анги шинэчлэх", "Оношилгоо" });
            this.tpCare.Controls.Add(this.cmbCService);

            // lblCDate
            this.lblCDate.AutoSize = true;
            this.lblCDate.Location = new Point(20, 330);
            this.lblCDate.Text = "Очих өдөр";
            this.tpCare.Controls.Add(this.lblCDate);

            // dtpCDate
            this.dtpCDate.Location = new Point(20, 353);
            this.dtpCDate.Width = 350;
            this.tpCare.Controls.Add(this.dtpCDate);

            // lblCNote
            this.lblCNote.AutoSize = true;
            this.lblCNote.Location = new Point(20, 390);
            this.lblCNote.Text = "Тайлбар";
            this.tpCare.Controls.Add(this.lblCNote);

            // txtCNote
            this.txtCNote.Location = new Point(20, 413);
            this.txtCNote.Size = new Size(350, 27);
            this.txtCNote.Multiline = true;
            this.txtCNote.Height = 60;
            this.tpCare.Controls.Add(this.txtCNote);

            // btnCareSend
            this.btnCareSend.Location = new Point(20, 485);
            this.btnCareSend.Size = new Size(350, 42);
            this.btnCareSend.Text = "Цаг захиалах";
            this.btnCareSend.BackColor = Color.FromArgb(13, 148, 136);
            this.btnCareSend.ForeColor = Color.White;
            this.btnCareSend.FlatStyle = FlatStyle.Flat;
            this.btnCareSend.Cursor = Cursors.Hand;
            this.btnCareSend.Click += new System.EventHandler(this.btnCareSend_Click);
            this.btnCareSend.FlatAppearance.BorderSize = 0;
            this.tpCare.Controls.Add(this.btnCareSend);

            // tpHelp
            this.tpHelp.Text = "Тусламж";
            this.tpHelp.BackColor = Color.FromArgb(243, 246, 249);
            this.tpHelp.UseVisualStyleBackColor = false;
            this.tabInfo.Controls.Add(this.tpHelp);

            // txtHelp
            this.txtHelp.Dock = DockStyle.Fill;
            this.txtHelp.Multiline = true;
            this.txtHelp.ReadOnly = true;
            this.txtHelp.BackColor = Color.White;
            this.txtHelp.BorderStyle = BorderStyle.None;
            this.txtHelp.Font = new Font("Segoe UI", 12F);
            this.txtHelp.Text = "Түгээмэл асуулт, хариулт\r\n\r\n❓ Хүргэлт хэд хоног болох вэ?\r\nУлаанбаатар хотод 24 цагийн дотор, орон нутагт 2–4 хоногт хүргэнэ.\r\n\r\n❓ Бараагаа буцааж болох уу?\r\nХудалдан авснаас хойш 7 хоногийн дотор савлагаа бүтэн бол буцаана.\r\n\r\n❓ Баталгаат хугацаа хэд вэ?\r\nКомпьютер, эд анги 1 жил, дагалдах хэрэгсэл 6 сар.\r\n\r\n❓ Ямар төлбөрийн хэлбэр байдаг вэ?\r\nБэлэн, карт, QPay, дансаар шилжүүлэх.\r\n\r\n❓ PC Build-ээр угсарсан компьютерийг угсарч өгөх үү?\r\nТийм, угсралт болон Windows суулгалт үнэгүй.";
            this.tpHelp.Controls.Add(this.txtHelp);

            // tpAbout
            this.tpAbout.Text = "Бидний тухай";
            this.tpAbout.BackColor = Color.FromArgb(243, 246, 249);
            this.tpAbout.UseVisualStyleBackColor = false;
            this.tabInfo.Controls.Add(this.tpAbout);

            // txtAbout
            this.txtAbout.Dock = DockStyle.Fill;
            this.txtAbout.Multiline = true;
            this.txtAbout.ReadOnly = true;
            this.txtAbout.BackColor = Color.White;
            this.txtAbout.BorderStyle = BorderStyle.None;
            this.txtAbout.Font = new Font("Segoe UI", 12F);
            this.txtAbout.Text = "ТехНест – компьютер, электрон барааны цахим дэлгүүр\r\n\r\nБид 2020 оноос хойш тоглоомын болон оффисын компьютер, эд анги, дагалдах хэрэгслийг баталгаатай, хямд үнээр нийлүүлж байна.\r\n\r\nСАЛБАРУУД\r\n• Төв салбар – СБД, Энхтайвны өргөн чөлөө, Тэх Плаза 2 давхар\r\n• Зайсан салбар – ХУД, Зайсан худалдааны төв\r\n• Нарантуул салбар – БЗД, Нарантуул ХТ\r\n\r\nХОЛБОО БАРИХ\r\nУтас: 7700-1122\r\nИ-мэйл: info@technest.mn\r\nЦагийн хуваарь: Даваа–Ням 10:00–20:00";
            this.tpAbout.Controls.Add(this.txtAbout);

            // tpAdmin
            this.tpAdmin.Text = "Админ";
            this.tpAdmin.BackColor = Color.FromArgb(243, 246, 249);
            this.tpAdmin.UseVisualStyleBackColor = false;
            this.tabMain.Controls.Add(this.tpAdmin);

            // tabAdmin
            this.tabAdmin.Dock = DockStyle.Fill;
            this.tabAdmin.Font = new Font("Segoe UI", 10F);
            this.tabAdmin.SelectedIndexChanged += new System.EventHandler(this.tabAdmin_SelectedIndexChanged);
            this.tpAdmin.Controls.Add(this.tabAdmin);

            // tpADash
            this.tpADash.Text = "Самбар";
            this.tpADash.BackColor = Color.FromArgb(243, 246, 249);
            this.tpADash.UseVisualStyleBackColor = false;
            this.tabAdmin.Controls.Add(this.tpADash);

            // dgvDash
            this.dgvDash.Dock = DockStyle.Fill;
            this.dgvDash.BackgroundColor = Color.White;
            this.dgvDash.BorderStyle = BorderStyle.None;
            this.dgvDash.AllowUserToAddRows = false;
            this.dgvDash.RowHeadersVisible = false;
            this.dgvDash.ReadOnly = true;
            this.dgvDash.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDash.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDash.RowTemplate.Height = 34;
            this.tpADash.Controls.Add(this.dgvDash);

            // lblDashTitle
            this.lblDashTitle.Dock = DockStyle.Top;
            this.lblDashTitle.Height = 34;
            this.lblDashTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblDashTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblDashTitle.Text = "Шилдэг борлуулалттай бараа";
            this.lblDashTitle.TextAlign = ContentAlignment.MiddleLeft;
            this.tpADash.Controls.Add(this.lblDashTitle);

            // flowStats
            this.flowStats.Dock = DockStyle.Top;
            this.flowStats.Height = 120;
            this.tpADash.Controls.Add(this.flowStats);

            // lblStatProducts
            this.lblStatProducts.Size = new Size(260, 100);
            this.lblStatProducts.BackColor = Color.White;
            this.lblStatProducts.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblStatProducts.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblStatProducts.TextAlign = ContentAlignment.MiddleCenter;
            this.lblStatProducts.Margin = new Padding(10);
            this.flowStats.Controls.Add(this.lblStatProducts);

            // lblStatOrders
            this.lblStatOrders.Size = new Size(260, 100);
            this.lblStatOrders.BackColor = Color.White;
            this.lblStatOrders.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblStatOrders.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblStatOrders.TextAlign = ContentAlignment.MiddleCenter;
            this.lblStatOrders.Margin = new Padding(10);
            this.flowStats.Controls.Add(this.lblStatOrders);

            // lblStatRevenue
            this.lblStatRevenue.Size = new Size(260, 100);
            this.lblStatRevenue.BackColor = Color.White;
            this.lblStatRevenue.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblStatRevenue.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblStatRevenue.TextAlign = ContentAlignment.MiddleCenter;
            this.lblStatRevenue.Margin = new Padding(10);
            this.flowStats.Controls.Add(this.lblStatRevenue);

            // lblStatCustomers
            this.lblStatCustomers.Size = new Size(260, 100);
            this.lblStatCustomers.BackColor = Color.White;
            this.lblStatCustomers.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblStatCustomers.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblStatCustomers.TextAlign = ContentAlignment.MiddleCenter;
            this.lblStatCustomers.Margin = new Padding(10);
            this.flowStats.Controls.Add(this.lblStatCustomers);

            // tpAProducts
            this.tpAProducts.Text = "Бүтээгдэхүүн";
            this.tpAProducts.BackColor = Color.FromArgb(243, 246, 249);
            this.tpAProducts.UseVisualStyleBackColor = false;
            this.tabAdmin.Controls.Add(this.tpAProducts);

            // colAId
            this.colAId.Name = "colAId";
            this.colAId.HeaderText = "Id";
            this.colAId.DataPropertyName = "Id";
            this.colAId.FillWeight = 40F;
            this.colAId.ReadOnly = true;

            // colACat
            this.colACat.Name = "colACat";
            this.colACat.HeaderText = "Cat";
            this.colACat.DataPropertyName = "Cat";
            this.colACat.FillWeight = 60F;

            // colAPart
            this.colAPart.Name = "colAPart";
            this.colAPart.HeaderText = "Part";
            this.colAPart.DataPropertyName = "Part";
            this.colAPart.FillWeight = 70F;

            // colAName
            this.colAName.Name = "colAName";
            this.colAName.HeaderText = "Name";
            this.colAName.DataPropertyName = "Name";
            this.colAName.FillWeight = 220F;

            // colABrand
            this.colABrand.Name = "colABrand";
            this.colABrand.HeaderText = "Brand";
            this.colABrand.DataPropertyName = "Brand";
            this.colABrand.FillWeight = 80F;

            // colAPrice
            this.colAPrice.Name = "colAPrice";
            this.colAPrice.HeaderText = "Price";
            this.colAPrice.DataPropertyName = "Price";
            this.colAPrice.FillWeight = 80F;

            // colAOldPrice
            this.colAOldPrice.Name = "colAOldPrice";
            this.colAOldPrice.HeaderText = "OldPrice";
            this.colAOldPrice.DataPropertyName = "OldPrice";
            this.colAOldPrice.FillWeight = 80F;

            // colARating
            this.colARating.Name = "colARating";
            this.colARating.HeaderText = "Rating";
            this.colARating.DataPropertyName = "Rating";
            this.colARating.FillWeight = 50F;

            // colAStock
            this.colAStock.Name = "colAStock";
            this.colAStock.HeaderText = "Stock";
            this.colAStock.DataPropertyName = "Stock";
            this.colAStock.FillWeight = 50F;

            // colADescr
            this.colADescr.Name = "colADescr";
            this.colADescr.HeaderText = "Descr";
            this.colADescr.DataPropertyName = "Descr";
            this.colADescr.FillWeight = 160F;

            // colASpecs
            this.colASpecs.Name = "colASpecs";
            this.colASpecs.HeaderText = "Specs";
            this.colASpecs.DataPropertyName = "Specs";
            this.colASpecs.FillWeight = 160F;

            // colAImage
            this.colAImage.Name = "colAImage";
            this.colAImage.HeaderText = "Image";
            this.colAImage.DataPropertyName = "Image";
            this.colAImage.FillWeight = 70F;
            this.colAImage.ImageLayout = DataGridViewImageCellLayout.Zoom;
            this.colAImage.ReadOnly = true;
            this.colAImage.DefaultCellStyle.NullValue = null;

            // dgvAProducts
            this.dgvAProducts.Dock = DockStyle.Fill;
            this.dgvAProducts.BackgroundColor = Color.White;
            this.dgvAProducts.BorderStyle = BorderStyle.None;
            this.dgvAProducts.AllowUserToAddRows = true;
            this.dgvAProducts.RowHeadersVisible = false;
            this.dgvAProducts.ReadOnly = false;
            this.dgvAProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAProducts.DataError += new DataGridViewDataErrorEventHandler(this.dgvAProducts_DataError);
            this.dgvAProducts.RowTemplate.Height = 34;
            this.dgvAProducts.RowTemplate.Height = 50;
            this.dgvAProducts.Columns.AddRange(new DataGridViewColumn[] { this.colAId, this.colACat, this.colAPart, this.colAName, this.colABrand, this.colAPrice, this.colAOldPrice, this.colARating, this.colAStock, this.colADescr, this.colASpecs, this.colAImage });
            this.tpAProducts.Controls.Add(this.dgvAProducts);

            // pnlAProducts
            this.pnlAProducts.Dock = DockStyle.Top;
            this.pnlAProducts.Height = 50;
            this.tpAProducts.Controls.Add(this.pnlAProducts);

            // btnAImage
            this.btnAImage.Location = new Point(10, 8);
            this.btnAImage.Size = new Size(200, 34);
            this.btnAImage.Text = "Сонгосон бараанд зураг";
            this.btnAImage.BackColor = Color.FromArgb(243, 246, 249);
            this.btnAImage.ForeColor = Color.FromArgb(15, 23, 42);
            this.btnAImage.FlatStyle = FlatStyle.Flat;
            this.btnAImage.Cursor = Cursors.Hand;
            this.btnAImage.Click += new System.EventHandler(this.btnAImage_Click);
            this.btnAImage.FlatAppearance.BorderSize = 0;
            this.pnlAProducts.Controls.Add(this.btnAImage);

            // btnASave
            this.btnASave.Location = new Point(220, 8);
            this.btnASave.Size = new Size(150, 34);
            this.btnASave.Text = "Хадгалах";
            this.btnASave.BackColor = Color.FromArgb(13, 148, 136);
            this.btnASave.ForeColor = Color.White;
            this.btnASave.FlatStyle = FlatStyle.Flat;
            this.btnASave.Cursor = Cursors.Hand;
            this.btnASave.Click += new System.EventHandler(this.btnASave_Click);
            this.btnASave.FlatAppearance.BorderSize = 0;
            this.pnlAProducts.Controls.Add(this.btnASave);

            // lblAHint
            this.lblAHint.AutoSize = true;
            this.lblAHint.Location = new Point(385, 15);
            this.lblAHint.Text = "Мөр нэмэх, засах, устгах (Delete товч) → Хадгалах";
            this.lblAHint.ForeColor = Color.Gray;
            this.pnlAProducts.Controls.Add(this.lblAHint);

            // tpAOrders
            this.tpAOrders.Text = "Захиалга";
            this.tpAOrders.BackColor = Color.FromArgb(243, 246, 249);
            this.tpAOrders.UseVisualStyleBackColor = false;
            this.tabAdmin.Controls.Add(this.tpAOrders);

            // dgvAOrders
            this.dgvAOrders.Dock = DockStyle.Fill;
            this.dgvAOrders.BackgroundColor = Color.White;
            this.dgvAOrders.BorderStyle = BorderStyle.None;
            this.dgvAOrders.AllowUserToAddRows = false;
            this.dgvAOrders.RowHeadersVisible = false;
            this.dgvAOrders.ReadOnly = true;
            this.dgvAOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAOrders.RowTemplate.Height = 34;
            this.tpAOrders.Controls.Add(this.dgvAOrders);

            // pnlAOrders
            this.pnlAOrders.Dock = DockStyle.Top;
            this.pnlAOrders.Height = 50;
            this.tpAOrders.Controls.Add(this.pnlAOrders);

            // cmbAStatus
            this.cmbAStatus.Location = new Point(10, 12);
            this.cmbAStatus.Width = 220;
            this.cmbAStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbAStatus.Items.AddRange(new object[] { "Шинэ", "Баталгаажсан", "Хүргэлтэнд гарсан", "Хүргэгдсэн", "Цуцалсан" });
            this.pnlAOrders.Controls.Add(this.cmbAStatus);

            // btnAStatus
            this.btnAStatus.Location = new Point(240, 9);
            this.btnAStatus.Size = new Size(180, 34);
            this.btnAStatus.Text = "Төлөв өөрчлөх";
            this.btnAStatus.BackColor = Color.FromArgb(13, 148, 136);
            this.btnAStatus.ForeColor = Color.White;
            this.btnAStatus.FlatStyle = FlatStyle.Flat;
            this.btnAStatus.Cursor = Cursors.Hand;
            this.btnAStatus.Click += new System.EventHandler(this.btnAStatus_Click);
            this.btnAStatus.FlatAppearance.BorderSize = 0;
            this.pnlAOrders.Controls.Add(this.btnAStatus);

            // tpACustomers
            this.tpACustomers.Text = "Үйлчлүүлэгч";
            this.tpACustomers.BackColor = Color.FromArgb(243, 246, 249);
            this.tpACustomers.UseVisualStyleBackColor = false;
            this.tabAdmin.Controls.Add(this.tpACustomers);

            // dgvACustomers
            this.dgvACustomers.Dock = DockStyle.Fill;
            this.dgvACustomers.BackgroundColor = Color.White;
            this.dgvACustomers.BorderStyle = BorderStyle.None;
            this.dgvACustomers.AllowUserToAddRows = false;
            this.dgvACustomers.RowHeadersVisible = false;
            this.dgvACustomers.ReadOnly = true;
            this.dgvACustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvACustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvACustomers.RowTemplate.Height = 34;
            this.tpACustomers.Controls.Add(this.dgvACustomers);

            // tpAServices
            this.tpAServices.Text = "PC Care захиалга";
            this.tpAServices.BackColor = Color.FromArgb(243, 246, 249);
            this.tpAServices.UseVisualStyleBackColor = false;
            this.tabAdmin.Controls.Add(this.tpAServices);

            // dgvAServices
            this.dgvAServices.Dock = DockStyle.Fill;
            this.dgvAServices.BackgroundColor = Color.White;
            this.dgvAServices.BorderStyle = BorderStyle.None;
            this.dgvAServices.AllowUserToAddRows = false;
            this.dgvAServices.RowHeadersVisible = false;
            this.dgvAServices.ReadOnly = true;
            this.dgvAServices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAServices.RowTemplate.Height = 34;
            this.tpAServices.Controls.Add(this.dgvAServices);

            // Form1
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(243, 246, 249);
            this.ClientSize = new Size(1280, 800);
            this.Font = new Font("Segoe UI", 10F);
            this.MinimumSize = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ТехНест – компьютер, электрон барааны дэлгүүр";
            this.WindowState = FormWindowState.Maximized;
            this.ResumeLayout(false);
        }

        private TabControl tabMain;
        private FlowLayoutPanel flowMenu;
        private Button btnMenuHome;
        private Button btnMenuAll;
        private Button btnMenuPc;
        private Button btnMenuComp;
        private Button btnMenuLaptop;
        private Button btnMenuPeriph;
        private Button btnMenuFurn;
        private Button btnMenuConsole;
        private Button btnMenuPhone;
        private Button btnMenuNet;
        private Button btnMenuPromo;
        private Button btnMenuBuild;
        private Button btnMenuInfo;
        private Panel pnlHeader;
        private Panel pnlSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label lblLogo;
        private FlowLayoutPanel flowNav;
        private Button btnNavWish;
        private Button btnNavCompare;
        private Button btnNavCart;
        private Button btnNavUser;
        private Button btnNavAdmin;
        private TabPage tpHome;
        private Panel pnlHome;
        private FlowLayoutPanel flowNew;
        private Label lblNewTitle;
        private FlowLayoutPanel flowSale;
        private Label lblSaleTitle;
        private Label lblBanner;
        private TabPage tpList;
        private FlowLayoutPanel flowList;
        private FlowLayoutPanel flowFilter;
        private Label lblListTitle;
        private Label lblBrand;
        private ComboBox cmbBrand;
        private Label lblMax;
        private NumericUpDown numMax;
        private Label lblSort;
        private ComboBox cmbSort;
        private Label lblCount;
        private TabPage tpDetail;
        private FlowLayoutPanel flowSimilar;
        private Label lblSimilar;
        private Panel pnlDetail;
        private PictureBox picDetail;
        private Label lblDName;
        private Label lblDInfo;
        private Label lblDPrice;
        private Label lblDOld;
        private TextBox txtDDesc;
        private NumericUpDown numQty;
        private Button btnDCart;
        private Button btnDWish;
        private Button btnDCompare;
        private TabPage tpBuild;
        private Panel pnlBuild;
        private Label lblBuildTitle;
        private Label lblBuildHint;
        private TableLayoutPanel tlpBuild;
        private Label lblBuildCase;
        private ComboBox cmbBuildCase;
        private Label lblBuildCpu;
        private ComboBox cmbBuildCpu;
        private Label lblBuildBoard;
        private ComboBox cmbBuildBoard;
        private Label lblBuildRam;
        private ComboBox cmbBuildRam;
        private Label lblBuildSsd;
        private ComboBox cmbBuildSsd;
        private Label lblBuildGpu;
        private ComboBox cmbBuildGpu;
        private Label lblBuildCooler;
        private ComboBox cmbBuildCooler;
        private Label lblBuildPsu;
        private ComboBox cmbBuildPsu;
        private Label lblBuildTotal;
        private Button btnBuildCart;
        private TabPage tpCart;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colSum;
        private DataGridViewButtonColumn colDel;
        private DataGridView dgvCart;
        private Panel pnlCheckout;
        private Label lblCheckTitle;
        private Label lblCartTotal;
        private Label lblAddr;
        private TextBox txtAddress;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblPay;
        private ComboBox cmbPay;
        private Button btnOrder;
        private TabPage tpLogin;
        private GroupBox grpLogin;
        private Label lblLEmail;
        private TextBox txtLEmail;
        private Label lblLPass;
        private TextBox txtLPass;
        private Button btnLogin;
        private Label lblLHint;
        private GroupBox grpRegister;
        private Label lblRName;
        private TextBox txtRName;
        private Label lblREmail;
        private TextBox txtREmail;
        private Label lblRPhone;
        private TextBox txtRPhone;
        private Label lblRPass;
        private TextBox txtRPass;
        private Button btnRegister;
        private TabPage tpProfile;
        private DataGridViewTextBoxColumn colOId;
        private DataGridViewTextBoxColumn colODate;
        private DataGridViewTextBoxColumn colOItems;
        private DataGridViewTextBoxColumn colOTotal;
        private DataGridViewTextBoxColumn colOPay;
        private DataGridViewTextBoxColumn colOStatus;
        private DataGridView dgvOrders;
        private Label lblOrdersTitle;
        private Panel pnlProfile;
        private GroupBox grpProfile;
        private Label lblPName;
        private TextBox txtPName;
        private Label lblPEmail;
        private TextBox txtPEmail;
        private Label lblPPhone;
        private TextBox txtPPhone;
        private Label lblPAddr;
        private TextBox txtPAddr;
        private Label lblPPass;
        private TextBox txtPPass;
        private Button btnPSave;
        private Button btnLogout;
        private TabPage tpCompare;
        private DataGridViewTextBoxColumn colCmpKey;
        private DataGridViewTextBoxColumn colCmp1;
        private DataGridViewTextBoxColumn colCmp2;
        private DataGridViewTextBoxColumn colCmp3;
        private DataGridViewTextBoxColumn colCmp4;
        private DataGridView dgvCompare;
        private Panel pnlCompareTop;
        private Label lblCompareTitle;
        private Button btnCompareClear;
        private TabPage tpInfo;
        private TabControl tabInfo;
        private TabPage tpNews;
        private TextBox txtNews;
        private ListBox lstNews;
        private TabPage tpCare;
        private Label lblCareTitle;
        private Label lblCareInfo;
        private Label lblCName;
        private TextBox txtCName;
        private Label lblCPhone;
        private TextBox txtCPhone;
        private Label lblCService;
        private ComboBox cmbCService;
        private Label lblCDate;
        private DateTimePicker dtpCDate;
        private Label lblCNote;
        private TextBox txtCNote;
        private Button btnCareSend;
        private TabPage tpHelp;
        private TextBox txtHelp;
        private TabPage tpAbout;
        private TextBox txtAbout;
        private TabPage tpAdmin;
        private TabControl tabAdmin;
        private TabPage tpADash;
        private DataGridView dgvDash;
        private Label lblDashTitle;
        private FlowLayoutPanel flowStats;
        private Label lblStatProducts;
        private Label lblStatOrders;
        private Label lblStatRevenue;
        private Label lblStatCustomers;
        private TabPage tpAProducts;
        private DataGridViewTextBoxColumn colAId;
        private DataGridViewTextBoxColumn colACat;
        private DataGridViewTextBoxColumn colAPart;
        private DataGridViewTextBoxColumn colAName;
        private DataGridViewTextBoxColumn colABrand;
        private DataGridViewTextBoxColumn colAPrice;
        private DataGridViewTextBoxColumn colAOldPrice;
        private DataGridViewTextBoxColumn colARating;
        private DataGridViewTextBoxColumn colAStock;
        private DataGridViewTextBoxColumn colADescr;
        private DataGridViewTextBoxColumn colASpecs;
        private DataGridViewImageColumn colAImage;
        private DataGridView dgvAProducts;
        private Panel pnlAProducts;
        private Button btnAImage;
        private Button btnASave;
        private Label lblAHint;
        private TabPage tpAOrders;
        private DataGridView dgvAOrders;
        private Panel pnlAOrders;
        private ComboBox cmbAStatus;
        private Button btnAStatus;
        private TabPage tpACustomers;
        private DataGridView dgvACustomers;
        private TabPage tpAServices;
        private DataGridView dgvAServices;
    }
}

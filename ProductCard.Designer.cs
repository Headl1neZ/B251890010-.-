using System.Drawing;
using System.Windows.Forms;

namespace TechNest
{
    partial class ProductCard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblDiscount = new Label();
            this.picImage = new PictureBox();
            this.lblName = new Label();
            this.lblRate = new Label();
            this.lblPrice = new Label();
            this.lblOld = new Label();
            this.btnCart = new Button();
            this.btnWish = new Button();
            this.btnCompare = new Button();
            this.SuspendLayout();

            // lblDiscount (хямдралын шошго)
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.BackColor = Color.FromArgb(245, 158, 11);
            this.lblDiscount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblDiscount.ForeColor = Color.White;
            this.lblDiscount.Location = new Point(14, 14);
            this.lblDiscount.Text = "-0%";
            this.lblDiscount.Visible = false;

            // picImage
            this.picImage.BackColor = Color.FromArgb(243, 246, 249);
            this.picImage.Cursor = Cursors.Hand;
            this.picImage.Location = new Point(10, 10);
            this.picImage.Size = new Size(210, 130);
            this.picImage.SizeMode = PictureBoxSizeMode.Zoom;

            // lblName
            this.lblName.Cursor = Cursors.Hand;
            this.lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblName.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblName.Location = new Point(10, 148);
            this.lblName.Size = new Size(210, 44);
            this.lblName.Text = "Барааны нэр";

            // lblRate
            this.lblRate.ForeColor = Color.FromArgb(245, 158, 11);
            this.lblRate.Location = new Point(10, 194);
            this.lblRate.Size = new Size(210, 20);
            this.lblRate.Text = "★ 5.0    Брэнд";

            // lblPrice
            this.lblPrice.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblPrice.ForeColor = Color.FromArgb(13, 148, 136);
            this.lblPrice.Location = new Point(10, 216);
            this.lblPrice.Size = new Size(210, 28);
            this.lblPrice.Text = "0₮";

            // lblOld (хуучин үнэ)
            this.lblOld.Font = new Font("Segoe UI", 9F, FontStyle.Strikeout);
            this.lblOld.ForeColor = Color.Gray;
            this.lblOld.Location = new Point(10, 245);
            this.lblOld.Size = new Size(210, 20);

            // btnCart
            this.btnCart.BackColor = Color.FromArgb(13, 148, 136);
            this.btnCart.Cursor = Cursors.Hand;
            this.btnCart.FlatAppearance.BorderSize = 0;
            this.btnCart.FlatStyle = FlatStyle.Flat;
            this.btnCart.ForeColor = Color.White;
            this.btnCart.Location = new Point(10, 274);
            this.btnCart.Size = new Size(110, 34);
            this.btnCart.Text = "Сагсанд";

            // btnWish
            this.btnWish.BackColor = Color.FromArgb(243, 246, 249);
            this.btnWish.Cursor = Cursors.Hand;
            this.btnWish.FlatAppearance.BorderSize = 0;
            this.btnWish.FlatStyle = FlatStyle.Flat;
            this.btnWish.ForeColor = Color.Crimson;
            this.btnWish.Location = new Point(126, 274);
            this.btnWish.Size = new Size(44, 34);
            this.btnWish.Text = "♡";

            // btnCompare
            this.btnCompare.BackColor = Color.FromArgb(243, 246, 249);
            this.btnCompare.Cursor = Cursors.Hand;
            this.btnCompare.FlatAppearance.BorderSize = 0;
            this.btnCompare.FlatStyle = FlatStyle.Flat;
            this.btnCompare.ForeColor = Color.FromArgb(15, 23, 42);
            this.btnCompare.Location = new Point(176, 274);
            this.btnCompare.Size = new Size(44, 34);
            this.btnCompare.Text = "⇄";

            // ProductCard
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.White;
            this.Controls.Add(this.lblDiscount);
            this.Controls.Add(this.picImage);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblRate);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblOld);
            this.Controls.Add(this.btnCart);
            this.Controls.Add(this.btnWish);
            this.Controls.Add(this.btnCompare);
            this.Font = new Font("Segoe UI", 10F);
            this.Margin = new Padding(10);
            this.Size = new Size(230, 320);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // Form1-ээс утга оноохын тулд public
        public Label lblDiscount;
        public PictureBox picImage;
        public Label lblName;
        public Label lblRate;
        public Label lblPrice;
        public Label lblOld;
        public Button btnCart;
        public Button btnWish;
        public Button btnCompare;
    }
}

namespace Store
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboStatus.SelectedIndex = 0;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // ตรวจสอบความถูกต้องของข้อมูล
            if (!decimal.TryParse(txtPurchaseAmount.Text, out decimal purchaseAmount))
            {
                MessageBox.Show("กรุณากรอกยอดซื้อเป็นตัวเลขที่ถูกต้อง", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (purchaseAmount < 0)
            {
                MessageBox.Show("ยอดซื้อต้องไม่เป็นค่าติดลบ", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool isMember = cboStatus.SelectedIndex == 1;

            // คำนวณส่วนลด
            string discountLevel;
            decimal discountPercent;
            decimal nextThreshold;
            decimal nextDiscountPercent;

            if (purchaseAmount >= 5000)
            {
                discountLevel = "Platinum";
                discountPercent = 20;
                nextThreshold = 0;
                nextDiscountPercent = 0;
            }
            else if (purchaseAmount >= 3000)
            {
                discountLevel = "Gold";
                discountPercent = 15;
                nextThreshold = 5000;
                nextDiscountPercent = 20;
            }
            else if (purchaseAmount >= 1000)
            {
                discountLevel = "Silver";
                discountPercent = 10;
                nextThreshold = 3000;
                nextDiscountPercent = 15;
            }
            else if (purchaseAmount >= 500)
            {
                discountLevel = "Bronze";
                discountPercent = 5;
                nextThreshold = 1000;
                nextDiscountPercent = 10;
            }
            else
            {
                discountLevel = "";
                discountPercent = 0;
                nextThreshold = 500;
                nextDiscountPercent = 5;
            }

            // ส่วนลดพิเศษสำหรับสมาชิก
            decimal memberDiscount = 0;
            if (isMember && purchaseAmount >= 500)
            {
                memberDiscount = 5;
            }

            decimal totalDiscountPercent = discountPercent + memberDiscount;
            decimal discountAmount = purchaseAmount * totalDiscountPercent / 100;
            decimal netPrice = purchaseAmount - discountAmount;

            // สร้างข้อความแสดงผล
            string result = "";

            if (discountPercent > 0)
            {
                result += $"ได้รับส่วนลดระดับ {discountLevel} {discountPercent:N0}%\r\n";
            }
            else
            {
                result += $"ไม่ได้รับส่วนลด\r\n";
            }

            if (memberDiscount > 0)
            {
                result += $"ได้รับส่วนลดพิเศษสมาชิก +{memberDiscount:N0}%\r\n";
                result += $"ส่วนลดรวม {totalDiscountPercent:N0}%\r\n";
            }

            result += $"ส่วนลดที่ได้รับ: {discountAmount:N2} บาท\r\n";
            result += $"ราคาที่ต้องจ่าย: {netPrice:N2} บาท\r\n";

            // แนะนำการซื้อเพิ่ม
            if (nextThreshold > 0)
            {
                decimal additionalAmount = nextThreshold - purchaseAmount;
                result += $"แนะนำ: ซื้อเพิ่มอีก {additionalAmount:N2} บาท รับส่วนลด {nextDiscountPercent:N0}%";
            }

            txtResult.Text = result;
        }
    }
}

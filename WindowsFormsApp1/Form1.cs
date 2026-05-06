using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary1;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private Button btnGenerateBill;
        private Button btnExit;
        private RadioButton rbTxt;
        private RadioButton rbHtml;
        private TextBox txtResult;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;

        public Form1()
        {
            InitializeComponent();
            InitializeFSM();
        }

        private void InitializeFSM()
        {
            this.btnGenerateBill = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.rbTxt = new System.Windows.Forms.RadioButton();
            this.rbHtml = new System.Windows.Forms.RadioButton();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();

            // 
            // btnGenerateBill
            // 
            this.btnGenerateBill.Location = new System.Drawing.Point(30, 150);
            this.btnGenerateBill.Name = "btnGenerateBill";
            this.btnGenerateBill.Size = new System.Drawing.Size(120, 30);
            this.btnGenerateBill.TabIndex = 0;
            this.btnGenerateBill.Text = "Сгенерировать чек";
            this.btnGenerateBill.UseVisualStyleBackColor = true;
            this.btnGenerateBill.Click += new System.EventHandler(this.btnGenerateBill_Click);

            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(160, 150);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(120, 30);
            this.btnExit.TabIndex = 1;
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // 
            // rbTxt
            // 
            this.rbTxt.AutoSize = true;
            this.rbTxt.Location = new System.Drawing.Point(30, 50);
            this.rbTxt.Name = "rbTxt";
            this.rbTxt.Size = new System.Drawing.Size(61, 17);
            this.rbTxt.TabIndex = 2;
            this.rbTxt.TabStop = true;
            this.rbTxt.Text = "TXT";
            this.rbTxt.UseVisualStyleBackColor = true;

            // 
            // rbHtml
            // 
            this.rbHtml.AutoSize = true;
            this.rbHtml.Location = new System.Drawing.Point(30, 80);
            this.rbHtml.Name = "rbHtml";
            this.rbHtml.Size = new System.Drawing.Size(52, 17);
            this.rbHtml.TabIndex = 3;
            this.rbHtml.TabStop = true;
            this.rbHtml.Text = "HTML";
            this.rbHtml.UseVisualStyleBackColor = true;

            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(30, 110);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(250, 30);
            this.txtResult.TabIndex = 4;

            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "Text Files|*.txt|HTML Files|*.html|All Files|*.*";
            this.openFileDialog.Title = "Открыть файл";

            // 
            // saveFileDialog
            // 
            this.saveFileDialog.Filter = "Text Files|*.txt|HTML Files|*.html|All Files|*.*";
            this.saveFileDialog.Title = "Сохранить файл";

            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(284, 211);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.rbHtml);
            this.Controls.Add(this.rbTxt);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnGenerateBill);
            this.Name = "Form1";  // Убедитесь, что имя совпадает с классом
            this.Text = "Генерация чека";
        }

        private void btnGenerateBill_Click(object sender, EventArgs e)
        {
            // Открытие диалога для выбора файла
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;

                // Пример использования вашего кода для генерации счета
                var customer = new Customer("Test", 0);
                var goods = new RegularGoods("Cola");
                var bill = GetBill(customer, goods, 3, 100);

                // Проверка формата вывода
                string result = RenderBill(bill, new TxtView());  // Используем TxtView по умолчанию

                if (rbHtml.Checked)
                {
                    result = RenderBill(bill, new HtmlView());  // HTML-формат, если выбран
                }

                // Отображение результата в TextBox
                txtResult.Text = result;

                // Сохранение результата
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string savePath = saveFileDialog.FileName;
                    System.IO.File.WriteAllText(savePath, result);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private Bill GetBill(Customer customer, Goods goods, int qty, double price)
        {
            var generator = new BillGenerator(customer);
            generator.AddGoods(new Item(goods, qty, price));
            return generator.GenerateBill();
        }

        private string RenderBill(Bill bill, IView view)
        {
            StringBuilder sb = new StringBuilder(view.GetHeader(bill.Summary.Customer));
            foreach (var item in bill.Summary.Items)
            {
                var goods = new Goods(item.Title);
                sb.Append(view.GetItemString(
                    new Item(goods, item.Quantity, item.Price),
                    item.ItemSum,
                    item.Discount,
                    item.Total,
                    item.Bonus));
            }
            sb.Append(view.GetFooter(bill.Summary.TotalAmount, bill.Summary.TotalBonus));
            return sb.ToString();
        }
    }

}

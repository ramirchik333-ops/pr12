using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr12
{
    public partial class Form1 : Form
    {
        PurchastRecord[] pur = new PurchastRecord[10];
        public Form1()
        {
            SetupGrid();
            InitializeComponent();
            LoadData();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private void SetupGrid()
        {
            dataGridView1.ColumnCount = 5;
            string[] head = { "№", "товар", "цена", "деньги", "настроение" };
            for (int i = 0; i < 5; i++)
            {
                dataGridView1.Columns[i].Name = head[i];
            }
        }
        private void LoadData()
        {
            pur[0] = new PurchastRecord("книга", 500, 600);
            pur[1] = new PurchastRecord("кофе", 150, 200);
            pur[2] = new PurchastRecord("наушники", 2000, 1500);
            pur[3] = new PurchastRecord("шоколад", 100, 50);
            pur[4] = new PurchastRecord("футболка", 800, 1000);
            pur[5] = new PurchastRecord("канцтовары", 300, 300);
            pur[6] = new PurchastRecord("обед", 250, 300);
            pur[7] = new PurchastRecord("игрушка", 1200, 800);
            pur[8] = new PurchastRecord("цветы", 400, 500);
            pur[9] = new PurchastRecord("билет в кино", 350, 400);
            
            dataGridView1.Rows.Clear();
            for (int i = 0; i < 10; i++)
            {
                dataGridView1.Rows.Add(i + 1,
                    pur[i].ProductName, pur[i].ProductPrics, pur[i].AvailableMoney, pur[i].GetMoodStatus());
            }
        }
    }
}

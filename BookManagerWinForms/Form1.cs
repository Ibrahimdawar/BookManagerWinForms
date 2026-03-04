using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookManagerWinForms
{
	public partial class Form1 : Form
	{
		BindingSource Books = new BindingSource();
		List<Book> books = new List<Book>();
		public Form1()
		{
			InitializeComponent();
			books.Add(new Book { ID = 1, Title = "Power", Author = "IBRAHIM DAWAR" });
			books.Add(new Book { ID = 2, Title = "WinForms Guide", Author = "Shahid Khan" });
		    Books.DataSource = books;
			dataGridView2.DataSource = Books;
		}

		private void editToolStripMenuItem_Click(object sender, EventArgs e)
		{

		}
	}
}

namespace Kolo
{
    public partial class Form1 : Form
    {
        BST.Tree tree = new BST.Tree();
        BST.Visualization visualization;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            visualization = new BST.Visualization(tree, pictureBox1);

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int nowaWartosc))
            {
                MessageBox.Show("Wpisz poprawn¹ wartoœæ...");
                return;
            }
            tree.Add(nowaWartosc);
            pictureBox1.Invalidate();
            textBox1.Clear();
        }

        private void btnInOrder_Click(object sender, EventArgs e)
        {
            var value = tree.InOrder();
            if (value.Count == 0)
            {
                MessageBox.Show("Drzewo jest puste...");
                return;
            }
            label1.Text = string.Join(", ", value);
        }

        private void btnPreOrder_Click(object sender, EventArgs e)
        {
            var value = tree.PreOrder();
            if (value.Count == 0)
            {
                MessageBox.Show("Drzewo jest puste...");
                return;
            }
            label2.Text = string.Join(", ", value);
        }

        private void btnPostOrder_Click(object sender, EventArgs e)
        {
            var value = tree.PostOrder();
            if (value.Count == 0)
            {
                MessageBox.Show("Drzewo jest puste...");
                return;
            }
            label3.Text = string.Join(", ", value);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var value = tree.LevelOrder();
            if (value.Count == 0)
            {
                MessageBox.Show("Drzewo jest puste...");
            }
            label4.Text = string.Join(", ", value);
        }

        private void btnZigZag_Click(object sender, EventArgs e)
        {
            var value = tree.ZigZag();
            if (value.Count == 0)
            {
                MessageBox.Show("Drzewo jest puste...");
            }
            label5.Text = string.Join(", ", value);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if(!int.TryParse(textBox1.Text, out int wartosc))
            {
                MessageBox.Show("Wpisz poprawn¹ wartoœæ...");
                return;
            }
            tree.Remove(wartosc);
            pictureBox1.Invalidate();
            textBox1.Clear();
        }
    }
}

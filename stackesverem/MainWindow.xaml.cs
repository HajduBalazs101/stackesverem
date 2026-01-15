using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace stackesverem
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public Stack verem = new Stack();
        public Queue sor = new Queue();

        public int maxmeret = 5;

        public MainWindow()
        {
            InitializeComponent();
        }

        //verem
        private void StackPush_Click(object sender, RoutedEventArgs e)
        {
            StackStatus.Text = "";

            if (verem.Count >= maxmeret)
            {
                StackStatus.Text = "Túlcsordulás!";
                return;
            }
            if (StackInput.Text == "")
            {
                StackStatus.Text = "Üres bemenet!";
                return;
            }
            verem.Push(StackInput.Text);
            StackInput.Clear();
            RefreshStack();
        }

        private void StackPop_Click(object sender, RoutedEventArgs e)
        {
            StackStatus.Text = "";

            if (verem.Count == 0)
            {
                StackStatus.Text = "A verem üres!";
                return;
            }

            verem.Pop();
            RefreshStack();
        }

        private void RefreshStack()
        {
            StackList.Items.Clear();

            foreach (var item in verem)
            {
                StackList.Items.Add(item);
            }
        }

        //sor
        private void QueuePush_Click(object sender, RoutedEventArgs e)
        {
            QueueStatus.Text = "";

            if (sor.Count >= maxmeret)
            {
                QueueStatus.Text = "Túlcsordulás!";
                return;
            }
            if (QueueInput.Text == "")
            {
                QueueStatus.Text = "Üres bemenet!";
                return;
            }
            sor.Enqueue(QueueInput.Text);
            QueueInput.Clear();
            RefreshQueue();
        }

        private void QueuePop_Click(object sender, RoutedEventArgs e)
        {
            QueueStatus.Text = "";

            if (sor.Count == 0)
            {
                QueueStatus.Text = "A sor üres!";
                return;
            }

            sor.Dequeue();
            RefreshQueue();
        }

        private void RefreshQueue()
        {
            QueueList.Items.Clear();

            foreach (var item in sor)
            {
                QueueList.Items.Add(item);
            }
        }
    }
}

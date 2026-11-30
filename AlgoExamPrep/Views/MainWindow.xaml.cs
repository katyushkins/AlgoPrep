using System.Windows;
using System.Windows.Controls;
using AlgoExamPrep.Data;
using AlgoExamPrep.Models;

namespace AlgoExamPrep.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadTopics();
        }

        private void LoadTopics()
        {
            TopicsPanel.Children.Clear();
            foreach (var t in LectureData.GetTopics())
            {
                var btn = new Button
                {
                    Content = t.Title,
                    Tag = t,
                    Width = 280,
                    Height = 52,
                    Margin = new Thickness(0, 0, 12, 12),
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Padding = new Thickness(14, 8, 14, 8)
                };
                btn.Click += Topic_Click;
                TopicsPanel.Children.Add(btn);
            }
        }

        private void Topic_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var topic = btn != null ? btn.Tag as Topic : null;
            if (topic == null) return;
            var win = new LectureWindow(topic);
            win.Show();
            Close();
        }
    }
}

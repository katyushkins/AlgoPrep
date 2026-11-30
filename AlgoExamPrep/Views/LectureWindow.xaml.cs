using System.Windows;
using AlgoExamPrep.Models;
using AlgoExamPrep.Services;

namespace AlgoExamPrep.Views
{
    public partial class LectureWindow : Window
    {
        private readonly Topic _topic;
        private bool _done;

        public LectureWindow(Topic topic)
        {
            InitializeComponent();
            _topic = topic;
            TitleText.Text = topic.Title;
            LectureBox.Text = topic.LectureText;
            var p = ProgressService.Load();
            var tp = ProgressService.GetTopic(p, topic.Id);
            _done = tp.LectureRead;
            UpdateState();
        }

        private void UpdateState()
        {
            StatusText.Text = _done ? "Лекция отмечена как пройденная. Можно переходить к упражнениям." : "Прочитай лекцию, затем нажми \"Лекция пройдена\".";
            PracticeButton.IsEnabled = _done;
            MarkDoneButton.IsEnabled = !_done;
        }

        private void MarkDone_Click(object sender, RoutedEventArgs e)
        {
            var p = ProgressService.Load();
            var tp = ProgressService.GetTopic(p, _topic.Id);
            tp.LectureRead = true;
            ProgressService.Save(p);
            _done = true;
            UpdateState();
        }

        private void Practice_Click(object sender, RoutedEventArgs e)
        {
            var win = new QuizWindow(_topic);
            win.Show();
            Close();
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
    }
}

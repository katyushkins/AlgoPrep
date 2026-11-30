using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AlgoExamPrep.Models;
using AlgoExamPrep.Services;

namespace AlgoExamPrep.Views
{
    public partial class QuizWindow : Window
    {
        private readonly Topic _topic;
        private readonly List<Question> _questions;
        private readonly List<RadioButton> _radios = new List<RadioButton>();
        private int _index;
        private int _correct;
        private bool _answered;
        private bool _awarded;

        public QuizWindow(Topic topic)
        {
            InitializeComponent();
            _topic = topic;
            var rng = new Random();
            _questions = topic.Questions.OrderBy(_ => rng.Next()).ToList();
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            if (_index >= _questions.Count) { Finish(); return; }
            var q = _questions[_index];
            TopicTitle.Text = _topic.Title;
            ProgressText.Text = string.Format("Вопрос {0} из {1}", _index + 1, _questions.Count);
            QuestionText.Text = q.Text;
            FeedbackBorder.Visibility = Visibility.Collapsed;
            FeedbackText.Text = "";
            AnswerBox.Text = "";
            _answered = false;
            _awarded = false;
            OptionsPanel.Children.Clear();
            _radios.Clear();

            if (q.Type == QuestionType.ShortAnswer)
            {
                OptionsPanel.Visibility = Visibility.Collapsed;
                InputPanel.Visibility = Visibility.Visible;
            }
            else
            {
                InputPanel.Visibility = Visibility.Collapsed;
                OptionsPanel.Visibility = Visibility.Visible;
                for (int i = 0; i < q.Options.Count; i++)
                {
                    var rb = new RadioButton { Content = q.Options[i], Margin = new Thickness(0, 6, 0, 6), FontSize = 15, Tag = i, GroupName = "qopts" };
                    _radios.Add(rb);
                    OptionsPanel.Children.Add(rb);
                }
            }
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            var q = _questions[_index];
            if (q.Type == QuestionType.Choice) CheckChoice(q);
            else CheckShortAnswer(q);
        }

        private void CheckChoice(Question q)
        {
            if (_answered) return;
            var selected = _radios.FirstOrDefault(r => r.IsChecked == true);
            if (selected == null) { ShowFeedback(false, "Выбери ответ."); return; }
            int idx = (int)selected.Tag;
            _answered = true;
            if (idx == q.CorrectIndex)
            {
                _correct++; _awarded = true;
                ShowFeedback(true, "Правильно. " + q.Explanation);
            }
            else
            {
                ShowFeedback(false, "Неправильно. Правильный ответ: " + q.Options[q.CorrectIndex] + ". " + q.Explanation);
            }
        }

        private void CheckShortAnswer(Question q)
        {
            var userRaw = AnswerBox.Text ?? "";
            var userLines = userRaw.Replace("\r\n", "\n").Split('\n');
            var expected = q.AcceptedAnswers ?? new List<string>();
            var issues = new List<string>();
            int compareCount = Math.Max(userLines.Length, expected.Count);

            for (int i = 0; i < compareCount; i++)
            {
                string u = i < userLines.Length ? Normalize(userLines[i]) : "";
                string exp = i < expected.Count ? Normalize(expected[i]) : "";
                if (string.IsNullOrWhiteSpace(u) && string.IsNullOrWhiteSpace(exp)) continue;
                if (!string.Equals(u, exp, StringComparison.Ordinal))
                {
                    var missing = DescribeMissing(expected.Count > i ? expected[i] : "", userLines.Length > i ? userLines[i] : "");
                    issues.Add(string.Format("Строка {0}: {1}", i + 1, missing));
                }
            }

            if (issues.Count == 0)
            {
                if (!_awarded) { _correct++; _awarded = true; }
                _answered = true;
                ShowFeedback(true, "Правильно. " + q.Explanation);
            }
            else
            {
                _answered = true;
                var msg = "Есть неточности, баллы не снимаются.\n" + string.Join("\n", issues);
                if (expected.Count > 0) msg += "\n\nОжидаемый ответ:\n" + string.Join("\n", expected);
                msg += "\n\n" + q.Explanation;
                ShowFeedback(false, msg);
            }
        }

        private static string Normalize(string s)
        {
            if (s == null) return "";
            var t = s.Trim().Replace("\t", " ");
            while (t.Contains("  ")) t = t.Replace("  ", " ");
            return t.ToLowerInvariant();
        }

        private static string DescribeMissing(string expected, string actual)
        {
            if (string.IsNullOrWhiteSpace(actual)) return "строка пустая, ожидалось: \"" + expected + "\"";
            if (string.IsNullOrWhiteSpace(expected)) return "лишняя строка, здесь ничего не ожидалось";
            var expTokens = Tokenize(expected);
            var actTokens = Tokenize(actual);
            var missing = expTokens.Where(t => !actTokens.Contains(t)).Distinct().ToList();
            if (missing.Count > 0) return "нет/не совпадает: " + string.Join(", ", missing.Select(m => "\"" + m + "\""));
            return "не совпадает с ожидаемым: \"" + expected + "\"";
        }

        private static List<string> Tokenize(string s)
        {
            var cleaned = new string((s ?? "").ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) || "[]()<>+=-*/%!&|?:;.,_#".IndexOf(c) >= 0 ? c : ' ').ToArray());
            return cleaned.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        private void ShowFeedback(bool ok, string msg)
        {
            FeedbackBorder.Visibility = Visibility.Visible;
            FeedbackText.Foreground = (Brush)FindResource(ok ? "OkBrush" : "BadBrush");
            FeedbackText.Text = msg;
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (!_answered) { ShowFeedback(false, "Сначала проверь ответ."); return; }
            _index++;
            ShowQuestion();
        }

        private void Finish()
        {
            var progress = ProgressService.Load();
            var tp = ProgressService.GetTopic(progress, _topic.Id);
            tp.Attempts++;
            if (_correct > tp.BestScore) tp.BestScore = _correct;
            progress.Xp += _correct * 10;
            ProgressService.Save(progress);
            MessageBox.Show(string.Format("Результат: {0}/{1}", _correct, _questions.Count), "Тема завершена");
            new MainWindow().Show();
            Close();
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
    }
}

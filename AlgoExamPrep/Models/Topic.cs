using System.Collections.Generic;

namespace AlgoExamPrep.Models
{
    public enum QuestionType
    {
        Choice,
        ShortAnswer
    }

    public class Topic
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Source { get; set; }
        public string LectureText { get; set; }
        public List<string> Images { get; set; } = new List<string>();
        public List<Question> Questions { get; set; } = new List<Question>();
    }

    public class Question
    {
        public QuestionType Type { get; set; } = QuestionType.Choice;
        public string Text { get; set; }
        public List<string> Options { get; set; } = new List<string>();
        public int CorrectIndex { get; set; }
        public List<string> AcceptedAnswers { get; set; } = new List<string>();
        public string Explanation { get; set; }
    }
}

using System;
using System.Collections.Generic;

namespace AlgoExamPrep.Models
{
    public class TopicProgress
    {
        public string TopicId { get; set; }
        public int BestScore { get; set; }
        public int Attempts { get; set; }
        public bool LectureRead { get; set; }
    }

    public class UserProgress
    {
        public int Xp { get; set; } = 0;
        public List<TopicProgress> Topics { get; set; } = new List<TopicProgress>();
        public DateTime LastPractice { get; set; } = DateTime.MinValue;
    }
}

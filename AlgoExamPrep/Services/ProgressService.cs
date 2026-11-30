using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AlgoExamPrep.Models;

namespace AlgoExamPrep.Services
{
    public static class ProgressService
    {
        private static string PathFile
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "progress.json"); }
        }

        public static UserProgress Load()
        {
            try
            {
                if (!File.Exists(PathFile)) return new UserProgress();
                var json = File.ReadAllText(PathFile);
                return Parse(json) ?? new UserProgress();
            }
            catch { return new UserProgress(); }
        }

        public static void Save(UserProgress progress)
        {
            progress.LastPractice = DateTime.Now;
            File.WriteAllText(PathFile, Serialize(progress));
        }

        public static TopicProgress GetTopic(UserProgress p, string topicId)
        {
            var t = p.Topics.FirstOrDefault(x => x.TopicId == topicId);
            if (t == null)
            {
                t = new TopicProgress { TopicId = topicId };
                p.Topics.Add(t);
            }
            return t;
        }

        private static string Serialize(UserProgress p)
        {
            var parts = new List<string>();
            parts.Add("\"xp\":" + p.Xp);
            parts.Add("\"lastPractice\":\"" + p.LastPractice.ToString("o") + "\"");
            var topics = new List<string>();
            foreach (var t in p.Topics)
            {
                topics.Add("{\"topicId\":\"" + Escape(t.TopicId) + "\",\"bestScore\":" + t.BestScore + ",\"attempts\":" + t.Attempts + ",\"lectureRead\":" + (t.LectureRead ? "true" : "false") + "}");
            }
            parts.Add("\"topics\":[" + string.Join(",", topics) + "]");
            return "{" + string.Join(",", parts) + "}";
        }

        private static string Escape(string s)
        {
            if (s == null) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static UserProgress Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new UserProgress();
            var p = new UserProgress();
            p.Xp = ExtractInt(json, "xp");
            var lp = ExtractString(json, "lastPractice");
            DateTime dt;
            if (DateTime.TryParse(lp, out dt)) p.LastPractice = dt;
            var topicsStart = json.IndexOf("\"topics\"");
            if (topicsStart < 0) return p;
            var arrStart = json.IndexOf('[', topicsStart);
            var arrEnd = json.IndexOf(']', arrStart);
            if (arrStart < 0 || arrEnd < 0) return p;
            var arr = json.Substring(arrStart + 1, arrEnd - arrStart - 1);
            foreach (var obj in SplitObjects(arr))
            {
                var tp = new TopicProgress();
                tp.TopicId = ExtractString(obj, "topicId");
                tp.BestScore = ExtractInt(obj, "bestScore");
                tp.Attempts = ExtractInt(obj, "attempts");
                tp.LectureRead = ExtractBool(obj, "lectureRead");
                if (!string.IsNullOrEmpty(tp.TopicId)) p.Topics.Add(tp);
            }
            return p;
        }

        private static IEnumerable<string> SplitObjects(string s)
        {
            int depth = 0;
            int start = -1;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '{') { if (depth == 0) start = i; depth++; }
                if (s[i] == '}') { depth--; if (depth == 0 && start >= 0) { yield return s.Substring(start, i - start + 1); start = -1; } }
            }
        }

        private static int ExtractInt(string json, string key)
        {
            var k = "\"" + key + "\"";
            var idx = json.IndexOf(k);
            if (idx < 0) return 0;
            var colon = json.IndexOf(':', idx);
            if (colon < 0) return 0;
            var i = colon + 1;
            while (i < json.Length && (char.IsWhiteSpace(json[i]))) i++;
            var num = new System.Text.StringBuilder();
            while (i < json.Length && (char.IsDigit(json[i]) || json[i] == '-' || json[i] == '+')) { num.Append(json[i]); i++; }
            int val; return int.TryParse(num.ToString(), out val) ? val : 0;
        }

        private static string ExtractString(string json, string key)
        {
            var k = "\"" + key + "\"";
            var idx = json.IndexOf(k);
            if (idx < 0) return "";
            var colon = json.IndexOf(':', idx);
            if (colon < 0) return "";
            var i = colon + 1;
            while (i < json.Length && (char.IsWhiteSpace(json[i]))) i++;
            if (i >= json.Length || json[i] != '"') return "";
            i++;
            var sb = new System.Text.StringBuilder();
            while (i < json.Length)
            {
                if (json[i] == '\\' && i + 1 < json.Length) { sb.Append(json[i + 1]); i += 2; continue; }
                if (json[i] == '"') break;
                sb.Append(json[i]); i++;
            }
            return sb.ToString();
        }

                private static bool ExtractBool(string json, string key)
        {
            var k = "\"" + key + "\"";
            var idx = json.IndexOf(k);
            if (idx < 0) return false;
            var colon = json.IndexOf(':', idx);
            if (colon < 0) return false;
            var i = colon + 1;
            while (i < json.Length && char.IsWhiteSpace(json[i])) i++;
            if (i + 4 <= json.Length && json.Substring(i, 4).ToLower() == "true") return true;
            return false;
        }
    }
}
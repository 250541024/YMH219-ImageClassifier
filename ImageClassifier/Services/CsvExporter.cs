using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using ImageClassifier.Models;

namespace ImageClassifier.Services
{
    /// <summary>
    /// Toplu tahmin sonuçlarını CSV dosyasına yazar. Türkçe Excel'in doğrudan açabilmesi için
    /// ayraç olarak noktalı virgül, ondalık için virgül ve BOM'lu UTF-8 kullanılır.
    /// </summary>
    public static class CsvExporter
    {
        public const char Separator = ';';
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

        /// <summary>Önerilen dosya adı, ör. tahminler_20261205_143012.csv</summary>
        public static string SuggestFileName(DateTime time) => "tahminler_" + time.ToString("yyyyMMdd_HHmmss") + ".csv";

        /// <exception cref="ClassifierException">Dosya yazılamadı.</exception>
        public static void Save(BatchPredictionSummary summary, string path)
        {
            try
            {
                File.WriteAllText(path, Build(summary), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
            {
                throw new ClassifierException("CSV dosyası kaydedilemedi:\n" + path + "\n" + ex.Message, ex);
            }
        }

        /// <summary>CSV içeriğini oluşturur: bir başlık satırı ve her dosya için bir satır.</summary>
        public static string Build(BatchPredictionSummary summary)
        {
            var sb = new StringBuilder();

            var header = new List<string> { "Dosya", "Gerçek Sınıf", "Tahmin", "Güven (%)", "Doğru mu" };
            header.AddRange(summary.Classes.Select(c => c + " (%)"));
            header.Add("Hata");
            AppendRow(sb, header);

            foreach (BatchPredictionItem item in summary.Items)
            {
                var row = new List<string>
                {
                    item.RelativePath,
                    item.ActualLabel ?? "",
                    item.PredictedLabel ?? "",
                    Percent(item.Confidence),
                    item.IsCorrect.HasValue ? (item.IsCorrect.Value ? "Evet" : "Hayır") : ""
                };
                foreach (string cls in summary.Classes)
                    row.Add(Percent(item.Scores?.FirstOrDefault(s => s.Label == cls)?.Probability));
                row.Add(item.Error ?? "");
                AppendRow(sb, row);
            }
            return sb.ToString();
        }

        private static string Percent(float? probability) =>
            probability.HasValue ? (probability.Value * 100).ToString("0.0", Turkish) : "";

        private static void AppendRow(StringBuilder sb, IEnumerable<string> fields)
        {
            sb.Append(string.Join(Separator.ToString(), fields.Select(Escape)));
            sb.Append("\r\n");
        }

        /// <summary>Ayraç, tırnak veya satır sonu içeren alanlar tırnak içine alınır, içteki tırnaklar ikilenir.</summary>
        private static string Escape(string field)
        {
            if (field.IndexOfAny(new[] { Separator, '"', '\r', '\n' }) < 0) return field;
            return "\"" + field.Replace("\"", "\"\"") + "\"";
        }
    }
}

namespace ImageClassifier.Models
{
    /// <summary>Bir sınıf ve o sınıf için modelin verdiği olasılık.</summary>
    public class ClassScore
    {
        public ClassScore(string label, float probability)
        {
            Label = label;
            Probability = probability;
        }

        public string Label { get; }

        /// <summary>0-1 arası olasılık.</summary>
        public float Probability { get; }

        public override string ToString() => Label + " %" + (Probability * 100).ToString("0.0");
    }
}

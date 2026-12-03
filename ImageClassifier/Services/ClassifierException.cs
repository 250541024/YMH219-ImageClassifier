using System;

namespace ImageClassifier.Services
{
    /// <summary>
    /// Uygulamanın kullanıcıya gösterilebilir hataları için temel sınıf.
    /// Mesajlar Türkçe ve kullanıcıya yöneliktir.
    /// </summary>
    public class ClassifierException : Exception
    {
        public ClassifierException(string message) : base(message) { }
        public ClassifierException(string message, Exception inner) : base(message, inner) { }
    }

    /// <summary>Görüntü dosyası bulunamadı, desteklenmiyor veya bozuk.</summary>
    public class InvalidImageException : ClassifierException
    {
        public InvalidImageException(string path, string reason, Exception inner = null)
            : base(reason + "\n" + path, inner)
        {
            ImagePath = path;
        }

        public string ImagePath { get; }
    }

    /// <summary>Model dosyası bulunamadı veya okunamadı.</summary>
    public class ModelException : ClassifierException
    {
        public ModelException(string message, Exception inner = null) : base(message, inner) { }
    }
}

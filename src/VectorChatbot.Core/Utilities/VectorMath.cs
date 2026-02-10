using System;

namespace VectorChatbot.Core.Utilities
{
    public static class VectorMath
    {
        public static float CosineSimilarity(float[] a, float[] b)
        {
            if (a == null || b == null)
                throw new ArgumentNullException("Vectors cannot be null");

            if (a.Length != b.Length)
                throw new ArgumentException("Vectors must have the same length");

            float dot = 0, magA = 0, magB = 0;

            for (int i = 0; i < a.Length; i++)
            {
                dot += a[i] * b[i];
                magA += a[i] * a[i];
                magB += b[i] * b[i];
            }

            if (magA == 0 || magB == 0)
                return 0;

            return dot / (float)(Math.Sqrt(magA) * Math.Sqrt(magB));
        }

        public static float EuclideanDistance(float[] a, float[] b)
        {
            if (a == null || b == null)
                throw new ArgumentNullException("Vectors cannot be null");

            if (a.Length != b.Length)
                throw new ArgumentException("Vectors must have the same length");

            float sum = 0;

            for (int i = 0; i < a.Length; i++)
            {
                float diff = a[i] - b[i];
                sum += diff * diff;
            }

            return (float)Math.Sqrt(sum);
        }
    }
}
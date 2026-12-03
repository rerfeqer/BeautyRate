using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace BeautyRate
{
    public static class DataManager
    {
        private static string filePath = "reviews.txt";

       
        public static void AddReview(Review review)
        {
            File.AppendAllText(filePath, review.ToFileString() + Environment.NewLine);
        }

        
        public static List<Review> GetAllReviews()
        {
            List<Review> reviews = new List<Review>();
            if (!File.Exists(filePath)) return reviews;

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split(';');
                if (parts.Length == 5)
                {
                    reviews.Add(new Review
                    {
                        Date = parts[0],
                        Author = parts[1],
                        Category = parts[2],
                        Rating = int.Parse(parts[3]),
                        Text = parts[4]
                    });
                }
            }
            return reviews;
        }
    }
}

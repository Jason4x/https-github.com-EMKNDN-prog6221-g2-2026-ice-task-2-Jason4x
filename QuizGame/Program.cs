using System;
using System.Collections.Generic;
using System.Media;
using Figgle.Fonts;
using System.Reflection;

namespace QuizGame
{
    class Program
    {
        static void Main(string[] args)
        {
            // Dictionary of questions and answers
            Dictionary<string, string> questions = new Dictionary<string, string>()
             {
                {"What is the capital of France?", "paris"},
                {"What planet is known as the Red Planet?", "mars"},
                {"What is the largest ocean on Earth?", "pacific"},
                {"Who wrote Hamlet?", "shakespeare"},
                {"What is the chemical symbol for Water?", "h2o"}
             };

            int score = 0;

            // Sound players
            SoundPlayer correctSound = new SoundPlayer(@"C:\Users\kaden\source\repos\QuizGame\QuizGame\correct.wav");
            SoundPlayer wrongSound = new SoundPlayer(@"C:\Users\kaden\source\repos\QuizGame\QuizGame\wrong.wav");
            SoundPlayer endSound = new SoundPlayer(@"C:\Users\kaden\source\repos\QuizGame\QuizGame\end.wav");

            // Welcome message
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(new string ('=', 66));
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(FiggleFonts.Slant.Render("QUIZ GAME !"));
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(new string('=', 66));
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Let's test your General Knowledge:\n");
            Console.ResetColor();

            // Loop through questions
            foreach (var q in questions)
            {
                Console.Write(q.Key + " ");
                string userAnswer = Console.ReadLine().Trim().ToLower();

                if (userAnswer.Contains(q.Value))
                {
                    Console.WriteLine("Correct!");
                    correctSound.Play();
                    score++;
                }
                else
                {
                    Console.WriteLine("Incorrect!");
                    Console.WriteLine("Correct answer: " + q.Value);
                    wrongSound.Play();
                }

                Console.WriteLine($"Current Score: {score}/{questions.Count}\n");
            }

            // End of game
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(new string('=', 66));
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(FiggleFonts.Slant.Render("GAME OVER !"));
            Console.WriteLine($"Your Final Score: {score}/{questions.Count}");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("\nWELL DONE!" + "\nSee you in the next round!");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(new string('=', 66));
            Console.ResetColor();

            endSound.Play();

            Console.ReadKey();
        }
    }
}
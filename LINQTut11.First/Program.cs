using LINQTut11.Shared;

namespace LINQTut11.First
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var questions = QuestionBank.All;

            var firstQuestion = questions.First();
            Console.WriteLine(firstQuestion);

            var someQuestion = questions.First(q => q.Title.Contains("A raw piece of information"));
            Console.WriteLine(someQuestion);

            //var someOtherQuestion = questions.First(q => q.Title.Length == 0); // InvalidOperationException
            var someOtherQuestion = questions.FirstOrDefault(q => q.Title.Length == 0);
            Console.WriteLine(someOtherQuestion); // null

            Console.ReadKey();
        }
    }
}

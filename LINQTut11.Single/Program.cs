using LINQTut11.Shared;

namespace LINQTut11.Single
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var questions = QuestionBank.All;

            //var question01 = questions.Single(); // InvalidOperationException: 'Sequence contains more than one element'
            //var question02 = questions.Single(q => q.Title.Contains("#245")); // InvalidOperationException: 'Sequence contains more than one matching element'
            //var question03 = questions.SingleOrDefault(q => q.Title.Contains("#245")); // InvalidOperationException: 'Sequence contains more than one matching element'

            //var question04 = questions.Single(q => q.Title.Length == 0); // InvalidOperationException: 'Sequence contains no matching element
            var question05 = questions.SingleOrDefault(q => q.Title.Length == 0);
            Console.WriteLine(question05); // null

            Console.ReadKey();
        }
    }
}

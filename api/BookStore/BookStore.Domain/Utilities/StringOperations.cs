using System.Text;

namespace BookStore.Domain.Utilities
{
    public static class StringOperations
    {
        public static string JoinWordsForSentence(IEnumerable<string> words, string wordBeforeLastWord)
        {
            int count = words.Count();

            var sb = new StringBuilder();

            if (count == 1)
                sb.Append($"{words.First()}.");
            else if (count == 2)
                sb.Append($"{words.First()} {wordBeforeLastWord} {words.Last()}.");
            else
            {
                var lastIdx = count - 1;
                for (int i = 0; i < count; i++)
                {
                    var valueToAppend = (i > 0 && i < lastIdx
                        ? ", "
                        : i == lastIdx
                            ? $", {wordBeforeLastWord} "
                            : string.Empty) + $"{words.ElementAt(i)}";

                    sb.Append(valueToAppend);
                }
            }

            return sb.ToString();
        }
    }
}

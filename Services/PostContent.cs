using System.Net;
using System.Text.RegularExpressions;

namespace Blog.Services
{
    public static class PostContent
    {
        public static string Normalize(string content)
        {
            if (string.IsNullOrWhiteSpace(content) || !IsEscapedMarkup(content))
            {
                return content;
            }

            return WebUtility.HtmlDecode(content);
        }

        private static bool IsEscapedMarkup(string html)
        {
            var text = WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]*>", string.Empty)).Trim();

            return text.StartsWith('<') && text.Contains("</", StringComparison.Ordinal);
        }
    }
}

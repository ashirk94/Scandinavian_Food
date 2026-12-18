using System.Net;
using System.Text.RegularExpressions;

namespace UnitTests.Integration
{
    /// <summary>
    /// An HttpClient that behaves like a browser tab: it keeps cookies, and for form posts it
    /// first loads the page to pick up the anti-forgery token, just as a real form would.
    /// </summary>
    public sealed partial class BrowserSession
    {
        public HttpClient Client { get; }

        public BrowserSession(DemoSiteFactory factory)
        {
            Client = factory.CreateClient(new() { AllowAutoRedirect = false });
        }

        [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
        private static partial Regex TokenPattern();

        public async Task<string> GetHtml(string url)
        {
            var response = await Client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        /// <summary>Loads <paramref name="formPage"/>, then posts the form fields plus its anti-forgery token.</summary>
        public async Task<HttpResponseMessage> Submit(string formPage, string action, params (string Name, string Value)[] fields)
        {
            var html = await GetHtml(formPage);
            var token = TokenPattern().Match(html);
            if (!token.Success)
            {
                throw new InvalidOperationException($"No anti-forgery token on {formPage}.");
            }
            var values = fields.Select(f => new KeyValuePair<string, string>(f.Name, f.Value))
                .Append(new("__RequestVerificationToken", WebUtility.HtmlDecode(token.Groups[1].Value)));
            return await Client.PostAsync(action, new FormUrlEncodedContent(values));
        }

        public async Task<HttpResponseMessage> LogIn(string userName, string password = "demo123") =>
            await Submit("/Account/LogIn", "/Account/LogIn", ("Username", userName), ("Password", password));
    }
}

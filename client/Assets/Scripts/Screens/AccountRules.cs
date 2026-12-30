using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace RotfReborn.Screens
{
    /// <summary>What the account dialogs (kabam.rotmg.account.web.view) accept, with their texts.</summary>
    public static class AccountRules
    {
        public const int MinPassword = 5, MaxName = 10;
        private static readonly Regex email = new Regex(@"^[A-Z0-9._%+-]+@(?:[A-Z0-9-]+\.)+[A-Z]{2,4}$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        public static bool IsEmail(string s) => email.IsMatch(s ?? "");

        /// <summary>WebRegisterDialog.areInputsValid: every error, in its order.</summary>
        public static List<string> Register(string name, string mail, string password, string again)
        {
            var e = new List<string>();
            if (!IsEmail(mail)) e.Add("Not a valid email address");
            if (password.Length < MinPassword) e.Add("The password is too short");
            if (password != again) e.Add("The password did not match");
            if (name.Length == 0 || name.Length > MaxName) e.Add("Invalid Player Name");
            return e;
        }
        /// <summary>The dialog's title line shows one error, or this for several.</summary>
        public static string Summary(List<string> errors) => errors.Count == 1 ? errors[0] : "Please fix the errors below";

        public static string DiscordId(string s) => Regex.IsMatch(s, "^[0-9]{17,19}$") ? null : s.Length == 0 ? "Please enter your Discord ID" : "Discord ID must be 17 to 19 digits";
        public static string DiscordCode(string s) => Regex.IsMatch(s, "^[A-Za-z0-9]{10}$") ? null : "Verification code must be exactly 10 letters or digits";
        public static string RedeemCode(string s) => Regex.IsMatch(s, "^[A-Za-z0-9]{10}$") ? null : "Redeem code must be exactly 10 characters";

        /// <summary>The server wraps its errors in one element; the user gets the text.</summary>
        public static string ErrorText(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return "Unable to contact server";
            if (body.TrimStart().StartsWith("<")) try { return XElement.Parse(body).Value; } catch (XmlException) { }
            return body;
        }
    }
}

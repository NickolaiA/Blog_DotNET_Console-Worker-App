public sealed class AppSettings
{
    public SmtpSettings Smtp { get; set; } = new();
    public string TestRecipient { get; set; } = string.Empty;

    public sealed class SmtpSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public bool UseSsl { get; set; } = true;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // Use user-secrets or env var
        public string From { get; set; } = string.Empty;
    }
}

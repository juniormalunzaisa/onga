using System;
using System.Windows;
using WeaverSecurityChatbot;

namespace CyberSecurityChatbot
{
    public partial class MainWindow : Window
    {
        private ChatBot bot = new ChatBot();
        private string userName = "User";

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                VoiceGreeting.PlayGreeting();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

            // Logo
            ChatDisplay.AppendText(AsciiArt.GetLogo());
            ChatDisplay.AppendText("\nWeaver: Welcome! Type a message to begin.\n\n");
        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {
            string input = UserInput.Text;

            if (string.IsNullOrWhiteSpace(input))
                return;

            ChatDisplay.AppendText("You: " + input + "\n");

            string response = bot.GetResponse(input, userName);

            ChatDisplay.AppendText("Weaver: " + response + "\n\n");

            UserInput.Clear();
            ChatDisplay.ScrollToEnd();
        }
    }
}

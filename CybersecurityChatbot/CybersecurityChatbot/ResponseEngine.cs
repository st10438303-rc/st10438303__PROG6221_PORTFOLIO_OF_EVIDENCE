// Arquivo original: ResponseEngine.cs (Parte 1)
// NOVO ARQUIVO: Services/ResponseEngine.cs

using System;
using System.Collections.Generic;
using System.Linq;

namespace CybersecurityChatbotWPF.Services
{
    public class ResponseEngine
    {
        // ==== CÓDIGO ORIGINAL DA PARTE 1 (mantido) ====
        private Dictionary<string, string> responses;

        // Construtor original da Parte 1
        public ResponseEngine()
        {
            responses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                // Greeting responses
                {"how are you", "I'm functioning well, thank you for asking! Ready to help you with cybersecurity awareness!"},
                {"how are you doing", "Doing great! All systems operational. How can I assist you with online safety today?"},
                // ... todo o resto do código original da Parte 1 ...
                {"bye", "Goodbye! Stay safe online and remember to practice good cybersecurity habits!"}
            };
        }

        // Método original da Parte 1
        public string GetResponse(string input)
        {
            foreach (var key in responses.Keys)
            {
                if (input.ToLower().Contains(key.ToLower()))
                {
                    return responses[key];
                }
            }
            return null;
        }



        // Respostas randomizadas (Requisito 3)
        private Dictionary<string, List<string>> randomResponses;
        private Random random;

        private void InitializeRandomResponses()
        {
            random = new Random();
            randomResponses = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["phishing"] = new List<string>
        {
            "🔐 Tip 1: Always check the sender's email address carefully!",
            "🔐 Tip 2: Never click links in unsolicited emails!",
            "🔐 Tip 3: Hover over links to see the real URL before clicking!",
            "🔐 Tip 4: When in doubt, go directly to the website!"
        },
                ["password"] = new List<string>
        {
            "🔑 Tip 1: Use at least 12 characters with mixed case!",
            "🔑 Tip 2: Never reuse passwords across different sites!",
            "🔑 Tip 3: Use a password manager like Bitwarden!",
            "🔑 Tip 4: Enable 2FA whenever possible!"
        },
                ["malware"] = new List<string>
        {
            "🛡️ Tip 1: Keep your antivirus software updated!",
            "🛡️ Tip 2: Don't download files from untrusted sources!",
            "🛡️ Tip 3: Be cautious of email attachments!",
            "🛡️ Tip 4: Regularly backup your important files!"
        },
                ["browsing"] = new List<string>
        {
            "🌐 Tip 1: Look for HTTPS in the URL!",
            "🌐 Tip 2: Use private browsing for sensitive activities!",
            "🌐 Tip 3: Clear your cookies and cache regularly!",
            "🌐 Tip 4: Use a reputable VPN when on public Wi-Fi!"
        },
                ["scam"] = new List<string>
        {
            "⚠️ Tip 1: If it sounds too good to be true, it probably is!",
            "⚠️ Tip 2: Never send money to unknown individuals!",
            "⚠️ Tip 3: Verify the legitimacy of offers!",
            "⚠️ Tip 4: Report scams to the appropriate authorities!"
        },
                ["2fa"] = new List<string>
        {
            "🔒 Tip 1: Enable 2FA on all important accounts!",
            "🔒 Tip 2: Use authenticator apps instead of SMS codes!",
            "🔒 Tip 3: Keep backup codes in a safe place!",
            "🔒 Tip 4: 2FA adds an extra layer of security to your accounts!"
        },
                ["security"] = new List<string>
        {
            "🛡️ Tip 1: Use strong, unique passwords!",
            "🛡️ Tip 2: Enable multi-factor authentication!",
            "🛡️ Tip 3: Keep your software updated!",
            "🛡️ Tip 4: Be careful what you share online!"
        },
                ["privacy"] = new List<string>
        {
            "👤 Tip 1: Review your privacy settings regularly!",
            "👤 Tip 2: Be mindful of what you post online!",
            "👤 Tip 3: Use privacy-focused browsers and search engines!",
            "👤 Tip 4: Check what data apps are collecting!"
        }
            };
        }

        internal string GetRandomResponse(string topic)
        {
            throw new NotImplementedException();
        }
    }
}
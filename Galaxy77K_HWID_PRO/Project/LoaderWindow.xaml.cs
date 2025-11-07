using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Galaxy77kApp
{
    public partial class LoaderWindow : Window
    {
        private readonly string dataDirPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Galaxy77K_HWIDPRO");
        private readonly string licenseFile;
        private readonly string keysPath;

        public LoaderWindow()
        {
            InitializeComponent();
            Directory.CreateDirectory(dataDirPath);
            licenseFile = Path.Combine(dataDirPath, "license.dat");
            keysPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "keys.txt");

            if (IsLicenseValid())
                GoToMain();
        }

        private async void BtnValidate_Click(object sender, RoutedEventArgs e)
        {
            string key = keyBox.Password.Trim();

            if (string.IsNullOrEmpty(key))
            {
                MessageBox.Show("Ingresa tu licencia.", "Galaxy77K", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            BtnValidate.IsEnabled = false;
            Loading.Visibility = Visibility.Visible;

            await Task.Delay(1200);

            if (CheckKeyAgainstLocalList(key, out string type, out DateTime? expire))
            {
                SaveEncryptedLicense(key, type, expire);
                MessageBox.Show("Licencia activada correctamente.", "Galaxy77K", MessageBoxButton.OK, MessageBoxImage.Information);
                GoToMain();
            }
            else
            {
                MessageBox.Show("Licencia inválida o expirada.", "Galaxy77K", MessageBoxButton.OK, MessageBoxImage.Error);
                BtnValidate.IsEnabled = true;
            }

            Loading.Visibility = Visibility.Collapsed;
        }

        private bool CheckKeyAgainstLocalList(string key, out string type, out DateTime? expire)
        {
            type = "LIFETIME";
            expire = null;

            if (!File.Exists(keysPath))
                return false;

            foreach (string line in File.ReadAllLines(keysPath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                if (line.Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
                {
                    if (key.StartsWith("G77K-1M"))
                    {
                        type = "1-MONTH";
                        expire = DateTime.UtcNow.AddDays(30);
                    }
                    else
                    {
                        type = "LIFETIME";
                    }
                    return true;
                }
            }

            return false;
        }

        private void SaveEncryptedLicense(string key, string type, DateTime? expire)
        {
            Directory.CreateDirectory(dataDirPath);

            string payload = $"{{\"license\":\"{key}\",\"type\":\"{type}\",\"activated\":\"{DateTime.UtcNow}\",\"expires\":\"{(expire.HasValue ? expire.Value.ToString("o") : "N/A")}\"}}";
            byte[] bytes = Encoding.UTF8.GetBytes(payload);

            using Aes aes = Aes.Create();
            byte[] aesKey = SHA256.HashData(Encoding.UTF8.GetBytes("GALAXY77K_HWID_PROFESSIONAL_SUITE_AES_KEY"));
            aes.Key = aesKey;
            aes.IV = new byte[16];

            using var enc = aes.CreateEncryptor();
            byte[] cipher = enc.TransformFinalBlock(bytes, 0, bytes.Length);

            File.WriteAllBytes(licenseFile, cipher);
        }

        private bool IsLicenseValid()
        {
            try
            {
                if (!File.Exists(licenseFile))
                    return false;

                byte[] cipher = File.ReadAllBytes(licenseFile);
                byte[] aesKey = SHA256.HashData(Encoding.UTF8.GetBytes("GALAXY77K_HWID_PROFESSIONAL_SUITE_AES_KEY"));

                using Aes aes = Aes.Create();
                aes.Key = aesKey;
                aes.IV = new byte[16];

                using var dec = aes.CreateDecryptor();
                byte[] plain = dec.TransformFinalBlock(cipher, 0, cipher.Length);
                string json = Encoding.UTF8.GetString(plain);

                if (json.Contains("\"type\":\"1-MONTH\""))
                {
                    int i = json.IndexOf("\"expires\":", StringComparison.OrdinalIgnoreCase);
                    if (i >= 0)
                    {
                        string sub = json.Substring(i + 11);
                        sub = sub.Trim('\"', '}', ' ');
                        if (DateTime.TryParse(sub, out DateTime expUtc))
                        {
                            if (DateTime.UtcNow > expUtc)
                                return false;
                        }
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void GoToMain()
        {
            var main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}

using Microsoft.Win32;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace WpfApp1.ViewModel.CommandLogic
{
    public static class SaveQuestionLogic
    {
        private static readonly byte[] Key = new byte[32]
        {
            0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08,
            0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F, 0x10,
            0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17, 0x18,
            0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F, 0x20
        };

        public static void Execute(QuestionFromViewModel viewModel, object? parameter)
        {
            // SaveFileDialog okienko
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Pliki JSON (*.json)|*.json",
                Title = "Zapisz Quizz",
                DefaultExt = "json",
                AddExtension = true
            };

            // Wyświetlenie SaveFileDialog i spradzenie czy 'zapisz' było kliknnięte
            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    // Konwersja do formatu JSON
                    string jsonData = JsonSerializer.Serialize(viewModel.QuestionForms);

                    // Szyfrowanie + zapis
                    EncryptAndSaveData(jsonData, saveFileDialog.FileName);
                    System.Windows.MessageBox.Show("Dane zostały pomyślnie zapisane",
                       "Informacja", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
                catch (Exception e)
                {
                    System.Windows.MessageBox.Show($"Wystąpił błąd podczas zapisywania: {e.Message}",
                       "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }
        public static bool CanExecute(QuestionFromViewModel viewModel, object? parameter)
        {
            return viewModel.QuestionForms.Count > 0;
        }

        private static void EncryptAndSaveData(string data, string filePath)
        {
            using var aes = Aes.Create();
            aes.Key = Key;
            aes.GenerateIV();

            // Utworzenie pliku i zapisanie IV na początku (by zdeszyfrować potem)
            using FileStream fileStream = new FileStream(filePath, FileMode.Create);
            fileStream.Write(aes.IV, 0, aes.IV.Length);

            // Obliczenie hash'u dla nieszyfrowanych danych (do weryfikacji po deszyfrowaniu)
            byte[] dataHash;
            using (var sha256 = SHA256.Create())
            {
                dataHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
            }

            // Zapianie długości hashu (4 bajty)
            byte[] hashLengthBytes = BitConverter.GetBytes(dataHash.Length);
            fileStream.Write(hashLengthBytes, 0, hashLengthBytes.Length);

            // Zapisanie samego hash'u
            fileStream.Write(dataHash, 0, dataHash.Length);

            // Zaszyfrowanie i zapisanie danych
            using var cryptoStream = new CryptoStream(fileStream, aes.CreateEncryptor(), CryptoStreamMode.Write);
            using var writer = new StreamWriter(cryptoStream);
            writer.Write(data);
        }

    }
}

using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using WpfApp1.Model.QuestionForm;

namespace WpfApp1.ViewModel.CommandLogic
{
    public static class LoadQuestionLogic
    {
        // Ten sam klucz co w SaveQuestionLogic
        private static readonly byte[] Key = new byte[32]
        {
            0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08,
            0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F, 0x10,
            0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17, 0x18,
            0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F, 0x20
        };

        public static void Execute(QuestionFromViewModel viewModel, object? parameter)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Pliki JSON (*.json)|*.json|Wszystkie pliki (*.*)|*.*",
                Title = "Otwórz Quizz"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    // Odczytaj i deszyfruj dane
                    string jsonData = DecryptAndLoadData(openFileDialog.FileName);

                    // Deserializacja danych JSON do kolekcji obiektów QuestionForm
                    var loadedQuestions = JsonSerializer.Deserialize<ObservableCollection<QuestionForm>>(jsonData);

                    if (loadedQuestions != null)
                    {
                        // Zastąpienie istniejące pytania wczytanymi
                        viewModel.QuestionForms.Clear();
                        foreach (var question in loadedQuestions)
                        {
                            viewModel.QuestionForms.Add(question);
                        }
                    }
                }
                catch (CryptographicException ex)
                {
                    System.Windows.MessageBox.Show($"Błąd deszyfrowania: {ex.Message}",
                        "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Wystąpił błąd podczas wczytywania: {ex.Message}",
                        "Błąd", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
        }

        public static bool CanExecute(QuestionFromViewModel viewModel, object? parameter)
        {
            return true;
        }

        private static string DecryptAndLoadData(string filePath)
        {
            using var fileStream = new FileStream(filePath, FileMode.Open);

            // Odczytanie IV (wektor inicjalizacji)
            byte[] iv = new byte[16];
            if (fileStream.Read(iv, 0, iv.Length) != iv.Length)
                throw new CryptographicException("Plik jest uszkodzony - nieprawidłowy IV");

            // Odczytanie hash'a
            byte[] hashLengthBytes = new byte[4];
            fileStream.Read(hashLengthBytes, 0, 4);
            int hashLength = BitConverter.ToInt32(hashLengthBytes, 0);

            byte[] originalHash = new byte[hashLength];
            fileStream.Read(originalHash, 0, hashLength);

            // Deszyfrowanie danych
            using var aes = Aes.Create();
            aes.Key = Key;
            aes.IV = iv;

            using var cryptoStream = new CryptoStream(
                fileStream, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using var reader = new StreamReader(cryptoStream);
            string decryptedData = reader.ReadToEnd();

            // Weryfikowanie hash'y
            byte[] decryptedHash;
            using (var sha256 = SHA256.Create())
            {
                decryptedHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(decryptedData));
            }

            // Porównanie hash'e aby sprawdzić integralność
            if (!CompareByteArrays(originalHash, decryptedHash))
                throw new CryptographicException("Dane są uszkodzone - nieprawidłowy hash SHA256");

            return decryptedData;
        }

        private static bool CompareByteArrays(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;
            return true;
        }
    }
}
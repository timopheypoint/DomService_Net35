using System.IO;
using System.Text;
using System.Windows.Forms;

namespace DomService.Services
{
    /// <summary>
    /// Модуль отображения текстовых документов (Этап 6).
    /// </summary>
    public class DocumentService
    {
        private RichTextBox _viewer;

        public DocumentService(RichTextBox viewer)
        {
            _viewer = viewer;
        }

        public void LoadDocument(string fileName)
        {
            string path = Path.Combine(Path.Combine(Application.StartupPath, "Help"), fileName);
            if (File.Exists(path))
            {
                // Читаем в кодировке Windows-1251, чтобы русский текст отображался корректно
                string text = File.ReadAllText(path, Encoding.GetEncoding(1251));
                _viewer.Text = text;
            }
            else
            {
                _viewer.Text = "Документ не найден: " + fileName;
            }
        }

        public void ShowInstruction()
        {
            LoadDocument("instruction.txt");
            _viewer.Visible = true;
            _viewer.BringToFront();
        }

        public void ShowReceiptSample()
        {
            LoadDocument("receipt_sample.txt");
            _viewer.Visible = true;
            _viewer.BringToFront();
        }

        public void Hide()
        {
            _viewer.Visible = false;
        }
    }
}

using System;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace DomService.Services
{
    /// <summary>
    /// Модуль аудио (Этап 7). Три сигнала: успех, ошибка, приветствие.
    /// </summary>
    public class AudioService
    {
        private SoundPlayer _beep;
        private SoundPlayer _welcome;
        private SoundPlayer _error;

        public AudioService()
        {
            try
            {
                string media = Path.Combine(Application.StartupPath, "Media");
                _beep = new SoundPlayer(Path.Combine(media, "beep.wav"));
                _welcome = new SoundPlayer(Path.Combine(media, "welcome.wav"));
                _error = new SoundPlayer(Path.Combine(media, "error.wav"));
            }
            catch
            {
                // Файлы могут отсутствовать
            }
        }

        public void PlayBeep()
        {
            try { if (_beep != null) _beep.Play(); }
            catch { }
        }

        public void PlayWelcome()
        {
            try { if (_welcome != null) _welcome.Play(); }
            catch { }
        }

        public void PlayError()
        {
            try { if (_error != null) _error.Play(); }
            catch { }
        }
    }
}

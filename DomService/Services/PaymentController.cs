using System.Collections.Generic;
using DomService.Models;

namespace DomService.Services
{
    public class PaymentController
    {
        private AudioService _audio;

        public PaymentController(AudioService audio)
        {
            _audio = audio;
        }

        public Account FindAccount(string accountNumber)
        {
            Account acc = DataStore.FindAccount(accountNumber);
            if (acc == null)
            {
                _audio.PlayError();
                DataStore.Log("Счёт не найден: " + accountNumber);
            }
            else
            {
                _audio.PlayBeep();
                DataStore.Log("Найден счёт " + accountNumber + " (" + acc.OwnerName + ")");
            }
            return acc;
        }

        public PaymentRecord Pay(Account account, string who)
        {
            List<Charge> selected = new List<Charge>();
            foreach (Charge c in account.Charges)
            {
                if (c.IsSelected && c.Amount > 0)
                    selected.Add(c);
            }

            if (selected.Count == 0)
            {
                _audio.PlayError();
                return null;
            }

            decimal total = 0;
            PaymentRecord record = new PaymentRecord();
            record.AccountNumber = account.AccountNumber;
            record.OwnerName = account.OwnerName;
            record.OperatorLogin = who;

            foreach (Charge ch in selected)
            {
                total += ch.Amount;
                record.Services.Add(ServiceTypeHelper.ToRussian(ch.Service));
                ch.Amount = 0;
            }
            record.Amount = total;

            DataStore.Payments.Add(record);
            DataStore.Log("Оплата " + total.ToString("N2") + " руб. по счёту " + account.AccountNumber + " (кто: " + who + ")");
            _audio.PlayWelcome();
            return record;
        }

        // Только пометка "отменён", долг НЕ возвращается
        public bool CancelPayment(string paymentId)
        {
            foreach (PaymentRecord rec in DataStore.Payments)
            {
                if (rec.Id == paymentId && !rec.IsCancelled)
                {
                    rec.IsCancelled = true;
                    DataStore.Log("Отменена запись об оплате " + paymentId);
                    return true;
                }
            }
            return false;
        }
    }
}

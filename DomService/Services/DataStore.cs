using System;
using System.Collections.Generic;
using DomService.Models;

namespace DomService.Services
{
    public static class DataStore
    {
        public static List<User> Users = new List<User>();
        public static List<Account> Accounts = new List<Account>();
        public static List<PaymentRecord> Payments = new List<PaymentRecord>();
        public static List<string> SystemLog = new List<string>();

        static DataStore()
        {
            // Плательщики привязаны к лицевым счетам
            Users.Add(new User("plat1", "1111", "Иванов Иван Иванович", UserRole.Payer, "10000001"));
            Users.Add(new User("plat2", "2222", "Смирнова Анна Петровна", UserRole.Payer, "10000002"));
            Users.Add(new User("plat3", "3333", "Козлов Дмитрий Олегович", UserRole.Payer, "10000003"));
            Users.Add(new User("oper", "1234", "Петрова Мария Сергеевна", UserRole.Operator));
            Users.Add(new User("adm", "1324", "Сидоров Алексей Викторович", UserRole.Admin));

            Account a1 = new Account("10000001", "Иванов Иван Иванович", "г. Москва, ул. Ленина, д. 10, кв. 25");
            a1.Charges.Add(new Charge(ServiceType.Electricity, 1850.50m, "Ноябрь 2026"));
            a1.Charges.Add(new Charge(ServiceType.Gas, 920.00m, "Ноябрь 2026"));
            a1.Charges.Add(new Charge(ServiceType.Water, 740.30m, "Ноябрь 2026"));
            a1.Charges.Add(new Charge(ServiceType.Penalty, 350.00m, "Пени за просрочку"));
            Accounts.Add(a1);

            Account a2 = new Account("10000002", "Смирнова Анна Петровна", "г. Москва, пр. Мира, д. 5, кв. 12");
            a2.Charges.Add(new Charge(ServiceType.Electricity, 2100.00m, "Ноябрь 2026"));
            a2.Charges.Add(new Charge(ServiceType.Gas, 0m, "Ноябрь 2026"));
            a2.Charges.Add(new Charge(ServiceType.Water, 680.00m, "Ноябрь 2026"));
            a2.Charges.Add(new Charge(ServiceType.Penalty, 120.00m, "Пени за просрочку"));
            Accounts.Add(a2);

            Account a3 = new Account("10000003", "Козлов Дмитрий Олегович", "г. Москва, ул. Гагарина, д. 3, кв. 7");
            a3.Charges.Add(new Charge(ServiceType.Electricity, 1450.75m, "Ноябрь 2026"));
            a3.Charges.Add(new Charge(ServiceType.Gas, 1100.00m, "Ноябрь 2026"));
            a3.Charges.Add(new Charge(ServiceType.Water, 890.20m, "Ноябрь 2026"));
            a3.Charges.Add(new Charge(ServiceType.Penalty, 500.00m, "Пени за просрочку"));
            Accounts.Add(a3);

            Account a4 = new Account("10000004", "Морозова Елена Викторовна", "г. Москва, ул. Пушкина, д. 15, кв. 42");
            a4.Charges.Add(new Charge(ServiceType.Electricity, 3200.00m, "Ноябрь 2026"));
            a4.Charges.Add(new Charge(ServiceType.Gas, 1500.00m, "Ноябрь 2026"));
            a4.Charges.Add(new Charge(ServiceType.Water, 0m, "Ноябрь 2026"));
            a4.Charges.Add(new Charge(ServiceType.Penalty, 890.00m, "Пени за просрочку"));
            Accounts.Add(a4);

            Account a5 = new Account("10000005", "Волков Сергей Николаевич", "г. Москва, пр. Победы, д. 8, кв. 3");
            a5.Charges.Add(new Charge(ServiceType.Electricity, 0m, "Ноябрь 2026"));
            a5.Charges.Add(new Charge(ServiceType.Gas, 0m, "Ноябрь 2026"));
            a5.Charges.Add(new Charge(ServiceType.Water, 0m, "Ноябрь 2026"));
            a5.Charges.Add(new Charge(ServiceType.Penalty, 0m, "Пени за просрочку"));
            Accounts.Add(a5);
        }

        public static void Log(string message)
        {
            SystemLog.Add(DateTime.Now.ToString("HH:mm:ss") + " — " + message);
        }

        public static Account FindAccount(string number)
        {
            if (number == null) return null;
            string n = number.Trim();
            foreach (Account a in Accounts)
            {
                if (a.AccountNumber == n)
                    return a;
            }
            return null;
        }

        public static User Authenticate(string login, string password)
        {
            if (login == null || password == null) return null;
            foreach (User u in Users)
            {
                if (string.Equals(u.Login, login, StringComparison.OrdinalIgnoreCase)
                    && u.Password == password
                    && !u.IsBlocked)
                    return u;
            }
            return null;
        }

        public static List<User> GetPayers()
        {
            List<User> list = new List<User>();
            foreach (User u in Users)
            {
                if (u.Role == UserRole.Payer)
                    list.Add(u);
            }
            return list;
        }
    }
}

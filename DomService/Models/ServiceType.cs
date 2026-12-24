namespace DomService.Models
{
    public enum ServiceType
    {
        Electricity, // Свет
        Gas,         // Газ
        Water,       // Вода
        Penalty      // Задолженность / пени
    }

    public static class ServiceTypeHelper
    {
        public static string ToRussian(ServiceType type)
        {
            switch (type)
            {
                case ServiceType.Electricity: return "Электроэнергия (свет)";
                case ServiceType.Gas: return "Газ";
                case ServiceType.Water: return "Вода";
                case ServiceType.Penalty: return "Задолженность / пени";
                default: return type.ToString();
            }
        }
    }
}

# UML-диаграмма классов
## Вариант 10 — «ДомСервис»

### Классы (8)

| Класс              | Назначение                              |
|--------------------|-----------------------------------------|
| User               | Пользователь системы (логин, роль)      |
| Account            | Лицевой счёт                            |
| Charge             | Начисление по услуге                    |
| PaymentRecord      | Запись об оплате                        |
| PaymentController  | Бизнес-логика оплаты                    |
| AudioService       | Воспроизведение звуков                  |
| DocumentService    | Загрузка текстовых документов           |
| MainForm / LoginForm | Формы интерфейса                      |

### Основные связи
- Account **содержит** (composition) список Charge
- PaymentController **использует** AudioService и DataStore
- MainForm **зависит от** PaymentController, DocumentService, AudioService
- User **имеет** UserRole (enum)

### PlantUML

```
@startuml
class User {
  +Login: string
  +Password: string
  +FullName: string
  +Role: UserRole
  +IsBlocked: bool
}

enum UserRole {
  Payer
  Operator
  Admin
}

class Account {
  +AccountNumber: string
  +OwnerName: string
  +Address: string
  +Charges: List<Charge>
  +TotalDebt(): decimal
  +SelectedTotal(): decimal
}

class Charge {
  +Service: ServiceType
  +Amount: decimal
  +Period: string
  +IsSelected: bool
}

enum ServiceType {
  Electricity
  Gas
  Water
}

class PaymentRecord {
  +Id: string
  +AccountNumber: string
  +OwnerName: string
  +Amount: decimal
  +Date: DateTime
  +OperatorLogin: string
  +Services: List<string>
  +IsCancelled: bool
}

class PaymentController {
  -audio: AudioService
  +FindAccount(number): Account
  +Pay(account, operator): PaymentRecord
  +CancelPayment(id): bool
}

class AudioService {
  +PlayBeep()
  +PlayWelcome()
  +PlayError()
}

class DocumentService {
  +LoadDocument(path)
  +ShowInstruction()
  +ShowReceiptSample()
  +Hide()
}

class MainForm {
  -currentUser: User
  -controller: PaymentController
  +FindAccount()
  +Pay()
  +KeyDown()
}

User --> UserRole
Account *-- Charge
Charge --> ServiceType
PaymentController --> AudioService
PaymentController --> Account
PaymentController --> PaymentRecord
MainForm --> PaymentController
MainForm --> DocumentService
MainForm --> AudioService
MainForm --> User
@enduml
```

### PNG-диаграмма

![Диаграмма классов «ДомСервис»](UML_Classes.png)

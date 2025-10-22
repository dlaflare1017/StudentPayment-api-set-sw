# StudentPaymentApi

## Описание

REST API для учёта студентов, специальностей и оплаты обучения. Проект реализован на ASP.NET Core с использованием паттерна MVC, ViewModel, SQLite, миграций и Swagger UI.

---

## Основные сущности
- **Student** — студент
- **PriceList** — специальность (код, название, стоимость)

## ViewModel
- **StudentViewModel** — для CRUD-операций со студентами
- **PriceListViewModel** — для работы с прайс-листом
- **StudentPaymentViewModel, SpecialtyGroupViewModel** — для ручек /overpaid и /debtors

---

## Основные ручки

### Студенты
- `GET    /api/students` — список всех студентов (ViewModel)
- `GET    /api/students/{id}` — студент по id
- `POST   /api/students` — создать студента
- `PUT    /api/students/{id}` — обновить студента
- `DELETE /api/students/{id}` — удалить студента
- `GET    /api/students/overpaid` — переплатившие (группировка по специальности)
- `GET    /api/students/debtors` — должники (группировка по специальности)

### Прайс-листы
- `GET    /api/pricelists` — все специальности
- `GET    /api/pricelists/{code}` — по коду
- `POST   /api/pricelists` — создать
- `PUT    /api/pricelists/{code}` — обновить
- `DELETE /api/pricelists/{code}` — удалить (если нет студентов)

---

## Примеры структуры ответа

### StudentViewModel
```json
{
  "id": 1,
  "fullName": "Иванов Иван",
  "admissionYear": 2022,
  "specialtyCode": "SPEC-001",
  "paidAmount": 50000
}
```

### PriceListViewModel
```json
{
  "specialtyCode": "SPEC-001",
  "specialtyName": "Информационные системы",
  "annualFee": 60000
}
```

### SpecialtyGroupViewModel (для /overpaid и /debtors)
```json
{
  "specialtyCode": "SPEC-001",
  "specialtyName": "Информационные системы",
  "students": [
    {
      "fullName": "Иванов Иван",
      "admissionYear": 2022,
      "paidAmount": 70000,
      "annualFee": 60000,
      "delta": 10000
    }
  ]
}
```

---

## Запуск

1. Установить .NET 8 SDK
2. Клонировать репозиторий
3. В папке проекта:
   ```sh
   dotnet build
   dotnet run
   ```
4. Открыть Swagger UI: http://localhost:5000/swagger

**Если порт 5000 занят — запустите на другом порту, например:**
```sh
dotnet run --urls=http://localhost:5001
```

---

## Автор
Владислав Климайтис, 23-ИСП-3/1 
# История исправлений

## Исправления от 06.04.2026

### Исправлены предупреждения компилятора CS8602 и CS8629

Все исправления связаны с безопасной обработкой nullable-ссылок в C#.

#### 1. ClientService.cs (строки 85-86)
**Проблема:** Разыменование вероятной пустой ссылки при поиске клиентов
**Исправление:** Добавлены проверки на null для полей `Inn` и `ContactPerson`

```csharp
// До:
c.Inn.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
c.ContactPerson.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)

// После:
(c.Inn != null && c.Inn.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
(c.ContactPerson != null && c.ContactPerson.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
```

#### 2. ContractorService.cs (строки 85-86)
**Проблема:** Разыменование вероятной пустой ссылки при поиске подрядчиков
**Исправление:** Добавлены проверки на null для полей `Inn` и `ContactPerson`

```csharp
// До:
c.Inn.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
c.ContactPerson.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)

// После:
(c.Inn != null && c.Inn.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
(c.ContactPerson != null && c.ContactPerson.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
```

#### 3. ForecastService.cs (строка 60)
**Проблема:** Тип значения, допускающего NULL, может быть NULL
**Исправление:** Добавлен null-forgiving оператор `!` для явного указания, что значения не null

```csharp
// До:
.Select(s => (s.ActualEndDate.Value - s.ActualStartDate.Value).Days)

// После:
.Select(s => (s.ActualEndDate!.Value - s.ActualStartDate!.Value).Days)
```

#### 4. VarianceAnalysisService.cs (строка 177)
**Проблема:** Тип значения, допускающего NULL, может быть NULL
**Исправление:** Добавлен null-forgiving оператор `!`

```csharp
// До:
var totalDays = activeStages.Average(s => (DateTime.Now - s.ActualStartDate.Value).Days);

// После:
var totalDays = activeStages.Average(s => (DateTime.Now - s.ActualStartDate!.Value).Days);
```

#### 5. EmployeesView.xaml.cs (строка 172)
**Проблема:** Разыменование вероятной пустой ссылки при поиске сотрудников
**Исправление:** Добавлена проверка на null для поля `Phone`

```csharp
// До:
emp.Phone.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)

// После:
(emp.Phone != null && emp.Phone.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
```

### Результат

✅ **Все предупреждения CS8602 и CS8629 устранены**
✅ **Проект собирается успешно без предупреждений**
✅ **Функциональность сохранена**
✅ **Код стал безопаснее и надёжнее**

---

### Статус сборки

**До исправлений:**
```
Сборка успешно выполнено с предупреждениями (9) через 8,1 с
```

**После исправлений:**
```
Сборка успешно выполнено через 3,1 с
```

Общее назначение

Приложение представляет собой информационную систему для работы с базами данных о бронетехнике времен Второй мировой войны. Программа позволяет просматривать, фильтровать и анализировать данные о различных танках и их классификации.

Основные функции
1. Загрузка и инициализация данных

    При запуске приложение автоматически загружает две базы данных:

        База 1: Список из 25 танков с характеристиками

        База 2: Классификация типов танков с их достоинствами и недостатками

    Окно приложения разворачивается на весь экран для удобного просмотра

2. Просмотр баз данных

Кнопка "OpenBase" - отображает основную базу данных танков:

    Название танка

    Тип техники

    Страна-производитель

    Максимальная скорость

    Калибр орудия

Кнопка "OpenBase2" - отображает классификацию типов танков:

    Тип техники (5 категорий)

    Тактические достоинства

    Характерные недостатки

3. Система фильтрации и поиска
Поиск танков с максимальным калибром

    Находит все танки с наибольшим калибром орудия

    Отображает их в таблице с полными характеристиками

Фильтр по типу танка

    Пользователь выбирает тип из выпадающего списка (ComboBox)

    Отображаются все танки выбранного типа:

        Лёгкий танк

        Средний танк

        Тяжёлый танк

        ПТ-САУ

        САУ

Фильтр по стране-производителю

    Выбор страны из выпадающего списка

    Отображение всей техники выбранной страны:

        СССР

        США

        Германия

        Великобритания

Фильтр по диапазону скорости

    Ввод минимальной и максимальной скорости в текстовые поля

    Поиск танков, чья скорость попадает в заданный диапазон

    Валидация ввода (проверка корректности диапазона)




```mermaid
flowchart TD
    Start[Запуск приложения] --> Load[Form1_Load]
    Load --> InitData[Инициализация данных]
    InitData --> LoadTanks[Загрузка 25 танков]
    InitData --> LoadTypes[Загрузка 5 типов танков]
    InitData --> Maximize[Развернуть окно]
    
    LoadTanks --> WaitInput[Ожидание действий пользователя]
    LoadTypes --> WaitInput
    
    WaitInput --> OpenBase[Кнопка БД танков]
    WaitInput --> OpenBase2[Кнопка БД типов]
    WaitInput --> MaxCaliber[Макс. калибр]
    WaitInput --> FilterType[Фильтр по типу]
    WaitInput --> FilterCountry[Фильтр по стране]
    WaitInput --> FilterSpeed[Фильтр по скорости]
    WaitInput --> MaxSpeed[Макс. скорость]
    
    OpenBase --> ClearOld[Очистка старых данных]
    OpenBase2 --> ClearOld
    MaxCaliber --> ClearOld
    FilterType --> ClearOld
    FilterCountry --> ClearOld
    FilterSpeed --> ClearOld
    MaxSpeed --> ClearOld
    
    ClearOld --> CreateTable[Создание DataGridView]
    
    CreateTable --> LoadData[Загрузка данных]
    
    LoadData --> Display[Отображение таблицы]
    
    FilterType --> CheckType{Тип выбран?}
    CheckType -->|Да| GetByType[Получить танки по типу]
    CheckType -->|Нет| ShowError[Показать ошибку]
    
    FilterCountry --> CheckCountry{Страна выбрана?}
    CheckCountry -->|Да| GetByCountry[Получить танки по стране]
    CheckCountry -->|Нет| ShowError
    
    FilterSpeed --> CheckSpeed{Скорости валидны?}
    CheckSpeed -->|Да| GetBySpeed[Получить по диапазону]
    CheckSpeed -->|Нет| ShowError
    
    MaxCaliber --> FindMaxCal[Найти макс. калибр]
    FindMaxCal --> GetMaxCalTanks[Получить танки с макс. калибром]
    
    MaxSpeed --> FindMaxSpeed[Найти макс. скорость]
    FindMaxSpeed --> GetMaxSpeedTanks[Получить танки с макс. скоростью]
    
    GetByType --> CheckEmptyType{Есть результаты?}
    GetByCountry --> CheckEmptyCountry{Есть результаты?}
    GetBySpeed --> CheckEmptySpeed{Есть результаты?}
    GetMaxCalTanks --> CheckEmptyCal{Есть результаты?}
    GetMaxSpeedTanks --> CheckEmptySpeedTanks{Есть результаты?}
    
    CheckEmptyType -->|Да| CreateTable
    CheckEmptyType -->|Нет| ShowEmpty[Показать сообщение]
    CheckEmptyCountry -->|Да| CreateTable
    CheckEmptyCountry -->|Нет| ShowEmpty
    CheckEmptySpeed -->|Да| CreateTable
    CheckEmptySpeed -->|Нет| ShowEmpty
    CheckEmptyCal -->|Да| CreateTable
    CheckEmptyCal -->|Нет| ShowEmpty
    CheckEmptySpeedTanks -->|Да| CreateTable
    CheckEmptySpeedTanks -->|Нет| ShowEmpty
    
    ShowEmpty --> WaitInput
    ShowError --> WaitInput
    Display --> WaitInput
    
    classDef process fill:#e3f2fd,stroke:#1976d2,stroke-width:2px
    classDef decision fill:#fff3e0,stroke:#f57c00,stroke-width:2px
    classDef data fill:#e8f5e8,stroke:#388e3c,stroke-width:2px
    classDef startend fill:#fce4ec,stroke:#c2185b,stroke-width:3px
    
    class Start,WaitInput startend
    class Load,InitData,ClearOld,CreateTable,LoadData,Display process
    class CheckType,CheckCountry,CheckSpeed,CheckEmptyType,CheckEmptyCountry,CheckEmptySpeed,CheckEmptyCal,CheckEmptySpeedTanks decision
    class LoadTanks,LoadTypes,GetByType,GetByCountry,GetBySpeed,FindMaxCal,GetMaxCalTanks,FindMaxSpeed,GetMaxSpeedTanks data
```

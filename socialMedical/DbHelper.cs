using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace socialMedical
{
    public class DbHelper
    {
        private const string DbName = "social_medical.db";
        
        public static string ConnectionString => $"Data Source={DbName}";

        public void InitializeDatabase()
        {
            if (!File.Exists(DbName))
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();

                    // --- 1. СОЗДАНИЕ ТАБЛИЦ ---
                    
                    string createWardsTable = @"
                    CREATE TABLE IF NOT EXISTS Wards (
                        ID_Ward INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        BirthDate TEXT, 
                        Gender TEXT,
                        AdmissionDate TEXT,
                        Diagnosis TEXT,
                        ID_Department INTEGER
                    );";
                    
                    string createDepartmentsTable = @"
                    CREATE TABLE IF NOT EXISTS Departments (
                        ID_Department INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        CareSpecifics TEXT,
                        Capacity INTEGER
                    );";
                
                    string createStaffTable = @"
                    CREATE TABLE IF NOT EXISTS Staff (
                        ID_Staff INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Position TEXT,
                        Specialization TEXT,
                        Phone TEXT,
                        Login TEXT UNIQUE,
                        Password TEXT,
                        Role TEXT
                    );";
                    
                    string createRehabTable = @"
                    CREATE TABLE IF NOT EXISTS RehabPrograms (
                        ID_Program INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Category TEXT NOT NULL,
                        ID_Staff INTEGER,
                        DurationDays INTEGER,
                        FOREIGN KEY(ID_Staff) REFERENCES Staff(ID_Staff)
                    );";
                    
                    string createHealthLogTable = @"
                    CREATE TABLE IF NOT EXISTS HealthLog (
                        ID_Log INTEGER PRIMARY KEY AUTOINCREMENT,
                        ID_Ward INTEGER,
                        ID_Staff INTEGER,
                        LogDate TEXT,
                        EventType TEXT,
                        Notes TEXT,
                        FOREIGN KEY(ID_Ward) REFERENCES Wards(ID_Ward),
                        FOREIGN KEY(ID_Staff) REFERENCES Staff(ID_Staff)
                    );";
                                        
                    string createTherapyTable = @"
                    CREATE TABLE IF NOT EXISTS TherapySessions (
                        ID_Session INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        ID_Department INTEGER,
                        ID_Staff INTEGER,
                        SessionDate TEXT,
                        ResultNotes TEXT,
                        FOREIGN KEY(ID_Department) REFERENCES Departments(ID_Department),
                        FOREIGN KEY(ID_Staff) REFERENCES Staff(ID_Staff)
                    );";

                    // Выполняем создание таблиц
                    ExecuteCommand(createDepartmentsTable, connection);
                    ExecuteCommand(createWardsTable, connection);
                    ExecuteCommand(createStaffTable, connection);
                    ExecuteCommand(createRehabTable, connection);
                    ExecuteCommand(createHealthLogTable, connection);
                    ExecuteCommand(createTherapyTable, connection);

                    // --- 2. ЗАПОЛНЕНИЕ ДАННЫМИ (SEEDING) ---
                    
                    // Сотрудники (ID 1 - Админ, 2 - Врач, 3 - Психолог, 4 - Дефектолог, 5 - Воспитатель)
                    string seedStaff = @"
                    INSERT OR IGNORE INTO Staff (FullName, Position, Specialization, Phone, Login, Password, Role) VALUES 
                    ('Главный Администратор', 'Администрация', 'Системный', '+7 (999) 999-99-99', 'admin', 'admin', 'Администратор'),
                    ('Смирнова Анна Ивановна', 'Врач', 'Педиатр', '+7 (900) 111-22-33', 'doc', '1234', 'Врач'),
                    ('Иванов Петр Сергеевич', 'Психолог', 'Детский психолог', '+7 (900) 444-55-66', 'psy', '1234', 'Воспитатель/Педагог'),
                    ('Сидорова Мария Павловна', 'Педагог-дефектолог', 'Логопед', '+7 (900) 777-88-99', 'def', '1234', 'Воспитатель/Педагог'),
                    ('Кузнецова Елена Влад.', 'Воспитатель', 'Старший воспитатель', '+7 (900) 000-11-22', 'vosp', '1234', 'Воспитатель/Педагог');";

                    // Программы ИПР (Привязаны к сотрудникам 2, 3, 4, 5)
                    string seedRehab = @"
                    INSERT INTO RehabPrograms (Name, Category, ID_Staff, DurationDays) VALUES
                    ('ЛФК и Массаж', 'Медицинская реабилитация', 2, 30),
                    ('Арт-терапия и эмоции', 'Психологическая коррекция', 3, 45),
                    ('Развитие речи', 'Дефектологическая программа', 4, 60),
                    ('Социализация', 'Социально-бытовая адаптация', 5, 90);";

                    // Отделения (Специфика ухода берет названия из программ ИПР)
                    string seedDepartments = @"
                    INSERT INTO Departments (Name, CareSpecifics, Capacity) VALUES
                    ('Отделение Милосердия', 'ЛФК и Массаж', 15),
                    ('Отделение Психологической помощи', 'Арт-терапия и эмоции', 10),
                    ('Отделение Раннего развития', 'Развитие речи', 12);";

                    // Воспитанники (Привязаны к отделениям 1, 2, 3)
                    string seedWards = @"
                    INSERT INTO Wards (FullName, BirthDate, Gender, AdmissionDate, Diagnosis, ID_Department) VALUES
                    ('Алексеев Максим Игоревич', '2015-05-12', 'Мужской', '2023-01-10', 'ДЦП', 1),
                    ('Морозова София Андреевна', '2016-08-20', 'Женский', '2023-02-15', 'ЗПРР', 2),
                    ('Волков Артем Дмитриевич', '2017-11-05', 'Мужской', '2023-03-20', 'Алалия', 3),
                    ('Зайцева Алиса Сергеевна', '2018-02-28', 'Женский', '2023-04-25', 'Сколиоз 2 степени', 1);";

                    // Журнал здоровья (Привязан к воспитанникам и сотрудникам)
                    string seedHealthLog = @"
                    INSERT INTO HealthLog (ID_Ward, ID_Staff, LogDate, EventType, Notes) VALUES
                    (1, 2, '2024-05-10 10:00', 'Плановый осмотр', 'Состояние стабильное, жалоб нет.'),
                    (2, 3, '2024-05-11 11:30', 'Обострение / Жалоба', 'Повышенная тревожность, проведена беседа.'),
                    (3, 4, '2024-05-12 14:00', 'Плановый осмотр', 'Прогресс в произношении шипящих звуков.'),
                    (4, 2, '2024-05-13 09:15', 'Процедура / Укол', 'Курс витаминов группы В.');";

                    // Занятия (Привязаны к отделениям и сотрудникам)
                    string seedTherapy = @"
                    INSERT INTO TherapySessions (Name, ID_Department, ID_Staff, SessionDate, ResultNotes) VALUES
                    ('Групповая лечебная гимнастика', 1, 2, '2024-05-14 10:00', 'Дети активно участвовали, Максим А. показал улучшение координации.'),
                    ('Песочная терапия', 2, 3, '2024-05-15 11:00', 'Снятие эмоционального напряжения, София М. стала более контактной.'),
                    ('Логопедический массаж', 3, 4, '2024-05-16 12:00', 'Артем В. перенес процедуру хорошо, тонус мышц лица снижен.'),
                    ('Развивающие игры на воздухе', 1, 5, '2024-05-17 16:00', 'Отличная активность, Алиса З. стала инициатором игры.');";

                    // Выполняем добавление данных
                    ExecuteCommand(seedStaff, connection);
                    ExecuteCommand(seedRehab, connection);
                    ExecuteCommand(seedDepartments, connection);
                    ExecuteCommand(seedWards, connection);
                    ExecuteCommand(seedHealthLog, connection);
                    ExecuteCommand(seedTherapy, connection);
                }
            }
        }

        private void ExecuteCommand(string query, SqliteConnection connection)
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandText = query;
                command.ExecuteNonQuery();
            }
        }
    }
}
using StudyTracker.BLL.Services;
using StudyTracker.DAL.Repositories;
using StudyTracker.PL;

// Собираем слои снизу вверх: данные → логика → интерфейс.
var repository = new StudySessionRepository();
var service = new StudySessionService(repository);

// Тестовые данные. Добавляем через сервис, поэтому они тоже проходят проверки
service.Create("ООП", 60, 3, "4 принципа");
service.Create("CLR", 90, 2, "JIT vs AOT");
service.Create("SQL", 45, 1, "");

var menu = new ConsoleMenu(service);
menu.Run();
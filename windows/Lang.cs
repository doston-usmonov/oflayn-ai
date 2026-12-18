using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

// Dastur tili: o'zbekcha (asosiy), inglizcha, ruscha. Koddagi matnlar o'zbekcha yoziladi, Lang.T ularni tanlangan tilga o'giradi.
public static class Lang
{
    public static readonly string[] Codes = { "uz", "en", "ru" };
    public static readonly string[] Names = { "O'zbekcha", "English", "\u0420\u0443\u0441\u0441\u043a\u0438\u0439" };
    static string code;
    static Dictionary<string, string[]> map;

    public static string Code { get { if (code == null) code = Detect(); return code; } }
    public static int Index { get { return Math.Max(0, Array.IndexOf(Codes, Code)); } }
    static bool Valid(string c) { return c != null && Array.IndexOf(Codes, c) >= 0; }

    // Tartib: saqlangan sozlama, o'rnatuvchida tanlangan til, eski o'rnatma (o'zbekcha), Windows tili
    static string Detect()
    {
        bool installed = false;
        try
        {
            installed = File.Exists(Server.SettingsFile);
            if (installed) { string l = Settings.Load().lang; if (Valid(l)) return l; }
        }
        catch { }
        string e = Environment.GetEnvironmentVariable("OFLAYN_LANG");
        if (Valid(e)) return e;
        if (installed) return "uz";
        string ui = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, region = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
        return ui == "uz" || region == "uz" ? "uz" : ui == "ru" ? "ru" : "en";
    }

    public static string T(string s)
    {
        if (Code == "uz") return s;
        if (map == null)
        {
            Dictionary<string, string[]> m = new Dictionary<string, string[]>();
            for (int i = 0; i + 2 < Data.Length; i += 3) m[Data[i]] = new[] { Data[i + 1], Data[i + 2] };
            map = m;
        }
        string[] v;
        return map.TryGetValue(s, out v) ? v[Code == "en" ? 0 : 1] : s;
    }

    // o'zbekcha, inglizcha, ruscha
    static readonly string[] Data =
    {
        "\n\nDavom etilsinmi?", "\n\nContinue?", "\n\nПродолжить?",
        "  (yuklanadi)", "  (will download)", "  (будет скачана)",
        " (tavsiya)", " (recommended)", " (рекомендуется)",
        " MB/s,  qoldi: ", " MB/s,  left: ", " МБ/с,  осталось: ",
        "\"{0}\" vazifasi Windows'da topilmadi.", "The task \"{0}\" was not found in Windows.", "Задача «{0}» не найдена в Windows.",
        "1 daqiqadan kam", "less than a minute", "меньше минуты",
        "1 soatdan keyin", "After 1 hour", "Через 1 час",
        "1 soatga", "For 1 hour", "На 1 час",
        "10 daqiqadan keyin", "After 10 minutes", "Через 10 минут",
        "2 soatdan keyin", "After 2 hours", "Через 2 часа",
        "2 soatga", "For 2 hours", "На 2 часа",
        "30 daqiqadan keyin", "After 30 minutes", "Через 30 минут",
        "30 daqiqaga", "For 30 minutes", "На 30 минут",
        "32 ming token", "32K tokens", "32 тыс. токенов",
        "64 ming token (tavsiya)", "64K tokens (recommended)", "64 тыс. (рекомендуется)",
        "96 ming token (sekinroq)", "96K tokens (slower)", "96 тыс. (медленнее)",
        "Alohida toza oyna (tavsiya)", "Clean window (recommended)", "Чистое окно (рекомендуется)",
        "Aloqa uzildi, qayta ulanmoqda", "Connection lost, reconnecting", "Связь прервалась, переподключение",
        "Amal bajarilmadi.", "The action failed.", "Действие не выполнено.",
        "Arxivda noto'g'ri yo'l bor.", "The archive contains an invalid path.", "В архиве есть недопустимый путь.",
        "Arxivdan server chiqmadi.", "The server was not found in the archive.", "В архиве не оказалось сервера.",
        "Avtomatik yonish o'zgarmadi.", "Autostart was not changed.", "Автозапуск не изменён.",
        "Bekor qilish", "Cancel", "Отменить",
        "Biroz kuting", "Please wait", "Подождите немного",
        "Bo'sh RAM", "Free RAM", "Свободно ОЗУ",
        "Bo'sh port topilmadi.", "No free port found.", "Свободный порт не найден.",
        "Boshqa dastur egallagan, masalan LM Studio", "Taken by another program, for example LM Studio", "Занят другой программой, например LM Studio",
        "Brauzer ochilmadi.", "Could not open the browser.", "Не удалось открыть браузер.",
        "Brauzer vositasi bu kompyuterda yo'q. Internetdan 100 MB yuklanadi.", "The browser tool is not on this computer. 100 MB will be downloaded from the internet.", "Инструмента для браузера на этом компьютере нет. Из интернета будет скачано 100 МБ.",
        "Brauzer vositasi ishga tushmadi. ", "The browser tool did not start. ", "Инструмент для браузера не запустился. ",
        "Brauzer vositasi o'rnatilmoqda", "Installing the browser tool", "Установка инструмента для браузера",
        "Brauzer vositasi yuklanmoqda", "Downloading the browser tool", "Загрузка инструмента для браузера",
        "Brauzer vositasi: ", "Browser tool: ", "Инструмент для браузера: ",
        "Brauzer vositasini ochib bo'lmadi. ", "Could not unpack the browser tool. ", "Не удалось распаковать инструмент для браузера. ",
        "Brauzerda chat", "Chat in browser", "Чат в браузере",
        "Brauzerni boshqarish", "Browser control", "Управление браузером",
        "Bu dastur Windows bilan birga yonsin", "Start this program with Windows", "Запускать эту программу вместе с Windows",
        "Bu kompyuter protsessori (ARM) qo'llanmaydi", "This computer's processor (ARM) is not supported", "Процессор этого компьютера (ARM) не поддерживается",
        "Bu kompyuter xotirasi tanlangan model uchun kam. U juda sekin ishlashi yoki yonmasligi mumkin.\n\nBaribir o'rnatilsinmi?", "This computer does not have enough memory for the selected model. It may run very slowly or fail to start.\n\nInstall anyway?", "У этого компьютера мало памяти для выбранной модели. Она может работать очень медленно или не запуститься.\n\nВсё равно установить?",
        "Bu kompyuterda Oflayn AI bor. Yangi versiyaga almashtirilsinmi?\n\nModel va sozlamalar saqlanadi.", "Oflayn AI is already on this computer. Replace it with the new version?\n\nThe model and settings are kept.", "На этом компьютере уже есть Oflayn AI. Заменить новой версией?\n\nМодель и настройки сохранятся.",
        "Claude Code bu kompyuterda yo'q. Rasmiy manbadan (winget) o'rnatilsinmi?\n\nO'rnatilgach, shu tugmani yana bosing.", "Claude Code is not on this computer. Install it from the official source (winget)?\n\nWhen it is installed, press this button again.", "Claude Code на этом компьютере нет. Установить из официального источника (winget)?\n\nПосле установки нажмите эту кнопку ещё раз.",
        "Claude Code ochilmadi.", "Could not open Claude Code.", "Не удалось открыть Claude Code.",
        "Claude Code qaysi papkada ochilsin?", "In which folder should Claude Code open?", "В какой папке открыть Claude Code?",
        "Claude Code sayt ocha olishi uchun yoqing", "Turn on so that Claude Code can open websites", "Включите, чтобы Claude Code мог открывать сайты",
        "Claude Code'ni ochish", "Open Claude Code", "Открыть Claude Code",
        "Dastur shu yerda ishlayapti. Ochish uchun belgini bosing.", "The program keeps running here. Click the icon to open it.", "Программа работает здесь. Чтобы открыть, нажмите на значок.",
        "Dasturdan chiqish (model o'z holicha qoladi)", "Exit the program (the model stays as it is)", "Выйти из программы (модель останется как есть)",
        "Davom etish", "Resume", "Продолжить",
        "Davom ettirish", "Resume", "Продолжить",
        "Diskda joy tugadi.", "The disk is full.", "На диске закончилось место.",
        "Diskda joy yetmaydi. Boshqa disk yoki yengilroq modelni tanlang.", "Not enough disk space. Choose another disk or a lighter model.", "На диске не хватает места. Выберите другой диск или модель легче.",
        "Diskda joy yetmaydi: {0} GB kerak.", "Not enough disk space: {0} GB needed.", "На диске не хватает места: нужно {0} ГБ.",
        "Eng yaxshi javob sifati", "Best answer quality", "Лучшее качество ответов",
        "Fayl buzilib tushdi va o'chirildi: {0}. Qayta urinib ko'ring.", "The file arrived damaged and was deleted: {0}. Try again.", "Файл скачался повреждённым и удалён: {0}. Попробуйте снова.",
        "Google modeli, eng kattasi", "Google model, the largest", "Модель Google, самая большая",
        "Google modeli, eng yengili", "Google model, the lightest", "Модель Google, самая лёгкая",
        "Google modeli, o'rtacha kompyuterlar uchun", "Google model, for mid-range computers", "Модель Google, для средних компьютеров",
        "Google modeli, tez ishlaydigan turi", "Google model, the fast variant", "Модель Google, быстрый вариант",
        "Hech qachon", "Never", "Никогда",
        "Internetdan {0} GB yuklanadi. Yuklash paytida hozirgi model ishlayveradi, bekor qilsangiz yuklangan qismi saqlanadi.\n\nBoshlansinmi?", "{0} GB will be downloaded from the internet. The current model keeps working during the download; if you cancel, the downloaded part is kept.\n\nStart?", "Из интернета будет скачано {0} ГБ. Во время загрузки текущая модель продолжает работать; если отменить, скачанная часть сохранится.\n\nНачать?",
        "Internetga ulanib bo'lmadi. Aloqani tekshirib, \"Davom ettirish\"ni bosing.", "Could not connect to the internet. Check the connection and press \"Resume\".", "Не удалось подключиться к интернету. Проверьте связь и нажмите «Продолжить».",
        "Ishlatilmasa, uxlasin", "Sleep when idle", "Засыпать при простое",
        "Ishlatish", "Use", "Использование",
        "Ishlatish uchun \"Yoqish\"ni bosing", "Press \"Start\" to use it", "Чтобы пользоваться, нажмите «Включить»",
        "Javob beryapti", "Answering", "Отвечает",
        "Javobdan oldin o'ylasin (sekinroq)", "Think before answering (slower)", "Размышлять перед ответом (медленнее)",
        "Jurnal hali yo'q.", "There is no log yet.", "Журнала пока нет.",
        "Kengaytma", "Extension", "Расширение",
        "Kerak: {0}, diskda bo'sh: {1}", "Needed: {0}, free on disk: {1}", "Нужно: {0}, свободно на диске: {1}",
        "Kontekst hajmi", "Context size", "Размер контекста",
        "Kuchsizroq kompyuterlar uchun, xatosi ko'proq", "For weaker computers, more mistakes", "Для слабых компьютеров, больше ошибок",
        "Lokal modelni o'rnatish", "Install a local model", "Установка локальной модели",
        "Mavjud model tekshirilmoqda", "Verifying the existing model", "Проверка имеющейся модели",
        "Microsoft Visual C++ kutubxonasi o'rnatilmadi. Windows ruxsat so'raganda \"Ha\"ni bosing.", "The Microsoft Visual C++ runtime was not installed. Press \"Yes\" when Windows asks for permission.", "Библиотека Microsoft Visual C++ не установлена. Когда Windows запросит разрешение, нажмите «Да».",
        "Microsoft Visual C++ kutubxonasi o'rnatilmoqda", "Installing the Microsoft Visual C++ runtime", "Установка библиотеки Microsoft Visual C++",
        "Microsoft kutubxonasi imzosi tasdiqlanmadi.", "The signature of the Microsoft runtime could not be verified.", "Подпись библиотеки Microsoft не подтверждена.",
        "Model", "Model", "Модель",
        "Model Windows bilan birga yonsin", "Start the model with Windows", "Запускать модель вместе с Windows",
        "Model hozir javob beryapti. To'xtatilsa, bu javob yo'qoladi.\n\nDavom etilsinmi?", "The model is answering right now. If it is stopped, this answer will be lost.\n\nContinue?", "Модель сейчас отвечает. Если её остановить, этот ответ пропадёт.\n\nПродолжить?",
        "Model hozir so'rov ustida ishlayapti", "The model is working on a request right now", "Модель сейчас обрабатывает запрос",
        "Model sozlamalari", "Model settings", "Настройки модели",
        "Model xotirada, so'rov kutyapti", "The model is in memory, waiting for requests", "Модель в памяти, ждёт запросов",
        "Model yuklandi. Unga o'tish uchun \"Saqlash\"ni bosing.", "The model has been downloaded. Press \"Save\" to switch to it.", "Модель скачана. Чтобы перейти на неё, нажмите «Сохранить».",
        "Model yuklanmoqda", "Downloading the model", "Загрузка модели",
        "Model {0}'da siz kirgan akkauntlar (pochta, bank) nomidan harakat qila oladi. Claude Code so'ragan har bir ruxsatni o'qib, keyin tasdiqlang.\n\nBuning uchun brauzerga Microsoft'ning \"Playwright Extension\" kengaytmasini o'zingiz o'rnatasiz, hozir uning sahifasi ochiladi.", "The model will be able to act on behalf of the accounts you are signed in to in {0} (mail, bank). Read every permission Claude Code asks for before you approve it.\n\nFor this you install Microsoft's \"Playwright Extension\" in the browser yourself; its page will open now.", "Модель сможет действовать от имени аккаунтов, в которые вы вошли в {0} (почта, банк). Читайте каждое разрешение, которое запрашивает Claude Code, и только потом подтверждайте.\n\nДля этого вы сами устанавливаете в браузер расширение Microsoft «Playwright Extension»; сейчас откроется его страница.",
        "Nusxalanmoqda: ", "Copying: ", "Копирование: ",
        "O'chiq", "Off", "Выключено",
        "O'rnatish", "Install", "Установить",
        "O'rnatish tugamadi", "Installation did not finish", "Установка не завершена",
        "O'rnatuvchi ochilmadi.", "Could not open the installer.", "Не удалось открыть установщик.",
        "O'rtacha tezlik", "Average speed", "Средняя скорость",
        "O'z brauzerim", "My own browser", "Мой браузер",
        "O'zim davom ettirguncha", "Until I resume", "Пока не продолжу сам",
        "Ochib bo'lmadi.\n\n", "Could not open.\n\n", "Не удалось открыть.\n\n",
        "Odatda 10-30 soniya oladi", "Usually takes 10-30 seconds", "Обычно занимает 10-30 секунд",
        "Oflayn AI - o'rnatish", "Oflayn AI - Setup", "Oflayn AI - установка",
        "Oldingi suhbatni davom ettirish", "Continue the previous conversation", "Продолжить прошлый разговор",
        "Oynani ochish", "Open window", "Открыть окно",
        "Papka", "Folder", "Папка",
        "Papka: ", "Folder: ", "Папка: ",
        "Pauza", "Pause", "Пауза",
        "Pauza qilinmoqda", "Pausing", "Постановка на паузу",
        "Pauza tugaganda modelni shu dastur yoqadi. Chiqsangiz, model o'zi yonmaydi.\n\nChiqilsinmi?", "This program starts the model when the pause ends. If you exit, the model will not start by itself.\n\nExit?", "Когда пауза закончится, модель включит эта программа. Если выйти, модель сама не включится.\n\nВыйти?",
        "Pauzada", "Paused", "На паузе",
        "Qaysi papkaga o'rnatilsin? Ichida OflaynAI papkasi yaratiladi.", "Where should it be installed? An OflaynAI folder will be created inside.", "Куда установить? Внутри будет создана папка OflaynAI.",
        "Qayta yoqilmoqda", "Restarting", "Перезапуск",
        "Qayta yoqish", "Restart", "Перезапуск",
        "RAM:  ", "RAM:  ", "ОЗУ:  ",
        "Sababini \"Server jurnali\"dan ko'ring", "See \"Server log\" for the reason", "Причину смотрите в «Журнале сервера»",
        "Sahifa ochilmadi.", "Could not open the page.", "Не удалось открыть страницу.",
        "Saqlash", "Save", "Сохранить",
        "Server 90 soniyada tayyor bo'lmadi. \"Server jurnali\"ni oching.", "The server was not ready within 90 seconds. Open \"Server log\".", "Сервер не был готов за 90 секунд. Откройте «Журнал сервера».",
        "Server faylni bermadi ({0}): {1}", "The server refused the file ({0}): {1}", "Сервер не отдал файл ({0}): {1}",
        "Server jurnali", "Server log", "Журнал сервера",
        "Server ko'tarilmoqda", "The server is starting up", "Сервер запускается",
        "Server o'rnatilmoqda", "Installing the server", "Установка сервера",
        "Server to'xtamadi. Kompyuterni qayta yoqib ko'ring.", "The server did not stop. Try restarting the computer.", "Сервер не остановился. Попробуйте перезагрузить компьютер.",
        "Server va modelni shu kompyuterga yuklaydi va ulaydi", "Downloads the server and the model to this computer and connects them", "Скачивает сервер и модель на этот компьютер и подключает их",
        "Server yonmayapti", "The server will not start", "Сервер не запускается",
        "Sifati biroz pastroq, xotira kamroq kerak", "Slightly lower quality, needs less memory", "Качество немного ниже, нужно меньше памяти",
        "Sozlama saqlanmadi.", "The settings were not saved.", "Настройки не сохранены.",
        "Strata bu kompyuterda yo'q. Rasmiy manbadan (GitHub, 105 MB) yuklanib, uning o'z o'rnatuvchisi ochiladi.\n\nStrata alohida dastur: modellarini o'zi yuklaydi va videokartani o'zi band qiladi. Shu sababli uni bu yerdagi model bilan bir vaqtda ishlatmang.\n\nYuklansinmi?", "Strata is not on this computer. It will be downloaded from the official source (GitHub, 105 MB) and its own installer will open.\n\nStrata is a separate program: it downloads its own models and takes over the graphics card. Do not use it at the same time as the model here.\n\nDownload it?", "Strata на этом компьютере нет. Она будет скачана из официального источника (GitHub, 105 МБ), после чего откроется её собственный установщик.\n\nStrata — отдельная программа: она сама скачивает модели и сама занимает видеокарту. Поэтому не используйте её одновременно со здешней моделью.\n\nСкачать?",
        "Strata dasturini ham o'rnatish (105 MB, alohida dastur)", "Also install Strata (105 MB, a separate program)", "Установить также Strata (105 МБ, отдельная программа)",
        "Strata o'rnatuvchisi buzilgan va o'chirildi. Qayta urinib ko'ring.", "The Strata installer was damaged and has been deleted. Try again.", "Установщик Strata повреждён и удалён. Попробуйте снова.",
        "Strata ochilmadi.", "Could not open Strata.", "Не удалось открыть Strata.",
        "Strata yuklanmoqda", "Downloading Strata", "Загрузка Strata",
        "Tanlash", "Browse", "Выбрать",
        "Tayyor", "Ready", "Готово",
        "Tekshirilmoqda", "Checking", "Проверка",
        "Tekshirilmoqda: ", "Verifying: ", "Проверка: ",
        "Tekshirilmoqda: Strata", "Verifying: Strata", "Проверка: Strata",
        "Til", "Language", "Язык",
        "To'xtatib turildi", "Paused", "Приостановлено",
        "To'xtatib turish", "Pause", "Приостановить",
        "To'xtatilgan", "Stopped", "Остановлена",
        "To'xtatilmoqda", "Stopping", "Остановка",
        "To'xtatish", "Stop", "Остановить",
        "Uxlash vaqti", "Sleep time", "Время засыпания",
        "Uxlayapti", "Sleeping", "Спит",
        "Videokarta", "Graphics card", "Видеокарта",
        "Videokarta xotirasi", "GPU memory", "Память видеокарты",
        "Videokarta:  ", "Graphics card:  ", "Видеокарта:  ",
        "Xotira bo'sh. \"Davom etish\"ni kutyapti", "Memory is free. Waiting for \"Resume\"", "Память свободна. Ждёт нажатия «Продолжить»",
        "Xotira bo'sh. Birinchi so'rovda o'zi uyg'onadi", "Memory is free. It wakes up on the first request", "Память свободна. Проснётся при первом запросе",
        "Xotira bo'sh. Soat {0} da o'zi yonadi", "Memory is free. Starts again at {0}", "Память свободна. Включится сама в {0}",
        "Xotira kam: juda sekin ishlashi mumkin", "Low memory: it may run very slowly", "Мало памяти: может работать очень медленно",
        "Yangi sozlama qo'llanmoqda", "Applying the new settings", "Применение новых настроек",
        "Yoqilmoqda", "Starting", "Запуск",
        "Yoqish", "Start", "Включить",
        "Yuklangan qismi saqlandi", "The downloaded part has been kept", "Скачанная часть сохранена",
        "Yuklanmoqda", "Loading", "Загрузка",
        "Yuklanmoqda: ", "Downloading: ", "Загрузка: ",
        "Yuklash to'xtatilsinmi? Yuklangan qismi saqlanadi, keyin davom ettirasiz.", "Stop the download? The downloaded part is kept and you can resume later.", "Остановить загрузку? Скачанная часть сохранится, позже можно продолжить.",
        "Yuklash yarim qolgan", "The download is unfinished", "Загрузка не завершена",
        "Yuklashni istalgan payt to'xtatib, keyin davom ettirsa bo'ladi", "You can pause the download at any time and resume later", "Загрузку можно остановить в любой момент и продолжить позже",
        "topilmadi (protsessorda ishlaydi)", "not found (will run on the CPU)", "не найдена (будет работать на процессоре)",
        "{0} daq", "{0} min", "{0} мин",
        "{0} soat {1} daq", "{0} h {1} min", "{0} ч {1} мин",
        "{0}'dagi akkauntlaringiz bilan ishlaydi", "Works with your accounts in {0}", "Работает с вашими аккаунтами в {0}",
        "{0}'ning toza oynasi ochiladi, akkauntlaringizga kirilmaydi", "A clean {0} window opens; your accounts are not touched", "Откроется чистое окно {0}, ваши аккаунты не затрагиваются",
        "{0}-port band", "Port {0} is in use", "Порт {0} занят",
        "{0}-portni boshqa dastur egallagan, masalan LM Studio. Uning serverini o'chiring.", "Port {0} is taken by another program, for example LM Studio. Turn off its server.", "Порт {0} занят другой программой, например LM Studio. Выключите её сервер.",
    };
}

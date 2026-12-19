using System.Collections.Generic;

namespace DiscordChatExporter.Gui.Localization;

public partial class LocalizationManager
{
    private static readonly IReadOnlyDictionary<string, string> RussianLocalization =
        new Dictionary<string, string>
        {
            // Dashboard
            [nameof(PullGuildsTooltip)] = "Загрузить доступные серверы и каналы (Enter)",
            [nameof(SettingsTooltip)] = "Настройки",
            [nameof(LastMessageSentTooltip)] = "Последнее сообщение:",
            [nameof(TokenPlaceholderText)] = "Токен",
            // Token instructions (personal account)
            [nameof(TokenPersonalHeader)] = "Как получить токен личного аккаунта:",
            [nameof(TokenPersonalTosWarning)] =
                "*  Автоматизация учётных записей технически нарушает Условия использования — **на свой страх и риск**!",
            [nameof(TokenPersonalInstructions)] = """
                1. Откройте Discord в веб-браузере и войдите в аккаунт
                2. Откройте любой сервер или канал личных сообщений
                3. Нажмите **Ctrl+Shift+I**, чтобы открыть инструменты разработчика
                4. Перейдите на вкладку **Network**
                5. Нажмите **Ctrl+R** для перезагрузки
                6. Переключайтесь между каналами, чтобы вызвать сетевые запросы
                7. Найдите запрос, начинающийся с **messages**
                8. Выберите вкладку **Headers** справа
                9. Прокрутите до раздела **Request Headers**
                10. Скопируйте значение заголовка **authorization**
                """,
            // Token instructions (bot)
            [nameof(TokenBotHeader)] = "Как получить токен бота:",
            [nameof(TokenBotInstructions)] = """
                Токен создаётся при создании бота. Если вы его потеряли, сгенерируйте новый:

                1. Откройте [портал разработчиков](https://discord.com/developers/applications) Discord
                2. Откройте настройки вашего приложения
                3. Перейдите в раздел **Bot** слева
                4. В разделе **Token** нажмите **Reset Token**
                5. Нажмите **Yes, do it!** и подтвердите
                *  Интеграции, использующие прежний токен, перестанут работать
                *  Для чтения сообщений у вашего бота должен быть включён **Message Content Intent**
                """,
            [nameof(TokenHelpText)] =
                "Если у вас есть вопросы или проблемы, обратитесь к [документации](https://github.com/Tyrrrz/DiscordChatExporter/tree/prime/.docs)",
            // Settings
            [nameof(SettingsTitle)] = "Настройки",
            [nameof(ThemeLabel)] = "Тема",
            [nameof(ThemeTooltip)] = "Предпочитаемая тема интерфейса",
            [nameof(LanguageLabel)] = "Язык",
            [nameof(LanguageTooltip)] = "Предпочитаемый язык интерфейса",
            [nameof(AutoUpdateLabel)] = "Автообновление",
            [nameof(AutoUpdateTooltip)] = "Выполнять автоматическое обновление при каждом запуске",
            [nameof(PersistTokenLabel)] = "Сохранять токен",
            [nameof(PersistTokenTooltip)] = """
                Сохранять последний использованный токен в файле между сеансами.
                **Внимание**: хотя токен хранится в зашифрованном виде, он может быть извлечён злоумышленником, имеющим доступ к вашей системе.
                """,
            [nameof(RateLimitPreferenceLabel)] = "Лимит запросов",
            [nameof(RateLimitPreferenceTooltip)] =
                "Соблюдать ли рекомендуемые лимиты запросов. Если отключено, будут соблюдаться только жёсткие лимиты (т. е. ответы 429).",
            [nameof(ShowThreadsLabel)] = "Показывать ветки",
            [nameof(ShowThreadsTooltip)] = "Какие типы веток показывать в списке каналов",
            [nameof(LocaleLabel)] = "Локаль",
            [nameof(LocaleTooltip)] = "Локаль для форматирования дат и чисел",
            [nameof(NormalizeToUtcLabel)] = "Приводить к UTC",
            [nameof(NormalizeToUtcTooltip)] = "Приводить все временные метки к UTC+0",
            [nameof(ParallelLimitLabel)] = "Лимит параллелизма",
            [nameof(ParallelLimitTooltip)] = "Сколько каналов может экспортироваться одновременно",
            // Export Setup
            [nameof(ChannelsSelectedText)] = "каналов выбрано",
            [nameof(OutputPathLabel)] = "Путь сохранения",
            [nameof(OutputPathTooltip)] = """
                Путь к выходному файлу или директории.

                Если указана директория, имена файлов будут сформированы автоматически на основе названий каналов и параметров экспорта.

                Пути к директориям должны заканчиваться слешем во избежание неоднозначности.

                Доступные шаблонные токены:
                **%g** — ID сервера
                **%G** — название сервера
                **%t** — ID категории
                **%T** — название категории
                **%c** — ID канала
                **%C** — название канала
                **%p** — позиция канала
                **%P** — позиция категории
                **%a** — дата «после»
                **%b** — дата «до»
                **%d** — текущая дата
                """,
            [nameof(FormatLabel)] = "Формат",
            [nameof(FormatTooltip)] = "Формат экспорта",
            [nameof(AfterDateLabel)] = "После (дата)",
            [nameof(AfterDateTooltip)] = "Включать только сообщения, отправленные после этой даты",
            [nameof(BeforeDateLabel)] = "До (дата)",
            [nameof(BeforeDateTooltip)] = "Включать только сообщения, отправленные до этой даты",
            [nameof(AfterTimeLabel)] = "После (время)",
            [nameof(AfterTimeTooltip)] =
                "Включать только сообщения, отправленные после этого времени",
            [nameof(BeforeTimeLabel)] = "До (время)",
            [nameof(BeforeTimeTooltip)] =
                "Включать только сообщения, отправленные до этого времени",
            [nameof(PartitionLimitLabel)] = "Разделять экспорт",
            [nameof(PartitionLimitTooltip)] =
                "Разделить вывод на части, каждая из которых ограничена указанным количеством сообщений (напр. '100') или размером файла (напр. '10mb')",
            [nameof(MessageFilterLabel)] = "Фильтр сообщений",
            [nameof(MessageFilterTooltip)] =
                "Включать только сообщения, соответствующие этому фильтру (напр. 'from:foo#1234' или 'has:image'). Подробности см. в документации.",
            [nameof(ReverseMessageOrderLabel)] = "Обратный порядок сообщений",
            [nameof(ReverseMessageOrderTooltip)] =
                "Экспортировать сообщения в обратном хронологическом порядке (сначала новые)",
            [nameof(FormatMarkdownLabel)] = "Форматировать markdown",
            [nameof(FormatMarkdownTooltip)] =
                "Обрабатывать markdown, упоминания и другие специальные токены",
            [nameof(DownloadAssetsLabel)] = "Загружать ресурсы",
            [nameof(DownloadAssetsTooltip)] =
                "Загружать ресурсы, на которые ссылается экспорт (аватары, вложения, встроенные изображения и т. д.)",
            [nameof(ReuseAssetsLabel)] = "Повторно использовать ресурсы",
            [nameof(ReuseAssetsTooltip)] =
                "Повторно использовать ранее загруженные ресурсы, чтобы избежать лишних запросов",
            [nameof(AssetsDirPathLabel)] = "Путь к директории ресурсов",
            [nameof(AssetsDirPathTooltip)] =
                "Загружать ресурсы в эту директорию. Если не указано, путь к директории ресурсов будет определён из пути сохранения.",
            [nameof(AdvancedOptionsTooltip)] = "Показать или скрыть расширенные параметры",
            [nameof(ExportButton)] = "ЭКСПОРТИРОВАТЬ",
            // Common buttons
            [nameof(CloseButton)] = "ЗАКРЫТЬ",
            [nameof(CancelButton)] = "ОТМЕНА",
            // Dialog messages
            [nameof(LearnMoreButton)] = "ПОДРОБНЕЕ",
            [nameof(UnstableBuildTitle)] = "Предупреждение о нестабильной сборке",
            [nameof(UnstableBuildMessage)] = """
                Вы используете сборку разработки {0}. Такие сборки не прошли тщательного тестирования и могут содержать ошибки.

                Автообновление отключено для сборок разработки.

                Нажмите ПОСМОТРЕТЬ РЕЛИЗЫ, чтобы скачать стабильный релиз.
                """,
            [nameof(SeeReleasesButton)] = "ПОСМОТРЕТЬ РЕЛИЗЫ",
            [nameof(UpdateDownloadingMessage)] = "Загрузка обновления {0} v{1}...",
            [nameof(UpdateReadyMessage)] = "Обновление загружено и будет установлено после выхода",
            [nameof(UpdateInstallNowButton)] = "УСТАНОВИТЬ СЕЙЧАС",
            [nameof(UpdateFailedMessage)] = "Не удалось обновить приложение",
            [nameof(ErrorPullingGuildsTitle)] = "Ошибка загрузки серверов",
            [nameof(ErrorPullingChannelsTitle)] = "Ошибка загрузки каналов",
            [nameof(ErrorExportingTitle)] = "Ошибка экспорта канала(-ов)",
            [nameof(SuccessfulExportMessage)] = "Успешно экспортировано каналов: {0}",
        };
}

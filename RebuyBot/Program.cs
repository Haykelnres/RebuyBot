using static Telegram.Bot.TelegramBotClient;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Requests;
using RebuyBot.RebuyDB;
using RebuyBot;



using var cts = new CancellationTokenSource();
var _botClient = new TelegramBotClient("", cancellationToken: cts.Token);//уникальный идентификатор бота
var _requests = new Request();
var _removeKeyboard = new ReplyKeyboardRemove();
var _replyKeyboard = new ReplyKeyboardMarkup(new[]
                                    {
                                        new KeyboardButton("Проверить баланс XP"),
                                    })
{ ResizeKeyboard = true, };

var _receiverOptions = new ReceiverOptions
{
    AllowedUpdates = new[] //типы получаемых Update
            {
                UpdateType.Message,
                UpdateType.CallbackQuery,
            },
};
_botClient.StartReceiving(UpdateHandler, ErrorHandler, _receiverOptions, cts.Token);

var me = await _botClient.GetMe();
Console.WriteLine($"{me.FirstName} запущен!");

await Task.Delay(-1);

Task ErrorHandler(ITelegramBotClient botClient, Exception error, CancellationToken cancellationToken)
{
    var ErrorMessage = error switch
    {
        ApiRequestException apiRequestException
            => $"Telegram API Error:\n[{apiRequestException.ErrorCode}]\n{apiRequestException.Message}",
        _ => error.ToString()
    };
    Console.WriteLine(ErrorMessage);
    return Task.CompletedTask;
}

async Task UpdateHandler(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
{
    try
    {
        switch (update.Type)
        {
            case UpdateType.Message:
                {
                    // эта переменная будет содержать в себе все связанное с сообщениями
                    var message = update.Message;
                    // From - это от кого пришло сообщение
                    var user = message.From;
                    // Выводим на экран логи
                    Console.WriteLine($"{user.FirstName} ({user.Id}) написал сообщение: {message.Text}");
                    // Chat - содержит всю информацию о чате
                    var chat = message.Chat;

                    switch (message.Type)
                    {
                        case MessageType.Contact:
                            {
                                if (!_requests.FindUser(chat.Id))
                                    _requests.CreateNewUser(message);
                                var removeKeyboard = new ReplyKeyboardRemove();
                                await botClient.SendMessage(chat.Id, "Успешно!", replyMarkup: removeKeyboard);

                                await botClient.SendMessage(chat.Id, $"Добро пожаловать, {message.Contact.FirstName}!", replyMarkup: _replyKeyboard);
                                return;
                            }
                        case MessageType.Text:
                            {
                                if (message.Text == "/start") //обращение к бд, с запросом id пользователя
                                {
                                    if (_requests.FindUser(chat.Id))
                                    {
                                        await botClient.SendMessage(chat.Id, "Вы уже авторизованы.", replyMarkup: _replyKeyboard);
                                        return;
                                    }
                                    var replyKeyboard = new ReplyKeyboardMarkup(new[]
                                    {
                                        KeyboardButton.WithRequestContact("Отправить контактные данные"),
                                    })
                                    { ResizeKeyboard = true, };//параметр чтобы кнопка была не как говно
                                    await botClient.SendMessage(chat.Id, "Для регистрации требуется отправить номер телефона.", replyMarkup: replyKeyboard);
                                    return;
                                }
                                if (message.Text == "Проверить баланс XP")
                                {
                                    if (_requests.FindUser(chat.Id) != true)
                                    {
                                        await botClient.SendMessage(chat.Id, "Пользователь не авторизован, введите /start.", replyMarkup: _removeKeyboard);
                                        return;
                                    }
                                    _requests.CheckUserBalance(chat.Id, out string strResult);//запрос к бд за балансом и датой истечения срока
                                    await botClient.SendMessage(
                                        chat.Id,
                                        $"{strResult}"
                                        );

                                    return;
                                }
                                await botClient.SendMessage(chat.Id, $"Неизвестная команда.");
                                return;
                            }
                        default:
                            {
                                await botClient.SendMessage(chat.Id, "Сообщение не распознано.");
                                return;
                            }
                    }
                }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("NEW_ERR=============================");
        Console.WriteLine(ex.ToString());
        var message = update.Message;
        var chat = message.Chat;
        await botClient.SendMessage(chat.Id, $"Ошибка сервера, попробуйте позже");
        return;
    }
}
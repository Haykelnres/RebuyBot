using RebuyBot.RebuyDB;
using RebuyBotAdmin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot.Requests;
using Telegram.Bot.Types;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace RebuyBot
{
    internal class Request
    {
        //получение данных о балансе клиента
        public void CheckUserBalance(long chatId, out string strResult)
        {
            using (var db = new RebuyContext())
            {
                var client = db.Clients.Where(x => x.TelegramIdentifier == chatId)
                                    .FirstOrDefault();
                client = CheckDecreaseDate(client);
                db.SaveChanges();
                strResult = FindClientXpString(client);
            }
        }
        //поиск клиента в системе
        public bool FindUser(long? chatId)
        {
            using (var db = new RebuyContext())
            {
                var res = db.Clients.Where(x => x.TelegramIdentifier == chatId)
                                    //.Where(x => x.PhoneNumber == contact.PhoneNumber)
                                    .Any();
                return res;
            }
        }

        //создание клиента в системе
        public void CreateNewUser(Message msg)
        {
            using (var db = new RebuyContext())
            {
                Client client = new Client
                {
                    FirstName = msg.Contact.FirstName,
                    SecondName = msg.Contact.LastName,
                    PhoneNumber = StandartizePhoneNumber(msg.Contact.PhoneNumber),
                    TelegramIdentifier = msg.Contact.UserId,
                    RegistrationDate = DateTime.Now,
                    XpDecreaseDate = DateTime.Now.AddMonths(1),
                    XpCount = 2000
                };
                db.Add(client);
                db.SaveChanges();
            }
        }

        public string StandartizePhoneNumber(string phoneNumber)
        {
            if (phoneNumber.Remove(1) == "8")
            {
                phoneNumber = "+7" + phoneNumber.Remove(0, 1);
            }
            if (phoneNumber.Remove(1) == "7")
            {
                phoneNumber = "+7" + phoneNumber.Remove(0, 1);
            }
            return phoneNumber;
        }

        private Client CheckDecreaseDate(Client client)// функция отсчитывания даты
        {
            var cDate = (DateTime)client.XpDecreaseDate;
            if (cDate.Date < DateTime.Now.Date)
            {
                var xpContainer = XPContainer.ExperienceValues;
                for (int i = xpContainer.Length - 1; i > -1; i--)
                {
                    if (client.XpCount > xpContainer[i] - 1)
                    {
                        if (i - 1 > 0)
                        {
                            client.XpCount = xpContainer[i - 1];
                            break;
                        }
                        client.XpCount = xpContainer[0];
                        break;
                    }
                    else
                    {
                        continue;
                    }
                }
                client.XpDecreaseDate = cDate.AddMonths(1);
                return CheckDecreaseDate(client);
            }
            return client;
        }

        public string FindClientXpString(Client client)
        {
            var xpContainer = XPContainer.ExperienceValues;
            var xpStringContainer = XPContainer.ExperienceStrings;
            for (int i = xpContainer.Length - 1; i > -1; i--)
            {
                if (client.XpCount >= xpContainer[i])
                {
                    StringBuilder strResult = new StringBuilder($"Ваш уровень - {xpStringContainer[i]}\n\n");
                    if (i + 1 > xpContainer.Length - 1)
                    {
                        return strResult.Append($"Вы достигли максимального уровня! (даже у основателей нет таких скидок). Продолжайте делать покупки чтобы сохранить свой уровень\n\n" +
                            $"У вас еще есть время до {((DateTime)(client.XpDecreaseDate)).ToString("dd.MM.yyyy")}").ToString();
                    }
                    int leftover = (int)xpContainer[i + 1] - (int)client.XpCount;
                    strResult.Append($"Вам осталось совершить покупки на сумму {leftover}₽ для уровня - {xpStringContainer[i + 1]}\n\n");
                    strResult.Append($"Успейте это сделать до {((DateTime)(client.XpDecreaseDate)).ToString("dd.MM.yyyy")}");
                    return strResult.ToString();
                }
            }
            return "ошибка вывода уровня";
        }
    }
}

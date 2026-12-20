using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace Auction           //создаю рабочую область
{
    public class Auction_lot                //Создан класс где прописана логика лота
    {
        public string name;                 //Название лота
        public decimal Price;                 //Цена лота

        public Bidder bidder1;                              //Даем лоту участников
        public Bidder bidder2;
        public Bidder bidder3;

        public void Auction_Started()                       //Начало Аукциона
        {
            Console.WriteLine($"--- Аукцион начался! {name}: начальная цена - {Price} ---");

            bidder1.Auction_Start();        //Вызываем метод о начале аукциона каждому участнику
            bidder2.Auction_Start();
            bidder3.Auction_Start();
        }
        public void Bidder_Stavka(Bidder bidder, decimal new_price)                 //Метод где прописана логика ставок участников
        {
            Console.WriteLine($"{bidder.name} Делает ставку {new_price}");

            if (new_price <= Price)                             //Если ставка меньше установленй цены она не принимается
            {
                Console.WriteLine($"Ставка не принята , сумма должна быть больше{Price}");
                return;
            }

            if (bidder1 != bidder)                              //Показываем участнику если ставку сделал он то он не ставит новую 
            {
                bidder1.Change_Price(bidder, new_price);                //Обновление цены
            }

            if (bidder2 != bidder)
            {
                bidder2.Change_Price(bidder, new_price);
            }

            if (bidder3 != bidder)
            {
                bidder3.Change_Price(bidder, new_price);
            }
        }

    }
    public class Bidder             //Создан класс где будут прописаны участники аукциона и их взаимодействие
    {
        public string name;                 //Имя учатника
        public string lot_name;                 //Название лота

        public Bidder() { } // Добавлен пустой конструктор

        public Bidder(string Name, string Lot_name)             //Создал коструктор
        {
            name = Name;
            lot_name = Lot_name;
        }

        public void Auction_Start()                      //Метод который объявляет начало аукциона (убрал неиспользуемый параметр lot)
        {
            Console.WriteLine($"Аукцион начался! \t {name} аукцион по лоту {lot_name}");
        }

        public void Change_Price(Bidder bidder, decimal new_price)                //Метод который показывает изменение цены лота
        {
            if (bidder.name == name)
            {
                return;
            }
            Console.WriteLine($"Новая ставка! На {lot_name} от {bidder.name} , \t {new_price}");
        }
    }
    class Main_Program              //Создаем основную программу
    {
        void Main()                             //Метод где будет выполнятся программа         
        {
            Auction_lot lot = new Auction_lot();               //Создаем новый лот
            lot.name = "Крутая картина";
            lot.Price = 1000;

            Bidder ivan = new Bidder();                         //Создаем участников
            ivan.name = "Иван";
            ivan.lot_name = lot.name;

            Bidder petr = new Bidder();
            petr.name = "Петр";
            petr.lot_name = lot.name;

            Bidder anna = new Bidder();
            anna.name = "Анна";
            anna.lot_name = lot.name;

            lot.bidder1 = ivan;                             //// Регистрируем участников для рассылки уведомлений
            lot.bidder2 = petr;
            lot.bidder3 = anna;

            Console.WriteLine("Участник " + ivan.name + " подписался на лот.");
            Console.WriteLine("Участник " + petr.name + " подписался на лот.");
            Console.WriteLine("Участник " + anna.name + " подписался на лот.");

            lot.Auction_Started();                                  //Вызываем метод о начале аукциона

            lot.Bidder_Stavka(ivan, 1200.00m);                              //Участники стаят ставку 
            lot.Bidder_Stavka(petr, 1300.00m);
            lot.Bidder_Stavka(anna, 1500.00m);

            Console.ReadLine();
        }
    }
}
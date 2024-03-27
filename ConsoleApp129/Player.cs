using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс используется для хранения сохранённых переменных и дальнейшей загрузки их в программу
    /// </summary>
    [Serializable]
    public class SavesObject //класс хранящий сохраненные переменные
    {
        public int S_Player_HP { get; set; } //значение здоровья игрока
        public int S_Enemy_HP { get; set; } //значение здоровья врага
        public int S_Enemy_Armor { get; set; } //значение брони врага
        public int S_Player_Armor { get; set; } //значение брони врага
        public int S_Coins { get; set; } //значение монет игрока
    }
    /// <summary>
    /// Класс используется для хранения параметров объектов инвентаря
    /// </summary>
    class InventoryObjects //Класс для списка объектов инвентаря
    {
        public string Name { get; set; } //название предмета
        public int Recover { get; set; } //на сколько лечит хп
        public int Count { get; set; } //количество
        public int Cost { get; set; } //стоимость
        /// <summary>
        /// вывод основной информации
        /// </summary>
        /// <returns>имя и количество предмета</returns>
        public string Inventory_Object() //метод вывода основной информации
        {
            return $"{Name}: {Count}";
        }
    }
    /// <summary>
    /// Класс инициализирует параметры игрока и отвечает за основной геймплей
    /// </summary>
    internal class Player //класс игрока
    {
        Random rand = new Random();
        static int Player_HP = 5; //здоровье игрока 
        int Enemy_HP = 0; //здоровье врага
        int Enemy_Armor = 0; //броня врага
        int Player_Armor = 7; //броня игрока
        int Coins = 3; //деньги игрока
        List<InventoryObjects> Inventory = new List<InventoryObjects>() { new InventoryObjects() { Name = "BlueHealthPotion", Recover = 10, Count = 1, Cost = 3 },
        new InventoryObjects() { Name = "RedHealthPotion", Recover = 15, Count = 1, Cost = 5}, new InventoryObjects { Name = "ArmorPotion", Recover = 2, Count = 2, Cost = 2 } };
        /// <summary>
        /// запускает меню боя с врагом
        /// </summary>
        public void PlayerMenu() //меню сражения с врагами
        {
            Enemy_Armor = rand.Next(7, 21); //случайно выставляем данные для врага
            Enemy_HP = rand.Next(1, 10);
            int CheckMenu = 1; //переменная выбора в меню
            while (Enemy_HP > 0) //условия что пока все живы игра продолжается
            {
                if (Player_HP >= 1)
                {
                    Console.Clear();
                    Console.SetCursorPosition(0, 0);
                    Console.Write($"Здоровье игрока: {Player_HP}, Здоровье врага {Enemy_HP}");
                    ConsoleKey key3;
                    MenuRender(CheckMenu); // отрисовка меню
                    switch (key3 = Console.ReadKey().Key)
                    {
                        case ConsoleKey.LeftArrow:
                            CheckMenu -= 1;
                            break;
                        case ConsoleKey.RightArrow:
                            CheckMenu += 1;
                            break;
                        case ConsoleKey.Enter:
                            switch (CheckMenu)
                            {
                                case 1:
                                    Battle(); //запуск битвы
                                    break;
                                case 2:
                                    Peacful(); //запуск пощады
                                    break;
                                case 3:
                                    Console.Clear(); //запуск выхода из боя
                                    return;
                            }
                            break;
                        case ConsoleKey.Tab:
                            Player_Inventory();
                            break;
                    }
                    if (CheckMenu > 3)
                    {
                        CheckMenu -= 1;
                    }
                    else if (CheckMenu < 1)
                    {
                        CheckMenu += 1;
                    }
                }
                else
                {
                    Player_Die(); //смерть игрока
                }
            }
        }
        /// <summary>
        /// Отрисовывает интерфейс главного меню
        /// </summary>
        /// <param name="CheckMenu">хранит выбранный пользователем вариант</param>
        void MenuRender(int CheckMenu) //отрисовка меню
        {
            string filePath = "Attack.txt";
            switch (CheckMenu)
            {
                case 1:
                    filePath = "Attack.txt";
                    break;
                case 2:
                    filePath = "Peac.txt";
                    break;
                case 3:
                    filePath = "Away.txt";
                    break;
            }
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }
        /// <summary>
        /// отвечает за вывод изображения инвентаря и использование предметов пользователем
        /// </summary>
        public void Player_Inventory() //вызов инвентаря пользователя
        {
            int choose = 0;
            Console.Clear();
            string filePath = "Inventory.txt"; //Вывод изображения инвентаря
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
            Console.SetCursorPosition(0,23);
            Console.WriteLine($"У вас: Здоровье {Player_HP}, броня {Player_Armor}, деньги: {Coins}\n"); //Вывод информации об игроке
            for (int i = 0; i < Inventory.Count(); i++) //вывод предметов инвентаря
            {
                if (Inventory[i].Count > 0)
                {
                    Console.WriteLine($"{i + 1}.{Inventory.ElementAt(i).Name}. У вас {Inventory[i].Count}");
                }
            }
            Console.WriteLine($"{Inventory.Count + 1}.Выход\n");
            Console.Write("Выберете предмет для использования: ");
            choose = int.Parse(Console.ReadLine());
            if (choose != Inventory.Count + 1) //выбор предмета для использования
            {
                if (Inventory.ElementAt(choose - 1).Name != "ArmorPotion")
                {
                    Player_HP += Inventory.ElementAt(choose - 1).Recover; //увеличение характеристики
                    Inventory.ElementAt(choose - 1).Count -= 1; //удаление из инввентаря
                    Console.WriteLine($"Вы выпили зелье здоровья. Здоровье увеличено на {Inventory.ElementAt(choose - 1).Recover}"); //информация для игрока
                }
                else if (Inventory.ElementAt(choose - 1).Name == "ArmorPotion")
                {
                    Player_Armor += Inventory.ElementAt(choose - 1).Recover;
                    Inventory.ElementAt(choose - 1).Count -= 1;
                    Console.WriteLine($"Вы выпили зелье брони. Класс брони увеличен на {Inventory.ElementAt(choose - 1).Recover}");
                }
            }           
            Console.Write("Нажмите для продолжения...");
            Console.ReadKey();
            Console.Clear();
        }
        /// <summary>
        /// метод магазина торговца. Отвечает за торговлю предметами
        /// </summary>
        public void Trader_Menu() //метод торговли персонажа
        {
            while (true)
            {
                Console.Clear();
                string filePath = "Trader.txt"; //Вывод изображения инвентаря
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        Console.WriteLine(line);
                    }
                }
                Console.SetCursorPosition(0, 23);
                Console.Write($"У вас {Coins} монет."); //отображение монет
                Console.SetCursorPosition(0, 24);
                for (int i = 0; i < Inventory.Count(); i++) //вывод всех предметов возможных для покупки
                {
                    Console.WriteLine($"{i + 1}.{Inventory.ElementAt(i).Name}. Восстановление: {Inventory.ElementAt(i).Recover}. Стоимость: {Inventory.ElementAt(i).Cost}.");
                }
                Console.WriteLine($"{Inventory.Count + 1}.Выход");
                Console.Write("Выберете предмет для покупки: ");
                int choose = int.Parse(Console.ReadLine());
                if (choose != Inventory.Count + 1) //выбор предмета для покупки
                {
                    if (Inventory.ElementAt(choose - 1).Cost <= Coins) //проверка хватает ли денег
                    {
                        Inventory.ElementAt(choose - 1).Count += 1; //добавление в инвентарь
                        Coins -= Inventory.ElementAt(choose - 1).Cost; //вычитание стоимости предмета
                        Console.Write($"Предмет {Inventory.ElementAt(choose - 1).Name} добавлен в инвентарь.");
                    }
                    else
                    {
                        Console.Write("Недостаточно средств."); //информация о недостатке монет
                    }
                }
                else
                {
                    return;
                }
                Console.Write(" Нажмите для продолжения...");
                Console.ReadKey();
                Console.Clear(); 
            }
        }
        /// <summary>
        /// метод стандартной атаки игрока и ответной атаки врага
        /// </summary>
        void Battle()
        {
            int D20 = rand.Next(1,21); //бросок кубиков для проверки
            int D6 = rand.Next(1, 7);
            Console.WriteLine($"Класс брони врага: {Enemy_Armor}, вы рвётесь в бой и выбрасываете: {D20}\nНажимайте для продолжения");
            if (D20 >= Enemy_Armor) //пробивает ли игрок броню
            {
                Enemy_HP -= D6;
                Console.WriteLine($"Вы пробиваете броню врага и наносите ему {D6} урона, у него {Enemy_HP} здоровья.");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Броня не пробита(");
                Console.ReadKey();
            }
            if (Enemy_HP > 0) //ход противника
            {
                D20 = rand.Next(1, 21);
                D6 = rand.Next(1, 5);
                if (D20 >= Player_Armor)
                {
                    Player_HP -= D6;
                    Console.WriteLine($"Олег Жопомордов нападает на вас и срёт с уроном {D6}. У вас {Player_HP} здоровья.");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("Олег не попадает по вам и срёт на себя");
                    Console.ReadKey();
                }
            }
            else
            {
                Console.WriteLine("Вы победили врага и получаете + 2 хп и + 3 монетки");
                Coins += 3; //добавление монет за победу над врагом
                Console.ReadKey();
                Player_HP += 2;
            }
            Console.Clear();
        }
        /// <summary>
        /// метод пощады врага. При успешном броске кубика засчитывает победу игроку, но с условием потери очков здоровья в случае использования
        /// </summary>
        void Peacful()
        {
            int EnemyCube = rand.Next(1, 21); //кубики проверки
            int PlayerCube_First = rand.Next(1, 21);
            int PlayerCube_Second = rand.Next(1, 21);
            Console.WriteLine("Проверка на успех: " + EnemyCube);
            Console.WriteLine("1.Бросить кубик\n2.Использовать бонус(2 кубика и - 1хп)\n3.Уйти");
            int choose = int.Parse(Console.ReadLine());
            switch (choose)
            {
                case 1:
                    Console.WriteLine($"Вы выбросили {PlayerCube_First}");
                    if (PlayerCube_First > EnemyCube) //проверка на побег
                    {
                        Console.WriteLine("Вы успешно сбежали!(засцал). Нажмите для продолжения");
                        Console.ReadKey();
                        Console.Clear();
                        Enemy_HP = 0;
                        break;
                    }
                    else
                    {
                        Player_HP -= 1;
                        Console.WriteLine("Ха, неудача(((. Нажмите для продолжения");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    }
                case 2: //проверка на побег с увеличенным шансом
                    Console.WriteLine($"Вы выбросили {PlayerCube_First} и {PlayerCube_Second}");
                    Player_HP -= 1;
                    Console.WriteLine($"Вам выпали числа {PlayerCube_First} + {PlayerCube_Second}. Ваш шанс: {PlayerCube_First + PlayerCube_Second}");
                    if (PlayerCube_First + PlayerCube_Second > EnemyCube)
                    {
                        Console.WriteLine("Вы успешно пощадили Врага и получили + 1 монету");
                        Coins += 1; //добавление монет за побег
                        Console.WriteLine("Нажмите для продолжения...");
                        Console.ReadKey();
                        Enemy_HP = 0;
                        Console.Clear();
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Неудача (поплачь). Нажмите любую кнопку...");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    }
                case 3: //побег без последствий
                    Enemy_HP = 0;
                    if (Player_HP != 1)
                    {
                        Player_HP -= 1;
                    }
                    Console.WriteLine($"Затаившись в кустах вы подождали пока враг уйдет но из за этого не успели в туалет. - 1 хп, но нашли монетку + 1\nЗдоровье игрока {Player_HP}\nДля продолжения нажмите кнопку");
                    Coins += 1; //добавление монет за трусость
                    Console.ReadKey();
                    Console.Clear();
                    break;
            }
        }
        /// <summary>
        /// запускается в случае смерти игрока и заканчивает игру
        /// </summary>
        void Player_Die() //метод смерти игрока
        {
            Console.Clear();
            Process.Start(new ProcessStartInfo(@"Die.jpg") { UseShellExecute = true });
            Environment.Exit(0);
        }
        /// <summary>
        /// сохраняет значения переменных, данных об игроке в отдельный файл сохранения
        /// </summary>
        /// <returns>возращает объект класса с сохранёнными данными</returns>
        public static SavesObject SaveObjects() //метод сохранения переменных
        {
            Player player = new Player();
            SavesObject Objects = new SavesObject(); //сохранение переменных в объект класса 
            Objects.S_Player_HP = Player_HP;
            Objects.S_Enemy_HP = player. Enemy_HP;
            Objects.S_Player_Armor = player.Player_Armor;
            Objects.S_Enemy_Armor = player.Enemy_Armor;
            Objects.S_Coins = player.Coins;
            return Objects; //возвращает объект класса
        }
        /// <summary>
        /// загружает данные и игрока и переменные сохранённые из файла в программу
        /// </summary>
        /// <param name="NewObjects">объект класса с сохранёнными данными</param>
        public static void LoadObjects(SavesObject NewObjects) //метод загрузки объектов из файла
        {
            Player player = new Player();
            Player_HP = NewObjects.S_Player_HP;
            player.Enemy_HP = NewObjects.S_Enemy_HP;
            player.Player_Armor = NewObjects.S_Player_Armor;
            player.Enemy_Armor = NewObjects.S_Enemy_Armor;
            player.Coins = NewObjects.S_Coins;
        }
    }
}

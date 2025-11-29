namespace Lab4
{
    class BankCard
    {
        public string FinKod { get; set; }
        private string _cardNumber;

        public string CardNumber
        {
            get { return _cardNumber; }
            set
            {
                if (value.Length == 16)
                {
                    _cardNumber = value;
                }
                else
                {
                    throw new Exception("Card number must be 16 digits.");
                }
            }
        }

        private DateTime _expirationDate;

        public DateTime ExpirationDate
        {
            get { return _expirationDate; }
            set
            {
                if (value > DateTime.Now)
                {
                    _expirationDate = value;
                }
                else
                {
                    throw new Exception("Expiration date cannot be in the past.");
                }
            }
        }
        private string _cvv;
        public string CVV
        {
            get { return _cvv; }
            set
            {
                if (value.Length == 3)
                {
                    _cvv = value;
                }
                else
                {
                    throw new Exception("CVV must be 3 digits.");
                }
            }
        }
        public decimal Balance { get; set; } = 0;
    }
    class Bank
    {
        public void AddBankCard()
        {
            BankCard card = new BankCard();
            Console.Write("FinKod daxil edin: ");
            string f = Console.ReadLine();
            card.FinKod = f;
            Console.Write("Kart nömrəsini daxil edin (16 rəqəm): ");
            string cn = Console.ReadLine();
            card.CardNumber = cn;
            Console.Write("Son istifadə tarixi (YYYY-MM-DD): ");
            DateTime ed = DateTime.Parse(Console.ReadLine());
            card.ExpirationDate = ed;
            Console.Write("CVV kodunu daxil edin (3 rəqəm): ");
            string cvv = Console.ReadLine();
            card.CVV = cvv;
            cards[count] = card;
            count++;
            Console.WriteLine("Bank kartı uğurla əlavə olundu!");
        }
        public void EditBankCard()
        {
            BankCard card = new BankCard();
            Console.Write("Düzəliş etmək istədiyiniz kartın nömrəsini daxil edin: ");
            string cardNumber = Console.ReadLine();
            Console.Write("Düzəliş etmək istədiyiniz sahəni seçin (Son istifadə tarixi, CVV): ");
            string field = Console.ReadLine();
            for (int i = 0; i < count; i++)
            {
                if (cards[i].CardNumber == cardNumber)
                {
                    if (field.ToLower() == "son istifadə tarixi")
                    {
                        Console.Write("Yeni son istifadə tarixini daxil edin (YYYY-MM-DD): ");
                        DateTime newExpirationDate = DateTime.Parse(Console.ReadLine());
                        cards[i].ExpirationDate = newExpirationDate;
                    }
                    else if (field.ToLower() == "cvv")
                    {
                        Console.Write("Yeni CVV kodunu daxil edin (3 rəqəm): ");
                        string newCvv = Console.ReadLine();
                        cards[i].CVV = newCvv;
                    }
                    else
                    {
                        Console.WriteLine("Yanlış sahə seçimi.");
                    }
                    Console.WriteLine("Bank kartı məlumatları uğurla yeniləndi!");
                    return;
                }
            }
        }
        public void ShowAllBankCards()
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"FinKod: {cards[i].FinKod}, Kart Nömrəsi: {cards[i].CardNumber}, Son İstifadə Tarixi: {cards[i].ExpirationDate.ToShortDateString()}, CVV: {cards[i].CVV}, Balans: {cards[i].Balance}");
            }
        }
        public void ShowBankCardsByFinKod()
        {
            Console.Write("Vətəndaşın FinKodunu daxil edin: ");
            string finKod = Console.ReadLine();
            for (int i = 0; i < count; i++)
            {
                if (cards[i].FinKod == finKod)
                {
                    Console.WriteLine($"FinKod: {cards[i].FinKod}, Kart Nömrəsi: {cards[i].CardNumber}, Son İstifadə Tarixi: {cards[i].ExpirationDate.ToShortDateString()}, CVV: {cards[i].CVV}, Balans: {cards[i].Balance}");
                }
            }
        }
        BankCard[] cards = new BankCard[200];
        int count = 0;
        public void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("1. Finkod ilə bank kartı əlavə et: ");
                Console.WriteLine("2. Bank kartında düzəliş et: ");
                Console.WriteLine("3. Bütün vətəndaşların bank kartlarını göstər: ");
                Console.WriteLine("4. Vətəndaş finkoduna əsasən kartları göstər: ");
                Console.WriteLine("5. Çıxış");
                Console.WriteLine("Select option: ");
                int k = int.Parse(Console.ReadLine());
                if (k == 1)
                {
                    AddBankCard();
                }
                else if (k == 2)
                {
                    EditBankCard();
                }
                else if (k == 3)
                {
                    ShowAllBankCards();
                }
                else if (k == 4)
                {
                    ShowBankCardsByFinKod();
                }
                else if (k == 5)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option");
                    break;
                }
            }
        }
    }
    class User
    {
        private string _finkod;
        public string FinKod
        {
            get
            {
                return _finkod;
            }
            set
            {
                if (value.Length == 8)
                {
                    _finkod = value;
                }
                else
                {
                    throw new Exception("FinKod must be 8 letters or numbers.");
                }

            }
        }
        private string _name;
        public string Name
        {
            get { return _name; }
            set
            {
                if (value.Length >= 3 && value.Length <= 25)
                {
                    _name = value;
                }
                else
                {
                    throw new Exception("Name must be at least 3,maximum 25 characters");
                }
            }
        }
        private string _surname;
        public string Surname
        {
            get { return _surname; }
            set
            {
                if (value.Length >= 3 && value.Length <= 25)
                {
                    _surname = value;
                }
                else
                {
                    throw new Exception("Surname must be at least 3, maximum 25 characters");
                }
            }
        }
        private DateTime _birthDate;

        public DateTime BirthDate
        {
            get { return _birthDate; }
            set
            {
                int age = DateTime.Now.Year - value.Year;
                if (value.Date > DateTime.Now.AddYears(-age))
                {
                    age--;
                }

                if (age >= 18)
                {
                    _birthDate = value;
                }
                else
                {
                    throw new Exception("Citizen must be at least 18 years old.");
                }
            }
        }
    }

    class Dovlet
    {
        User[] users = new User[200];
        int userCount = 0;
        public void AddCitizen()
        {
            User u = new User();

            Console.Write("FinKod daxil edin: ");
            string f = Console.ReadLine();

            u.FinKod = f;

            Console.Write("Ad daxil edin: ");
            u.Name = Console.ReadLine();

            Console.Write("Soyad daxil edin: ");
            u.Surname = Console.ReadLine();

            Console.Write("Doğum tarixi (YYYY-MM-DD): ");
            DateTime dt = DateTime.Parse(Console.ReadLine());
            u.BirthDate = dt;

            users[userCount] = u;
            userCount++;

            Console.WriteLine("Vətəndaş uğurla əlavə olundu!");
        }

        public void EditCitizen()
        {
            User user = new User();
            Console.Write("Düzəliş etmək istədiyiniz vətəndaşın FinKodunu daxil edin: ");
            string finKod = Console.ReadLine();
            Console.Write("Düzəliş etmək istədiyiniz sahəni seçin (Ad, Soyad, Doğum Tarixi): ");
            string field = Console.ReadLine();
            for (int i = 0; i < userCount; i++)
            {
                if (users[i].FinKod == finKod)
                {
                    if (field.ToLower() == "ad")
                    {
                        Console.Write("Yeni adı daxil edin: ");
                        users[i].Name = Console.ReadLine();
                    }
                    else if (field.ToLower() == "soyad")
                    {
                        Console.Write("Yeni soyadı daxil edin: ");
                        users[i].Surname = Console.ReadLine();
                    }
                    else if (field.ToLower() == "doğum tarixi")
                    {
                        Console.Write("Yeni doğum tarixini daxil edin (YYYY-MM-DD): ");
                        DateTime newBirthDate = DateTime.Parse(Console.ReadLine());
                        users[i].BirthDate = newBirthDate;
                    }
                    else
                    {
                        Console.WriteLine("Yanlış sahə seçimi.");
                    }
                    Console.WriteLine("Vətəndaş məlumatları uğurla yeniləndi!");
                    return;
                }
            }
        }
        public void ShowCitizens()
        {
            for (int i = 0; i < userCount; i++)
            {
                Console.WriteLine($"FinKod: {users[i].FinKod}, Ad: {users[i].Name}, Soyad: {users[i].Surname}, Doğum Tarixi: {users[i].BirthDate.ToShortDateString()}");
            }
        }
        public void ShowCitizenByFinKod()
        {
            Console.Write("Vətəndaşın FinKodunu daxil edin: ");
            string finKod = Console.ReadLine();
            for (int i = 0; i < userCount; i++)
            {
                if (users[i].FinKod == finKod)
                {
                    Console.WriteLine($"FinKod: {users[i].FinKod}, Ad: {users[i].Name}, Soyad: {users[i].Surname}, Doğum Tarixi: {users[i].BirthDate.ToShortDateString()}");
                    return;
                }
            }
            Console.WriteLine("Belə bir vətəndaş tapılmadı.");
        }
        public void DeleteCitizen()
        {
            Console.Write("Silmək istədiyiniz vətəndaşın FinKodunu daxil edin: ");
            string finKod = Console.ReadLine();
            for (int i = 0; i < userCount; i++)
            {
                if (users[i].FinKod == finKod)
                {
                    for (int j = i; j < userCount - 1; j++)
                    {
                        users[j] = users[j + 1];
                    }
                    users[userCount - 1] = null;
                    userCount--;
                    Console.WriteLine("Vətəndaş uğurla silindi!");
                    return;
                }
            }
            Console.WriteLine("Belə bir vətəndaş tapılmadı.");
        }
        public void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("1. Vətəndaş əlavə et: ");
                Console.WriteLine("2. Vətəndaşa düzəliş et: ");
                Console.WriteLine("3. Vətəndaşları göstər: ");
                Console.WriteLine("4. Finkoduna gorə vətəndaşı göstər: ");
                Console.WriteLine("5. Vətəndaşı sil: ");
                Console.WriteLine("6. Çıxış");
                Console.WriteLine("Select option: ");
                int k = int.Parse(Console.ReadLine());
                if (k == 1)
                {
                    AddCitizen();
                }
                else if (k == 2)
                {
                    EditCitizen();
                }
                else if (k == 3)
                {
                    ShowCitizens();
                }
                else if (k == 4)
                {
                    ShowCitizenByFinKod();
                }
                else if (k == 5)
                {
                    DeleteCitizen();
                }
                else if (k == 6)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option");
                    break;
                }
            }
        }
    }
}
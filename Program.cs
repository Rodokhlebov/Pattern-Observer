ChannelYoutube Rodohklebov = new ChannelYoutube("Rodokhlebov");

Subscriber Alex_2435 = new Subscriber("Алексей 2435", Rodohklebov);
Alex_2435.ClickBell();

Subscriber Dmitry_999 = new Subscriber("Дмитрий 999", Rodohklebov);

Subscriber Gordon_232 = new Subscriber("Гордон 232", Rodohklebov);
Gordon_232.ClickBell();

Rodohklebov.CreateVideo("Как программировать на C# | Часть 1");

interface IChannelNotify
{
    void AddNotification(ISubscriber sub);
    void RemoveNotification(ISubscriber sub);
    void NotifySubscribers();
}

class ChannelYoutube : IChannelNotify
{
    List<ISubscriber> subscribers;
    public string Name { get; set; }
    public List<string> VideoNames { get; set; }

    // Вот тут данные которую используют подписчики

    public ChannelYoutube(string name)
    {
        subscribers = new List<ISubscriber>();
        Name = name;
        VideoNames = new List<string>();
    }

    public void AddNotification(ISubscriber sub)
    {
        subscribers.Add(sub);
    }

    public void RemoveNotification(ISubscriber sub)
    {
        subscribers.Remove(sub);
    }

    public void CreateVideo(string videoName)
    {
        VideoNames.Add(videoName);
        Console.WriteLine($"Ролик \"{videoName}\" выложен на канал!");
        Console.WriteLine();
        NotifySubscribers();
    }

    // Метод который вызывет метод для обновления каких то данных у подписчика

    public void NotifySubscribers()
    {
        foreach (ISubscriber subscriber in subscribers)
        {
            subscriber.GetMessage();
        }
    }
}

interface ISubscriber
{
    void GetMessage();
}

class Subscriber : ISubscriber
{
    private ChannelYoutube _youtube;
    private bool _isBell = false;
    public string Name { get; set; }

    // Обновлямое поле

    public Subscriber(string name, ChannelYoutube youtube)
    {
        Name = name;
        _youtube = youtube;
    }
    
    // Метод который будет обновлять обновляемое поле

    public void ClickBell()
    {
        _isBell = !_isBell;

        if (_isBell)
            _youtube.AddNotification(this);
        else
            _youtube.RemoveNotification(this);
    }

    public void GetMessage()
    {
        Console.WriteLine($"На вашем аккаунте \"{Name}\" новое уведомление!");
        Console.WriteLine($"Новый ролик на канале \"{_youtube.Name}\".");
        Console.WriteLine($"Название ролика \"{_youtube.VideoNames.Last()}\"");
        Console.WriteLine();
    }
}

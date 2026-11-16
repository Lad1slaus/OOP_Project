using System;

class TV
{
    private string brand;
    private int channel;
    private int volume;

    public static int TVCount = 0;

    public TV(string brand)
    {
        this.brand = brand;
        this.channel = 1;
        this.volume = 50;
        TVCount++;
    }

    public string Brand
    {
        get { return brand; }
    }

    public int Channel
    {
        get { return channel; }
        set { channel = value; }
    }

    public int Volume
    {
        get { return volume; }
        set
        {
            if (value < 0) volume = 0;
            else if (value > 100) volume = 100;
            else volume = value;
        }
    }

 
    public void ChangeChannel(int newChannel)
    {
        Channel = newChannel;
        Console.WriteLine($"[{brand}] Канал переключен на {Channel}");
    }

    public void VolumeUp()
    {
        Volume = volume + 1;
        Console.WriteLine($"[{brand}] Громкость увеличена до {Volume}");
    }

    public void VolumeDown()
    {
        Volume = volume - 1;
        Console.WriteLine($"[{brand}] Громкость уменьшена до {Volume}");
    }
}

class Program
{
    static void Main()
    {
        TV tv1 = new TV("Samsung");
        TV tv2 = new TV("LG");

        Console.WriteLine($"Создан {tv1.Brand}: канал {tv1.Channel}, громкость {tv1.Volume}");
        Console.WriteLine($"Создан {tv2.Brand}: канал {tv2.Channel}, громкость {tv2.Volume}");
        Console.WriteLine();

        tv1.ChangeChannel(5);
        tv1.VolumeUp();
        tv1.VolumeUp();
        tv1.VolumeDown();

        tv1.Volume = 150;
        Console.WriteLine($"Громкость после установки 150: {tv1.Volume}");

        tv1.Volume = -10;
        Console.WriteLine($"Громкость после установки -10: {tv1.Volume}");

        Console.WriteLine();
        Console.WriteLine($"Всего создано телевизоров: {TV.TVCount}");
    }
}
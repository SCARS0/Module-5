//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Threading;

//public sealed class ConfigurationManager
//{
    
//    private static readonly Lazy<ConfigurationManager> instance =
//        new Lazy<ConfigurationManager>(() => new ConfigurationManager());

//    private Dictionary<string, string> settings;

    
//    private ConfigurationManager()
//    {
//        settings = new Dictionary<string, string>();
//        Console.WriteLine("ConfigurationManager created");
//    }

    
//    public static ConfigurationManager GetInstance()
//    {
//        return instance.Value;
//    }

   
//    public void SetSetting(string key, string value)
//    {
//        settings[key] = value;
//    }

//    public string GetSetting(string key)
//    {
//        if (!settings.ContainsKey(key))
//            throw new Exception($"Setting '{key}' not found");

//        return settings[key];
//    }

//    public void RemoveSetting(string key)
//    {
//        if (!settings.Remove(key))
//            throw new Exception($"Cannot remove '{key}'");
//    }

    

//    public void SaveToFile(string path)
//    {
//        using (StreamWriter writer = new StreamWriter(path))
//        {
//            foreach (var pair in settings)
//            {
//                writer.WriteLine($"{pair.Key}={pair.Value}");
//            }
//        }
//    }

    

//    public void LoadFromFile(string path)
//    {
//        if (!File.Exists(path))
//            throw new FileNotFoundException("Config file not found");

//        settings.Clear();

//        foreach (var line in File.ReadAllLines(path))
//        {
//            var parts = line.Split('=');
//            if (parts.Length == 2)
//            {
//                settings[parts[0]] = parts[1];
//            }
//        }
//    }

//    public void LoadFromDatabase()
//    {
//        Console.WriteLine("Loading settings from database...");

//        settings["DB_HOST"] = "localhost";
//        settings["DB_USER"] = "admin";
//        settings["DB_TIMEOUT"] = "30";
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Thread t1 = new Thread(UseConfig);
//        Thread t2 = new Thread(UseConfig);
//        Thread t3 = new Thread(UseConfig);

//        t1.Start();
//        t2.Start();
//        t3.Start();

//        t1.Join();
//        t2.Join();
//        t3.Join();

//        Console.WriteLine("Finished");

//        var config = ConfigurationManager.GetInstance();

//        config.SetSetting("Theme", "Dark");
//        config.SetSetting("Language", "RU");

//        config.SaveToFile("config.txt");

//        config.LoadFromFile("config.txt");

//        Console.WriteLine(config.GetSetting("Theme"));
//    }

//    static void UseConfig()
//    {
//        var config = ConfigurationManager.GetInstance();

//        config.SetSetting("AppMode", "Production");

//        Console.WriteLine(
//            $"Thread {Thread.CurrentThread.ManagedThreadId} " +
//            $"Instance Hash: {config.GetHashCode()}"
//        );
//    }
//}
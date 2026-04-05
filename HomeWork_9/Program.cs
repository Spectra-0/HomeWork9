using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultimediaProject
{
    class TV
    {
        public bool on = false;
        public int channel = 1;

        public void TurnOn()
        {
            on = true;
            Console.WriteLine("Телевизор включен");
        }

        public void TurnOff()
        {
            on = false;
            Console.WriteLine("Телевизор выключен");
        }

        public void SetChannel(int ch)
        {
            if (on)
            {
                channel = ch;
                Console.WriteLine("Канал " + ch);
            }
            else Console.WriteLine("ТВ выключен");
        }
    }

    class AudioSystem
    {
        public bool on = false;
        public int volume = 10;

        public void TurnOn()
        {
            on = true;
            Console.WriteLine("Аудио включено");
        }

        public void TurnOff()
        {
            on = false;
            Console.WriteLine("Аудио выключено");
        }

        public void SetVolume(int vol)
        {
            if (on)
            {
                volume = vol;
                Console.WriteLine("Громкость: " + vol);
            }
        }

        public void VolumeUp()
        {
            if (on && volume < 100)
            {
                volume += 5;
                Console.WriteLine("Громкость + : " + volume);
            }
        }

        public void VolumeDown()
        {
            if (on && volume > 0)
            {
                volume -= 5;
                Console.WriteLine("Громкость - : " + volume);
            }
        }
    }

    class DVDPlayer
    {
        public bool on = false;
        public bool playing = false;

        public void TurnOn()
        {
            on = true;
            Console.WriteLine("DVD включен");
        }

        public void TurnOff()
        {
            on = false;
            playing = false;
            Console.WriteLine("DVD выключен");
        }

        public void Play()
        {
            if (on)
            {
                playing = true;
                Console.WriteLine("DVD воспроизведение");
            }
        }

        public void Pause()
        {
            if (on && playing)
            {
                Console.WriteLine("Пауза");
            }
        }

        public void Stop()
        {
            if (on)
            {
                playing = false;
                Console.WriteLine("Остановка DVD");
            }
        }
    }

    class GameConsole
    {
        public bool on = false;

        public void TurnOn()
        {
            on = true;
            Console.WriteLine("Консоль включена");
        }

        public void TurnOff()
        {
            on = false;
            Console.WriteLine("Консоль выключена");
        }

        public void StartGame(string game)
        {
            if (on)
            {
                Console.WriteLine("Запуск игры: " + game);
            }
        }
    }

    class HomeTheaterFacade
    {
        TV tv;
        AudioSystem audio;
        DVDPlayer dvd;
        GameConsole game;

        public HomeTheaterFacade()
        {
            tv = new TV();
            audio = new AudioSystem();
            dvd = new DVDPlayer();
            game = new GameConsole();
        }

        public void WatchMovie(string channel, string movie)
        {
            Console.WriteLine("=== ПРОСМОТР ФИЛЬМА ===");
            tv.TurnOn();
            tv.SetChannel(Int32.Parse(channel));
            audio.TurnOn();
            audio.SetVolume(15);
            dvd.TurnOn();
            dvd.Play();
            Console.WriteLine("Фильм " + movie + " начался");
        }

        public void EndMovie()
        {
            Console.WriteLine("=== ВЫКЛЮЧЕНИЕ ===");
            dvd.Stop();
            dvd.TurnOff();
            audio.TurnOff();
            tv.TurnOff();
            Console.WriteLine("Система выключена");
        }

        public void PlayGame(string gameName)
        {
            Console.WriteLine("=== ЗАПУСК ИГРЫ ===");
            tv.TurnOn();
            tv.SetChannel(1);
            audio.TurnOn();
            audio.SetVolume(20);
            game.TurnOn();
            game.StartGame(gameName);
        }

        public void EndGame()
        {
            Console.WriteLine("=== ВЫКЛЮЧЕНИЕ КОНСОЛИ ===");
            game.TurnOff();
            audio.TurnOff();
            tv.TurnOff();
        }

        public void ListenMusic()
        {
            Console.WriteLine("=== МУЗЫКА ===");
            tv.TurnOn();
            Console.WriteLine("TV: аудиовход");
            audio.TurnOn();
            audio.SetVolume(12);
            Console.WriteLine("Воспроизведение музыки");
        }

        public void SetVolume(int vol)
        {
            audio.SetVolume(vol);
        }

        public void VolumeUp()
        {
            audio.VolumeUp();
        }

        public void VolumeDown()
        {
            audio.VolumeDown();
        }
    }

    // ========== ЧАСТЬ 2 ==========

    abstract class FileSystemComponent
    {
        public string name;
        public abstract void Display(int depth);
        public abstract int GetSize();
    }

    class File : FileSystemComponent
    {
        public int size;

        public File(string n, int s)
        {
            name = n;
            size = s;
        }

        public override void Display(int depth)
        {
            string s = "";
            for (int i = 0; i < depth; i++) s += "  ";
            Console.WriteLine(s + "📄 " + name + " (" + size + " KB)");
        }

        public override int GetSize()
        {
            return size;
        }
    }

    class Directory : FileSystemComponent
    {
        public List<FileSystemComponent> children = new List<FileSystemComponent>();

        public Directory(string n)
        {
            name = n;
        }

        public void Add(FileSystemComponent comp)
        {
            if (Contains(comp.name))
            {
                Console.WriteLine("Ошибка: " + comp.name + " уже существует в " + name);
                return;
            }
            children.Add(comp);
        }

        public void Remove(string nm)
        {
            for (int i = 0; i < children.Count; i++)
            {
                if (children[i].name == nm)
                {
                    children.RemoveAt(i);
                    Console.WriteLine("Удалено: " + nm);
                    return;
                }
            }
            Console.WriteLine("Не найдено: " + nm);
        }

        public bool Contains(string nm)
        {
            foreach (var c in children)
            {
                if (c.name == nm)
                    return true;
            }
            return false;
        }

        public override void Display(int depth)
        {
            string s = "";
            for (int i = 0; i < depth; i++) s += "  ";
            Console.WriteLine(s + "📁 " + name + " (размер: " + GetSize() + " KB)");
            foreach (var c in children)
            {
                c.Display(depth + 1);
            }
        }

        public override int GetSize()
        {
            int total = 0;
            foreach (var c in children)
            {
                total += c.GetSize();
            }
            return total;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("========== МУЛЬТИМЕДИА ЦЕНТР ==========\n");
            HomeTheaterFacade home = new HomeTheaterFacade();

            home.WatchMovie("2", "Inception");
            Console.WriteLine();
            home.VolumeUp();
            home.VolumeUp();
            Console.WriteLine();
            home.EndMovie();

            Console.WriteLine("\n");
            home.PlayGame("Cyberpunk 2077");
            Console.WriteLine();
            home.VolumeDown();
            home.EndGame();

            Console.WriteLine("\n");
            home.ListenMusic();

            Console.WriteLine("\n\n========== ФАЙЛОВАЯ СИСТЕМА ==========\n");

            Directory root = new Directory("Корень");

            File file1 = new File("readme.txt", 5);
            File file2 = new File("setup.exe", 250);
            File file3 = new File("photo.jpg", 1200);

            root.Add(file1);
            root.Add(file2);

            Directory documents = new Directory("Документы");
            File doc1 = new File("resume.doc", 45);
            File doc2 = new File("letter.pdf", 78);
            documents.Add(doc1);
            documents.Add(doc2);

            Directory pictures = new Directory("Картинки");
            File pic1 = new File("wallpaper.png", 350);
            File pic2 = new File("icon.ico", 12);
            pictures.Add(pic1);
            pictures.Add(pic2);

            root.Add(documents);
            root.Add(pictures);
            root.Add(file3);

            root.Display(0);

            Console.WriteLine("\nОбщий размер: " + root.GetSize() + " KB");

            Console.WriteLine("\n=== ПРОВЕРКА НА ДУБЛИКАТЫ ===");
            File duplicate = new File("readme.txt", 99);
            root.Add(duplicate);

            Console.WriteLine("\n=== УДАЛЕНИЕ ===");
            root.Remove("photo.jpg");
            root.Display(0);

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}
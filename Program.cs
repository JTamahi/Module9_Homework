using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module9_Homework
{
    // Facade

    class TV
    {
        public void TurnOn()
        {
            Console.WriteLine("Телевизор включён");
        }
        public void TurnOff()
        {
            Console.WriteLine("Телевизор выключен");
        }
        public void SetChannel(int channel)
        {
            Console.WriteLine($"Выбран канал: {channel}");
        }
    }

    class AudioSystem
    {
        public void TurnOn()
        {
            Console.WriteLine("Аудиосистема включена");
        }
        public void TurnOff()
        {
            Console.WriteLine("Аудиосистема выключена");
        }
        public void SetVolume(int volume)
        {
            Console.WriteLine($"Громкость аудиосистемы: {volume}");
        }
    }

    class DVDPlayer
    {
        public void Play(string movieName)
        {
            Console.WriteLine($"DVD: Воспроизведение фильма {movieName}");
        }
        public void Pause()
        {
            Console.WriteLine("DVD: Пауза");
        }
        public void Stop()
        {
            Console.WriteLine("DVD: Остановлен");
        }
    }

    class GameConsole
    {
        public void TurnOn()
        {
            Console.WriteLine("Игровая консоль включена");
        }
        public void StartGame(string gameName)
        {
            Console.WriteLine($"Запуск игры: {gameName}");
        }
    }

    class HomeTheaterFacade
    {
        private TV tv;
        private AudioSystem audio;
        private DVDPlayer dvd;
        private GameConsole console;

        public HomeTheaterFacade(TV tv, AudioSystem audio, DVDPlayer dvd, GameConsole console)
        {
            this.tv = tv;
            this.audio = audio;
            this.dvd = dvd;
            this.console = console;
        }

        public void WatchMovie(string movieName)
        {
            Console.WriteLine("Сценарий просмотра фильма через DVD\n");

            tv.TurnOn();
            audio.TurnOn();
            audio.SetVolume(15);
            dvd.Play(movieName);
            Console.WriteLine();
        }

        public void PlayGame(string gameName)
        {
            Console.WriteLine("Сценарий запуска игры\n");

            tv.TurnOn();
            audio.TurnOn();
            audio.SetVolume(20);
            console.TurnOn();
            console.StartGame(gameName);
            Console.WriteLine();
        }

        public void ListenToMusic(string musicName)
        {
            Console.WriteLine("Сценарий прослушивания музыки\n");

            tv.TurnOn(); // К примеру ЯндексМузыка через TV
            audio.TurnOn();
            audio.SetVolume(30);
            Console.WriteLine($"Играет музыка: {musicName}");
            Console.WriteLine();
        }

        public void SetVolume(int volume)
        {
            audio.SetVolume(volume);
            Console.WriteLine();
        }

        public void TurnOffSystem()
        {
            Console.WriteLine("Выключение всей системы\n");

            dvd.Stop();
            tv.TurnOff();
            audio.TurnOff();
            Console.WriteLine("Система выключена");
            Console.WriteLine();
        }
    }

    // Composite

    abstract class FileSystemComponent
    {
        public abstract void Display(string space = "");
        public abstract int GetSize();

        public abstract string GetName(); // Добавлени лично
    }

    class File : FileSystemComponent
    {
        private string _name;
        private int _size;

        public File(string name, int size)
        {
            _name = name;
            _size = size;
        }

        public override void Display(string space = "")
        {
            Console.WriteLine($"{space}Файл: {_name} (размер: {_size} KB)");
        }

        public override int GetSize()
        {
            return _size;
        }

        public override string GetName()
        {
            return _name;
        }
    }

    class Directory : FileSystemComponent
    {
        private string _name;
        private List<FileSystemComponent> _components = new List<FileSystemComponent>();

        public Directory(string name)
        {
            _name = name;
        }

        public void Add(FileSystemComponent component)
        {
            if (!_components.Contains(component))
            {
                _components.Add(component);
                Console.WriteLine($"Компонент {component.GetName()} добавлен в папку '{_name}'.");
            }
            else
            {
                Console.WriteLine($"Компонент {component.GetName()} уже существует в папке '{_name}'.");
            }
        }

        public void Remove(FileSystemComponent component)
        {
            if (_components.Contains(component))
            {
                _components.Remove(component);
                Console.WriteLine($"Компонент {component.GetName()} удалён из папки '{_name}'.");
            }
            else
            {
                Console.WriteLine($"Компонент {component.GetName()} не найден в папке '{_name}'.");
            }
        }

        public override void Display(string space = "")
        {
            Console.WriteLine($"{space}Папка: {_name}");
            foreach (var component in _components)
            {
                component.Display(space + "  ");
            }
        }

        public override int GetSize()
        {
            int total = 0;
            foreach (var component in _components)
            {
                total += component.GetSize();
            }
            return total;
        }

        public override string GetName()
        {
            return _name;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Facade

            TV tv = new TV();
            AudioSystem audio = new AudioSystem();
            DVDPlayer dvd = new DVDPlayer();
            GameConsole console = new GameConsole();

            HomeTheaterFacade remote = new HomeTheaterFacade(tv, audio, dvd, console);

            remote.WatchMovie("Проект «Конец света»");
            remote.SetVolume(25);

            remote.PlayGame("Dark Souls Remastered");

            remote.ListenToMusic("Ludovico Einaudi - Experience");

            remote.TurnOffSystem();

            // Composite

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            File file1 = new File("HowToPlayDarkSoulsRemastered.pdf", 30000);
            File file2 = new File("MyReallyNiceDay.jpg", 100);
            File file3 = new File("HowNotDieInDarkSoulsRemastered.txt", 900);
            File file4 = new File("DarkSoulsRemastered.exe", 49000);

            Console.WriteLine();

            Directory home = new Directory("Корневая папка");
            Directory documents = new Directory("Документы");
            Directory pictures = new Directory("Изображения");
            Directory games = new Directory("Игры");

            Console.WriteLine();

            home.Add(documents);
            home.Add(pictures);
            home.Add(games);

            Console.WriteLine();

            documents.Add(file1);
            documents.Add(file3);
            pictures.Add(file2);
            games.Add(file4);

            Console.WriteLine();

            Directory securetyDocs = new Directory("Личные документы");
            File file5 = new File("passport.pdf", 200);
            securetyDocs.Add(file5);
            documents.Add(securetyDocs);

            Console.WriteLine();

            documents.Add(file1); // Попытка добавить уже существующий файл

            Console.WriteLine();

            Console.WriteLine("Структура файловой системы:\n");
            home.Display();
            Console.WriteLine();

            Console.WriteLine($"Общий размер корневой папки: {home.GetSize()} KB\n");

            documents.Remove(file3);
            Console.WriteLine($"После удаления {file3.GetName()}:\n");
            home.Display();
            Console.WriteLine($"Общий размер корневой папки после удаления: {home.GetSize()} KB\n");
        }
    }
}

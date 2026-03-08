using System;
using System.Collections.Generic;
using System.Linq;

namespace Module07Practice
{
    // ===================== 1. COMMAND =====================

    interface ICommand
    {
        void Execute();
        void Undo();
    }

    class Light
    {
        public void On() => Console.WriteLine("Свет включен");
        public void Off() => Console.WriteLine("Свет выключен");
    }

    class Door
    {
        public void Open() => Console.WriteLine("Дверь открыта");
        public void Close() => Console.WriteLine("Дверь закрыта");
    }

    class Thermostat
    {
        public int Temperature { get; private set; } = 22;
        public void SetTemp(int t)
        {
            Temperature = t;
            Console.WriteLine("Температура: " + Temperature);
        }
    }

    class TV
    {
        public void On() => Console.WriteLine("Телевизор включен");
        public void Off() => Console.WriteLine("Телевизор выключен");
    }

    class LightOnCommand : ICommand
    {
        private Light light;
        public LightOnCommand(Light light) { this.light = light; }
        public void Execute() => light.On();
        public void Undo() => light.Off();
    }

    class LightOffCommand : ICommand
    {
        private Light light;
        public LightOffCommand(Light light) { this.light = light; }
        public void Execute() => light.Off();
        public void Undo() => light.On();
    }

    class DoorOpenCommand : ICommand
    {
        private Door door;
        public DoorOpenCommand(Door door) { this.door = door; }
        public void Execute() => door.Open();
        public void Undo() => door.Close();
    }

    class DoorCloseCommand : ICommand
    {
        private Door door;
        public DoorCloseCommand(Door door) { this.door = door; }
        public void Execute() => door.Close();
        public void Undo() => door.Open();
    }

    class TempSetCommand : ICommand
    {
        private Thermostat thermostat;
        private int newTemp;
        private int oldTemp;

        public TempSetCommand(Thermostat thermostat, int newTemp)
        {
            this.thermostat = thermostat;
            this.newTemp = newTemp;
        }

        public void Execute()
        {
            oldTemp = thermostat.Temperature;
            thermostat.SetTemp(newTemp);
        }

        public void Undo()
        {
            thermostat.SetTemp(oldTemp);
        }
    }

    class TVOnCommand : ICommand
    {
        private TV tv;
        public TVOnCommand(TV tv) { this.tv = tv; }
        public void Execute() => tv.On();
        public void Undo() => tv.Off();
    }

    class TVOffCommand : ICommand
    {
        private TV tv;
        public TVOffCommand(TV tv) { this.tv = tv; }
        public void Execute() => tv.Off();
        public void Undo() => tv.On();
    }

    class RemoteControl
    {
        private Stack<ICommand> history = new Stack<ICommand>();

        public void Press(ICommand command)
        {
            command.Execute();
            history.Push(command);
        }

        public void Undo()
        {
            if (history.Count > 0)
            {
                history.Pop().Undo();
            }
            else
            {
                Console.WriteLine("Нет команды для отмены");
            }
        }
    }

    // ===================== 2. TEMPLATE METHOD =====================

    abstract class Beverage
    {
        public void PrepareRecipe()
        {
            BoilWater();
            Brew();
            PourInCup();
            if (CustomerWantsCondiments())
                AddCondiments();
        }

        private void BoilWater() => Console.WriteLine("Кипятим воду");
        private void PourInCup() => Console.WriteLine("Наливаем в чашку");

        protected abstract void Brew();
        protected abstract void AddCondiments();

        protected virtual bool CustomerWantsCondiments()
        {
            return true;
        }
    }

    class Tea : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Завариваем чай");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Добавляем лимон");
        }
    }

    class Coffee : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Завариваем кофе");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Добавляем сахар и молоко");
        }

        protected override bool CustomerWantsCondiments()
        {
            Console.Write("Добавить сахар и молоко? (yes/no): ");
            string answer = Console.ReadLine()?.Trim().ToLower();

            if (answer == "yes" || answer == "y")
                return true;
            if (answer == "no" || answer == "n")
                return false;

            Console.WriteLine("Некорректный ввод, по умолчанию: без добавок");
            return false;
        }
    }

    class HotChocolate : Beverage
    {
        protected override void Brew()
        {
            Console.WriteLine("Готовим горячий шоколад");
        }

        protected override void AddCondiments()
        {
            Console.WriteLine("Добавляем маршмеллоу");
        }
    }

    // ===================== 3. MEDIATOR =====================

    interface IMediator
    {
        void AddUser(User user);
        void RemoveUser(User user);
        void SendMessage(string message, User sender);
        void SendPrivateMessage(string message, User sender, string receiverName);
    }

    class ChatRoom : IMediator
    {
        private List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
            foreach (var u in users)
            {
                if (u != user)
                    u.Receive($"{user.Name} присоединился к чату");
            }
        }

        public void RemoveUser(User user)
        {
            if (users.Contains(user))
            {
                users.Remove(user);
                foreach (var u in users)
                {
                    u.Receive($"{user.Name} покинул чат");
                }
            }
        }

        public void SendMessage(string message, User sender)
        {
            if (!users.Contains(sender))
            {
                Console.WriteLine("Ошибка: пользователь не состоит в чате");
                return;
            }

            foreach (var user in users)
            {
                if (user != sender)
                    user.Receive($"{sender.Name}: {message}");
            }
        }

        public void SendPrivateMessage(string message, User sender, string receiverName)
        {
            if (!users.Contains(sender))
            {
                Console.WriteLine("Ошибка: пользователь не состоит в чате");
                return;
            }

            User receiver = users.FirstOrDefault(u => u.Name == receiverName);

            if (receiver == null)
            {
                Console.WriteLine("Пользователь не найден");
                return;
            }

            receiver.Receive($"[Личное] {sender.Name}: {message}");
        }
    }

    class User
    {
        private IMediator mediator;
        public string Name { get; private set; }

        public User(IMediator mediator, string name)
        {
            this.mediator = mediator;
            Name = name;
        }

        public void Send(string message)
        {
            mediator.SendMessage(message, this);
        }

        public void SendPrivate(string receiverName, string message)
        {
            mediator.SendPrivateMessage(message, this, receiverName);
        }

        public void Receive(string message)
        {
            Console.WriteLine($"{Name} получил -> {message}");
        }
    }

    // ===================== MAIN =====================

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== COMMAND ===");
            Light light = new Light();
            Door door = new Door();
            Thermostat thermostat = new Thermostat();
            TV tv = new TV();
            RemoteControl remote = new RemoteControl();

            remote.Press(new LightOnCommand(light));
            remote.Press(new DoorOpenCommand(door));
            remote.Press(new TempSetCommand(thermostat, 26));
            remote.Press(new TVOnCommand(tv));

            Console.WriteLine("Отмена команд:");
            remote.Undo();
            remote.Undo();
            remote.Undo();
            remote.Undo();
            remote.Undo();

            Console.WriteLine("\n=== TEMPLATE METHOD ===");
            Beverage tea = new Tea();
            tea.PrepareRecipe();

            Console.WriteLine();

            Beverage coffee = new Coffee();
            coffee.PrepareRecipe();

            Console.WriteLine();

            Beverage chocolate = new HotChocolate();
            chocolate.PrepareRecipe();

            Console.WriteLine("\n=== MEDIATOR ===");
            ChatRoom chat = new ChatRoom();

            User user1 = new User(chat, "Alice");
            User user2 = new User(chat, "Bob");
            User user3 = new User(chat, "Charlie");

            chat.AddUser(user1);
            chat.AddUser(user2);
            chat.AddUser(user3);

            user1.Send("Всем привет!");
            user2.SendPrivate("Charlie", "Привет, это личное сообщение");
            chat.RemoveUser(user3);

            User user4 = new User(chat, "David");
            user4.Send("Я не в чате");
        }
    }
}
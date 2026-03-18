using System;

namespace CrossUi
{
    interface IButton
    {
        void Render();
    }

    interface ICheckbox
    {
        void Render();
    }

    interface ITextField
    {
        void Render();
        void SetText(string text);
    }

    class WindowsButton : IButton
    {
        public void Render() => Console.WriteLine("Windows button");
    }

    class WindowsCheckbox : ICheckbox
    {
        public void Render() => Console.WriteLine("Windows checkbox");
    }

    class WindowsTextField : ITextField
    {
        public void Render() => Console.WriteLine("Windows text field");
        public void SetText(string text) => Console.WriteLine($"Windows text field: {text}");
    }

    class MacButton : IButton
    {
        public void Render() => Console.WriteLine("Mac button");
    }

    class MacCheckbox : ICheckbox
    {
        public void Render() => Console.WriteLine("Mac checkbox");
    }

    class MacTextField : ITextField
    {
        public void Render() => Console.WriteLine("Mac text field");
        public void SetText(string text) => Console.WriteLine($"Mac text field: {text}");
    }

    class LinuxButton : IButton
    {
        public void Render() => Console.WriteLine("Linux button");
    }

    class LinuxCheckbox : ICheckbox
    {
        public void Render() => Console.WriteLine("Linux checkbox");
    }

    class LinuxTextField : ITextField
    {
        public void Render() => Console.WriteLine("Linux text field");
        public void SetText(string text) => Console.WriteLine($"Linux text field: {text}");
    }

    interface IUIFactory
    {
        IButton CreateButton();
        ICheckbox CreateCheckbox();
        ITextField CreateTextField();
    }

    class WindowsFactory : IUIFactory
    {
        public IButton CreateButton() => new WindowsButton();
        public ICheckbox CreateCheckbox() => new WindowsCheckbox();
        public ITextField CreateTextField() => new WindowsTextField();
    }

    class MacFactory : IUIFactory
    {
        public IButton CreateButton() => new MacButton();
        public ICheckbox CreateCheckbox() => new MacCheckbox();
        public ITextField CreateTextField() => new MacTextField();
    }

    class LinuxFactory : IUIFactory
    {
        public IButton CreateButton() => new LinuxButton();
        public ICheckbox CreateCheckbox() => new LinuxCheckbox();
        public ITextField CreateTextField() => new LinuxTextField();
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CROSS-PLATFORM UI ===\n");

            // Вин
            IUIFactory winFactory = new WindowsFactory();
            IButton winButton = winFactory.CreateButton();
            ICheckbox winCheckbox = winFactory.CreateCheckbox();
            ITextField winTextField = winFactory.CreateTextField();

            Console.WriteLine("Windows UI:");
            winButton.Render();
            winCheckbox.Render();
            winTextField.Render();
            winTextField.SetText("Hello from Windows");

            Console.WriteLine();

            // Мак
            IUIFactory macFactory = new MacFactory();
            IButton macButton = macFactory.CreateButton();
            ICheckbox macCheckbox = macFactory.CreateCheckbox();
            ITextField macTextField = macFactory.CreateTextField();

            Console.WriteLine("Mac UI:");
            macButton.Render();
            macCheckbox.Render();
            macTextField.Render();
            macTextField.SetText("Hello from Mac");

            Console.WriteLine();

            // Линукс-кс-кс
            IUIFactory linuxFactory = new LinuxFactory();
            IButton linuxButton = linuxFactory.CreateButton();
            ICheckbox linuxCheckbox = linuxFactory.CreateCheckbox();
            ITextField linuxTextField = linuxFactory.CreateTextField();

            Console.WriteLine("Linux UI:");
            linuxButton.Render();
            linuxCheckbox.Render();
            linuxTextField.Render();
            linuxTextField.SetText("Hello from Linux");

            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }
    }
}
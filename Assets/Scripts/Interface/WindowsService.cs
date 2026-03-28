using System;
using System.Collections.Generic;
using UnityEngine;

namespace OmniumLessons
{
    // Наш простенький сервис окон будет знать обо всех окнах в игре, и по требованию включать одни окна и выключать другие.
    public class WindowsService : MonoBehaviour
    {
        [SerializeField] private Window[] _windows;
        
        // Необычное понятие Type.
        // Type — это фундаментальная концепция, представляющая описание структуры данных.
        // Проще говоря, это описание того, какие данные может хранить объект и какие действия он может совершать
        // В данном словаре, ключом является сам тип окна, экземпляр которого он хранит в значении.
        // Это наша «картотека», она позволяет быстро найти и получить объект окна, зная лишь его класс
        // Зачем нам нужна такая реализация, увидите чуть ниже
        private Dictionary<Type, Window> windowsDictionary;

        private Window _lastOpenedWindow;


        public void Initialize()
        {
            windowsDictionary = new Dictionary<Type, Window>();
            foreach (Window window in _windows)
            {
                windowsDictionary.Add(window.GetType(), window);
                window.Hide(true);
                window.Initialize();
            }

            ShowWindow<MainMenuWindow>(true);
        }

        // В контексте C# T — это параметр типа (type parameter).
        // Фактически, мы создаем универсальный метод, который может работать с любым вариантом класса или его наследником.
        // В нашем случае, мы говорим следующее: Дай мне Window определенного типа. Например, SettingsWindow.
        // Вызов этого метода соответственно будет выглядеть так:
        // var settingsWindow = WindowService.GetWindow<SettingsWindow>();
        // Выше в методе Initialize мы сразу говорим через метод ShowWindow показать нам окно главного меню, MainMenuWindow.
        public T GetWindow<T>() where T : Window
        {
            return windowsDictionary[typeof(T)] as T;
        }

        public void ShowWindow<T>(bool isImmediately) where T : Window
        {
            // немного расширим наш менеджер окон - пусть каждое новое окно закрывает старое
            if (_lastOpenedWindow != null)
                _lastOpenedWindow.Hide(isImmediately);
            
            var window = windowsDictionary[typeof(T)] as T;
            if (window == null)
            {
                Debug.LogError("Not found window");
                return;
            }

            window.Show(isImmediately);
            _lastOpenedWindow = window;
        }

        public void HideWindow<T>(bool isImmediately) where T : Window
        {
            var window = windowsDictionary[typeof(T)] as T;
            if (window == null)
            {
                Debug.LogError("Not found window");
                return;
            }

            window.Hide(isImmediately);
        }
    }
}
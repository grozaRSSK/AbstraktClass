using System;
using System.Collections.Generic;
using System.Linq;

// Абстрактный класс не льзя создать его экземпляр на прямую, он может содержать абстрактные методы без реализации, а также и обычные, это базовый класс для других классов
// Цель предоставить интерфейс и частичную реализацию для производных классов,которая должна быть дополнена в производных классах 
// Также она позволяет задать структуру без полного её определения, экономя время и усилия на единообразия кода
// Ни в коем случае нельзя создать экземпляр абстрактного класса
// Абстрактные классы: Могут содержать реализацию методов Могут содержать поля Поддерживают модификаторы доступа Класс может наследовать только один абстрактный класс
// Так же когда интерфейсы  Содержат только сигнатуры методов (до C# 8.0) Не могут содержать поля Все члены по умолчанию public Класс может реализовывать множество интерфейсов

namespace Classu
{
    /// <summary>
    /// Абстрактный класс, представляющий базовые характеристики судна
    /// </summary>
    public abstract class Ship
    {
        // Название судна
        public string Name { get; set; }  

        // Флаг государства 
        public string Flag { get; set; }

        // Идентификационный номер судна 
        public string IMO { get; set; }

        /// <summary>
        /// Абстрактный метод для изменения основных свойств судна
        /// </summary>
        /// <param name="name">Новое название судна</param>
        /// <param name="flag">Новый флаг судна</param>
        /// <param name="imo">Новый IMO номер</param>
        public abstract void ChangeProperties(string name, string flag, string imo);

        /// <summary>
        /// Абстрактный метод для получения информации о судне
        /// </summary>
        /// <returns>Строка с информацией о судне</returns>
        public abstract string GetInfo();
    }

    /// <summary>
    /// Класс, представляющий  корабль
    /// </summary>
    public class Warship : Ship
    {
        /// <summary>
        /// Реализация метода изменения свойств для  корабля
        /// </summary>
        /// <param name="name">Новое название корабля</param>
        /// <param name="flag">Новый флаг корабля</param>
        /// <param name="imo">Новый IMO номер</param>
        public override void ChangeProperties(string name, string flag, string imo)
        {
            Name = name;
            Flag = flag;
            IMO = imo;
        }

        /// <summary>
        /// Получение информации о  корабле
        /// </summary>
        /// <returns>Строка с описанием корабля</returns>
        public override string GetInfo()
        {
            return $"Корабль: {Name}, Флаг: {Flag}, IMO: {IMO}";
        }
    }

    /// <summary>
    /// Класс, представляющий пароход
    /// </summary>
    public class Steamship : Ship
    {
        /// <summary>
        /// Реализация метода изменения свойств для парохода
        /// </summary>
        /// <param name="name">Новое название парохода</param>
        /// <param name="flag">Новый флаг парохода</param>
        /// <param name="imo">Новый IMO номер</param>
        public override void ChangeProperties(string name, string flag, string imo)
        {
            Name = name;
            Flag = flag;
            IMO = imo;
        }

        /// <summary>
        /// Получение информации о пароходе
        /// </summary>
        /// <returns>Строка с описанием парохода</returns>
        public override string GetInfo()
        {
            return $"Пароход: {Name}, Флаг: {Flag}, IMO: {IMO}";
        }
    }

    /// <summary>
    /// Класс, представляющий катер
    /// </summary>
    public class Boat : Ship
    {
        /// <summary>
        /// Реализация метода изменения свойств для катера
        /// </summary>
        /// <param name="name">Новое название катера</param>
        /// <param name="flag">Новый флаг катера</param>
        /// <param name="imo">Новый IMO номер</param>
        public override void ChangeProperties(string name, string flag, string imo)
        {
            Name = name;
            Flag = flag;
            IMO = imo;
        }

        /// <summary>
        /// Получение информации о катере
        /// </summary>
        /// <returns>Строка с описанием катера</returns>
        public override string GetInfo()
        {
            return $"Катер: {Name}, Флаг: {Flag}, IMO: {IMO}";
        }
    }

    // Класс, представляющий порт и управляющий коллекцией судов
    public class Port
    {
        /// <summary>
        /// Приватная коллекция для хранения судов
        /// </summary>
        private List<Ship> ships;

        /// <summary>
        /// Конструктор класса Port, инициализирует коллекцию судов
        /// </summary>
        public Port()
        {
            ships = new List<Ship>();
        }

        /// <summary>
        /// Добавление нового судна в коллекцию порта
        /// </summary>
        /// <param name="ship">Объект судна для добавления</param>
        public void AddShip(Ship ship)
        {
            ships.Add(ship);
        }

        /// <summary>
        /// Изменение свойств существующего судна по его индексу в коллекции
        /// </summary>
        /// <param name="index">Индекс судна в коллекции</param>
        /// <param name="name">Новое название судна</param>
        /// <param name="flag">Новый флаг судна</param>
        /// <param name="imo">Новый IMO номер</param>
        public void ChangeShip(int index, string name, string flag, string imo)
        {
            if (index >= 0 && index < ships.Count)
            {
                ships[index].ChangeProperties(name, flag, imo);
            }
        }

        /// <summary>
        /// Удаление судна из коллекции по его индексу
        /// </summary>
        /// <param name="index">Индекс судна для удаления</param>
        public void RemoveShip(int index)
        {
            if (index >= 0 && index < ships.Count)
            {
                ships.RemoveAt(index);
            }
        }

        /// <summary>
        /// Получение информации о всех судах в порту
        /// </summary>
        /// <returns>Список строк с информацией о каждом судне</returns>
        public List<string> GetAllShipsInfo()
        {
            return ships.Select(ship => ship.GetInfo()).ToList();
        }

        /// <summary>
        /// Получение конкретного судна по его индексу в коллекции
        /// </summary>
        /// <param name="index">Индекс судна в коллекции</param>
        /// <returns>Объект судна или null, если индекс неверный</returns>
        public Ship GetShip(int index)
        {
            if (index >= 0 && index < ships.Count)
            {
                return ships[index];
            }
            return null;
        }
    }
}
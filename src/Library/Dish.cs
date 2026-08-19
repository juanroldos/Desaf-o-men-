//------------------------------------------------------------------------------
// <copyright file="Dish.cs" company="Universidad Católica del Uruguay">
//     Copyright (c) Programación II. Derechos reservados.
// </copyright>
//------------------------------------------------------------------------------

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa un platillo individual en el menú del restaurante.
    /// </summary>
    public class Dish
    {
        private string name;
        private int price;
        private bool isVegetarian;

        public Dish(string name, int price, bool isVegetarian)
        {
            this.name = name;
            this.price = price;
            this.isVegetarian = isVegetarian;
        }
        public string Name { get { return name; } }
        public int Price { get { return price; } }
        public bool IsVegetarian { get { return isVegetarian; } }
    }
}
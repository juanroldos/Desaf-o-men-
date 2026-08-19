//------------------------------------------------------------------------------
// <copyright file="Menu.cs" company="Universidad Católica del Uruguay">
//     Copyright (c) Programación II. Derechos reservados.
// </copyright>
//------------------------------------------------------------------------------

using System;
using System.Collections;

namespace Ucu.Poo.Restaurant
{
    public class Menu
    {
        private ArrayList dishes = new ArrayList();

        public void AddDish(Dish dish)
        {
            this.dishes.Add(dish);
        }

        public void RemoveDish(Dish dish)
        {
            this.dishes.Remove(dish);
        }

        public Dish GetDishByName(string nombre)
        {
            foreach (Dish plato in this.dishes)
            {
                if (plato.Name == nombre)
                {
                    return plato;
                }
            }
            return null;
        }
    }
}
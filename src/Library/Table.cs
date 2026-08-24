//------------------------------------------------------------------------------
// <copyright file="Table.cs" company="Universidad Católica del Uruguay">
//     Copyright (c) Programación II. Derechos reservados.
// </copyright>
//------------------------------------------------------------------------------

using System.Collections;
using System.Collections.Concurrent;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa una mesa en el restaurante.
    /// </summary>
    public class Table
    {
        private ArrayList order = new ArrayList();

        public int Number { get; }
        
        public Table(int number)
        {
            this.Number = number;
        }

        public bool IsOccupied { get; private set; }

        public void Occupy()
        {
            this.IsOccupied = true;
        }


        public void Free()
        {
            this.IsOccupied = false;
            this.order.Clear();
        }

        public void AddToOrder(Dish dish)
        {
            this.order.Add(dish);
        }
        public bool HasOrders()
        {
            return this.order.Count > 0;
        }
        public double GetTotal()
        {
            double total = 0;
            foreach (Dish dish in this.order)
            {
                total += dish.Price;
            }
            return total;
        }
    }
}
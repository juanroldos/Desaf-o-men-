//------------------------------------------------------------------------------
// <copyright file="Waiter.cs" company="Universidad Católica del Uruguay">
//     Copyright (c) Programación II. Derechos reservados.
// </copyright>
//------------------------------------------------------------------------------

using System.Collections;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa un mozo en el restaurante, encargado de atender mesas.
    /// </summary>
    public class Waiter
    {
        private ArrayList assignedTables = new ArrayList();

        private string name;
        public string Name
        {
            get {return name;} set {name = value;}
        }

        
        public Waiter(string name, ArrayList assignedTables)
        {
            this.Name = name;
            this.assignedTables = assignedTables;
        }

        public void AssignTable(Table table)
        {
            assignedTables.Add(table);
        }

        public void TakeOrder(Table table, Dish dish)
        {
            table.AddToOrder(dish);
        }
    }

    

}


/* 

Responsabilidades de conocer:

    Name: Conocer el nombre del mozo.
    assignedTables: Conocer las mesas asignadas al mozo; esta responsabilidad está 
    ya implementada con la variable de instancia assignedTables en el código provisto.

Responsabilidades de hacer:

    AssignTable(Table): Asignar una mesa al mozo.
    TakeOrder(Table, Dish): Tomar un pedido para una mesa específica y agregar 
    el platillo a la orden de esa mesa.

Colaboradores:

    Dish
    Table

*/
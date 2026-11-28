// OrderManager.cs – Very simple placeholder for handling orders
using UnityEngine;
using System.Collections.Generic;

public class OrderManager : MonoBehaviour
{
    // A simple list of order strings (e.g., "Burger", "Salad")
    public List<string> pendingOrders = new List<string>();

    // Called by other scripts to add a new order
    public void AddOrder(string dish)
    {
        pendingOrders.Add(dish);
        Debug.Log($"New order added: {dish}. Total pending: {pendingOrders.Count}");
    }

    // Called to complete the first pending order
    public void CompleteOrder()
    {
        if (pendingOrders.Count == 0)
        {
            Debug.LogWarning("No pending orders to complete.");
            return;
        }
        string completed = pendingOrders[0];
        pendingOrders.RemoveAt(0);
        Debug.Log($"Order completed: {completed}. Remaining: {pendingOrders.Count}");
    }
}

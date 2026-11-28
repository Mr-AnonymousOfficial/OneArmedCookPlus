using UnityEngine;
using UnityEngine.UI;

public class OrderUI : MonoBehaviour
{
    public OrderManager orderManager;
    public Text ordersText;
    public Button completeButton;

    void Start()
    {
        // Demo orders
        orderManager.AddOrder("Burger");
        orderManager.AddOrder("Salad");
        orderManager.AddOrder("Soup");
        UpdateUI();

        completeButton.onClick.AddListener(() =>
        {
            orderManager.CompleteOrder();
            UpdateUI();
        });
    }

    void UpdateUI()
    {
        ordersText.text = "Pending orders:\n";
        foreach (var dish in orderManager.pendingOrders)
        {
            ordersText.text += "- " + dish + "\n";
        }
    }
}

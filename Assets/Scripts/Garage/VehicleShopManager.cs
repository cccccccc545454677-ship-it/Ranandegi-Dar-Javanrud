using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class VehicleShopManager : MonoBehaviour
{
    [System.Serializable] public class ShopVehicle { public string id; public int price; public GameObject prefab; }
    public ShopVehicle[] stock;
    public UnityEvent<int> onMoneyChanged;
    public UnityEvent<string> onPurchase;
    private readonly HashSet<string> owned = new HashSet<string>();
    private int money;

    private void Awake() { money = PlayerPrefs.GetInt("GameMoney", 0); }
    public int Money => money;
    public bool Owns(string id) => owned.Contains(id);

    public bool Buy(string id)
    {
        ShopVehicle item = System.Array.Find(stock, v => v != null && v.id == id);
        if (item == null || owned.Contains(id) || money < item.price) return false;
        money -= Mathf.Max(0, item.price);
        owned.Add(id);
        PlayerPrefs.SetInt("GameMoney", money);
        PlayerPrefs.Save();
        onMoneyChanged?.Invoke(money);
        onPurchase?.Invoke(id);
        return true;
    }
}
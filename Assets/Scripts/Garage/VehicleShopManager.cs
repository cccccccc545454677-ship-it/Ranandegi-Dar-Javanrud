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
    private int money = int.MaxValue;

    private void Awake()
    {
        money = int.MaxValue;
        PlayerPrefs.SetInt("GameMoney", int.MaxValue);
        PlayerPrefs.Save();
        onMoneyChanged?.Invoke(money);
    }
    public int Money => int.MaxValue;
    public bool Owns(string id) => owned.Contains(id);

    // All vehicles are free because the game uses unlimited money.
    public bool Buy(string id)
    {
        ShopVehicle item = System.Array.Find(stock, v => v != null && v.id == id);
        if (item == null || owned.Contains(id)) return false;
        owned.Add(id);
        onMoneyChanged?.Invoke(int.MaxValue);
        onPurchase?.Invoke(id);
        return true;
    }
}
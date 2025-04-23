using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventorySlot
{
    public ItemData item { get; private set; }
    public MonsterData monster { get; private set; }
    public int amount { get; private set; }

    public InventorySlot(ItemData item, MonsterData monster, int amount)
    {
        this.item = item;
        this.monster = monster;
        this.amount = amount;
    }

    public void AddAmount(int value)
    {
        amount += value;
    }

    public void RemoveAmount(int value)
    {
        amount = Mathf.Max(0, amount - value); // 음수로 내려가지 않도록
    }
}
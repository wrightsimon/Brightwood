using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

public class Item 
{
    public enum ItemTypes { Weapon, Consumable, Quest}

    public List<BaseStatistic> statistics;
    public string objectSlug;
    public string description;
    [JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))] public ItemTypes itemType;
    public string actionName;
    public string name;
    public bool itemModifier;

    public Item(List<BaseStatistic> statistics, string objectSlug) {
        this.statistics = statistics;
        this.objectSlug = objectSlug;
    }

    [Newtonsoft.Json.JsonConstructor]
    public Item(List<BaseStatistic> statistics, string objectSlug, string description, ItemTypes itemType, string actionName, string name, bool itemModifier) {
        this.statistics = statistics;
        this.objectSlug = objectSlug;
        this.description = description;
        this.itemType = itemType;
        this.actionName = actionName;
        this.name = name;
        this.itemModifier = itemModifier;
    }
}

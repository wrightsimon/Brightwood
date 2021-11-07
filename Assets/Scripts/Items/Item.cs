using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item 
{
    public List<BaseStatistic> statistics;
    public string objectSlug;

    public Item(List<BaseStatistic> statistics, string objectSlug) {
        this.statistics = statistics;
        this.objectSlug = objectSlug;
    }
}

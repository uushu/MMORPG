using Assets;
using UnityEngine;

public class Tip
{

    private static GameObject prefab;
    private static UITip current;


    public static UITip Show(string msg)
    {
        if (string.IsNullOrEmpty(msg))
            return null;
        if (prefab == null)
            prefab = Resloader.Load<GameObject>("UI/UITip");
        if (current == null)
            current = Object.Instantiate(prefab).GetComponent<UITip>();
        current.Init(msg);
        return current;
    }
}

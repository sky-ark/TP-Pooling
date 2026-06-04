using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public static class Pool
{
    
    private static readonly Dictionary<GameObject, Stack<GameObject>> InstanceDictionary = new();
    private static readonly Dictionary<GameObject, GameObject> OriginalDictionary = new();
    public static GameObject Instantiate(GameObject original, Vector3 position, Quaternion rotation)
    {
        GameObject obj;
        if (InstanceDictionary.TryGetValue(original, out var stack) && stack.Count > 0)
        {
          
            obj = stack.Pop();
            obj.transform.position = position;
            obj.transform.rotation = rotation;
            obj.SetActive(true);
        }
        else
        {
            obj = Object.Instantiate(original, position, rotation);
            OriginalDictionary.Add(obj, original);
        }
        return obj;
    }

    public static void Destroy(GameObject instance)
    {
        GameObject original = OriginalDictionary[instance];
        if (!InstanceDictionary.ContainsKey(original))
        {
            InstanceDictionary.Add(original, new Stack<GameObject>());
        }
        InstanceDictionary[original].Push(instance);
        instance.SetActive(false);
    }

}

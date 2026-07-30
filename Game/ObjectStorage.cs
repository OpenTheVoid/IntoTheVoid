// Decompiled with JetBrains decompiler
// Type: ObjectStorage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class ObjectStorage
{
  public static Dictionary<int, List<GameObject>> GOTypeList = new Dictionary<int, List<GameObject>>();
  public static Dictionary<string, GameObject> GOInstanceList = new Dictionary<string, GameObject>();

  public static void AddTypeObject(int prefabId, GameObject obj)
  {
    List<GameObject> gameObjectList;
    if (ObjectStorage.GOTypeList.TryGetValue(prefabId, out gameObjectList))
      gameObjectList.Add(obj);
    else
      ObjectStorage.GOTypeList.Add(prefabId, new List<GameObject>()
      {
        obj
      });
  }

  public static void RemoveTypeObject(int prefabId, GameObject obj)
  {
    List<GameObject> gameObjectList;
    if (!ObjectStorage.GOTypeList.TryGetValue(prefabId, out gameObjectList))
      return;
    gameObjectList.Remove(obj);
  }

  public static List<GameObject> GetObjectsOfType(int prefabId)
  {
    List<GameObject> objectsOfType;
    ObjectStorage.GOTypeList.TryGetValue(prefabId, out objectsOfType);
    return objectsOfType;
  }
}

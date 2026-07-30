// Decompiled with JetBrains decompiler
// Type: JsonTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FrameWork;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class JsonTool
{
  public static T Json2Object<T>(string json) => JsonUtility.FromJson<T>(json);

  public static string Object2Json(object obj)
  {
    switch (obj)
    {
      case List<object> _:
        return JsonTool.List2Json<object>(obj as List<object>);
      case Dictionary<string, object> _:
        return JsonTool.Dictionary2Json<object>(obj as Dictionary<string, object>);
      default:
        return JsonUtility.ToJson(obj);
    }
  }

  public static List<T> Json2List<T>(string jsonData)
  {
    List<T> objList = new List<T>();
    if (!string.IsNullOrEmpty(jsonData) && Json.Deserialize(jsonData) is List<object> objectList)
    {
      for (int index = 0; index < objectList.Count; ++index)
        objList.Add(JsonTool.Json2Object<T>(objectList[index].ToString()));
    }
    return objList;
  }

  public static string List2Json<T>(List<T> datas)
  {
    List<object> objectList = new List<object>();
    for (int index = 0; index < datas.Count; ++index)
      objectList.Add((object) JsonTool.Object2Json((object) datas[index]));
    return Json.Serialize((object) objectList);
  }

  public static Dictionary<string, T> Json2Dictionary<T>(string jsonData)
  {
    Dictionary<string, T> dictionary1 = new Dictionary<string, T>();
    if (!string.IsNullOrEmpty(jsonData) && Json.Deserialize(jsonData) is Dictionary<string, object> dictionary2)
    {
      foreach (string key in dictionary2.Keys)
        dictionary1.Add(key, JsonTool.Json2Object<T>(dictionary2[key].ToString()));
    }
    return dictionary1;
  }

  public static string Dictionary2Json<T>(Dictionary<string, T> datas)
  {
    Dictionary<string, object> dictionary = new Dictionary<string, object>();
    foreach (string key in datas.Keys)
      dictionary.Add(key, (object) JsonTool.Object2Json((object) datas[key]));
    return Json.Serialize((object) dictionary);
  }
}

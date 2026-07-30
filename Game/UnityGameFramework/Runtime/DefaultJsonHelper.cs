// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultJsonHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultJsonHelper : GameFramework.Utility.Json.IJsonHelper
{
  public string ToJson(object obj) => JsonUtils.ToJson(obj);

  public T ToObject<T>(string json) => JsonUtils.FromJson<T>(json);

  public void FromJsonOverwrite(string json, object objectToOverwrite)
  {
    JsonUtility.FromJsonOverwrite(json, objectToOverwrite);
  }

  public object ToObject(System.Type objectType, string json)
  {
    return JsonUtils.FromJson(objectType, json);
  }
}

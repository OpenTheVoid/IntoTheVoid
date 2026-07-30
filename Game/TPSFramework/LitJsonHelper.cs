// Decompiled with JetBrains decompiler
// Type: TPSFramework.LitJsonHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using LitJson;
using System;

#nullable disable
namespace TPSFramework;

internal class LitJsonHelper : GameFramework.Utility.Json.IJsonHelper
{
  public string ToJson(object obj) => JsonMapper.ToJson(obj);

  public T ToObject<T>(string json) => JsonMapper.ToObject<T>(json);

  public object ToObject(Type objectType, string json)
  {
    throw new NotSupportedException("ToObject(Type objectType, string json)");
  }

  public void FromJsonOverwrite(string json, object objectToOverwrite)
  {
    throw new NotImplementedException();
  }
}

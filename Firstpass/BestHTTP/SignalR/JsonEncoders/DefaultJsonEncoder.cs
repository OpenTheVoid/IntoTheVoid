// Decompiled with JetBrains decompiler
// Type: BestHTTP.SignalR.JsonEncoders.DefaultJsonEncoder
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.JSON;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SignalR.JsonEncoders;

public sealed class DefaultJsonEncoder : IJsonEncoder
{
  public string Encode(object obj) => Json.Encode(obj);

  public IDictionary<string, object> DecodeMessage(string json)
  {
    bool success = false;
    IDictionary<string, object> dictionary = Json.Decode(json, ref success) as IDictionary<string, object>;
    return !success ? (IDictionary<string, object>) null : dictionary;
  }
}

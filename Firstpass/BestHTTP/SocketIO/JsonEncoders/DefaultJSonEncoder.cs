// Decompiled with JetBrains decompiler
// Type: BestHTTP.SocketIO.JsonEncoders.DefaultJSonEncoder
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using BestHTTP.JSON;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.SocketIO.JsonEncoders;

public sealed class DefaultJSonEncoder : IJsonEncoder
{
  public List<object> Decode(string json) => Json.Decode(json) as List<object>;

  public string Encode(List<object> obj) => Json.Encode((object) obj);
}

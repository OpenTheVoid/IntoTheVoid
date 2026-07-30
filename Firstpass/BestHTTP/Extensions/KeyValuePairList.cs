// Decompiled with JetBrains decompiler
// Type: BestHTTP.Extensions.KeyValuePairList
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace BestHTTP.Extensions;

public class KeyValuePairList
{
  public List<HeaderValue> Values { get; protected set; }

  public bool TryGet(string valueKeyName, out HeaderValue param)
  {
    param = (HeaderValue) null;
    for (int index = 0; index < this.Values.Count; ++index)
    {
      if (string.CompareOrdinal(this.Values[index].Key, valueKeyName) == 0)
      {
        param = this.Values[index];
        return true;
      }
    }
    return false;
  }
}

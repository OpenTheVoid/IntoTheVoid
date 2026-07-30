// Decompiled with JetBrains decompiler
// Type: Xiaomi.GameSDK.MiAccountInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Xiaomi.GameSDK;

public class MiAccountInfo
{
  public long uid;
  public string sessionId;
  public string nikename;

  public static MiAccountInfo parse(AndroidJavaObject parms)
  {
    if (parms == null)
      return (MiAccountInfo) null;
    return new MiAccountInfo()
    {
      uid = parms.Get<long>("uid"),
      sessionId = parms.Get<string>("sessionId"),
      nikename = parms.Get<string>("nikename")
    };
  }
}

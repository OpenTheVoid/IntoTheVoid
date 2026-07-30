// Decompiled with JetBrains decompiler
// Type: HeapObjectPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class HeapObjectPool
{
  public static Dictionary<string, object> GetSODict()
  {
    return HeapObjectPool<Dictionary<string, object>>.GetObject();
  }

  public static void PutSODict(Dictionary<string, object> dict)
  {
    dict.Clear();
    HeapObjectPool<Dictionary<string, object>>.PutObject(dict);
  }
}

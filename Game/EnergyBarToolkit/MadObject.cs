// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadObject : MonoBehaviour
{
  public static int TableHash<T>(T[] table)
  {
    int num = 11;
    foreach (T obj in table)
      num = num * 37 + obj.GetHashCode();
    return num;
  }
}

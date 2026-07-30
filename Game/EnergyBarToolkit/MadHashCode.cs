// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadHashCode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadHashCode
{
  public const int FirstPrime = 37;
  public const int SecondPrime = 13;
  private int currentHash;

  public MadHashCode() => this.currentHash = 37;

  public void Add(object obj) => this.currentHash = MadHashCode.Add(this.currentHash, obj);

  public void AddArray(object[] arr)
  {
    this.currentHash = MadHashCode.AddArray(this.currentHash, arr);
  }

  public void AddList<T>(List<T> list)
  {
    this.currentHash = MadHashCode.AddList<T>(this.currentHash, list);
  }

  public void AddEnumerable(IEnumerable enumerable)
  {
    if (enumerable == null)
    {
      this.Add((object) null);
    }
    else
    {
      foreach (object obj in enumerable)
        this.Add(obj);
    }
  }

  public override int GetHashCode() => this.currentHash;

  public static int Add(int currentHash, bool a) => currentHash * 13 ^ a.GetHashCode();

  public static int Add(int currentHash, int a) => currentHash * 13 ^ a.GetHashCode();

  public static int Add(int currentHash, float a) => currentHash * 13 ^ a.GetHashCode();

  public static int Add(int currentHash, double a) => currentHash * 13 ^ a.GetHashCode();

  public static int Add(int currentHash, Vector2 v)
  {
    currentHash = MadHashCode.Add(currentHash, Mathf.Abs(v.x));
    currentHash = MadHashCode.Add(currentHash, Mathf.Abs(v.y));
    currentHash = MadHashCode.Add(currentHash, (double) v.x > 0.0 ? 0 : 1);
    currentHash = MadHashCode.Add(currentHash, (double) v.y > 0.0 ? 0 : 1);
    return currentHash;
  }

  public static int Add(int currentHash, Vector3 v)
  {
    currentHash = MadHashCode.Add(currentHash, Mathf.Abs(v.x));
    currentHash = MadHashCode.Add(currentHash, Mathf.Abs(v.y));
    currentHash = MadHashCode.Add(currentHash, Mathf.Abs(v.z));
    currentHash = MadHashCode.Add(currentHash, (double) v.x > 0.0 ? 0 : 1);
    currentHash = MadHashCode.Add(currentHash, (double) v.y > 0.0 ? 0 : 1);
    currentHash = MadHashCode.Add(currentHash, (double) v.z > 0.0 ? 0 : 1);
    return currentHash;
  }

  public static int Add(int currentHash, Vector4 v)
  {
    currentHash = MadHashCode.Add(currentHash, Mathf.Abs(v.w));
    currentHash = MadHashCode.Add(currentHash, Mathf.Abs(v.x));
    currentHash = MadHashCode.Add(currentHash, Mathf.Abs(v.y));
    currentHash = MadHashCode.Add(currentHash, Mathf.Abs(v.z));
    currentHash = MadHashCode.Add(currentHash, (double) v.w > 0.0 ? 0 : 1);
    currentHash = MadHashCode.Add(currentHash, (double) v.x > 0.0 ? 0 : 1);
    currentHash = MadHashCode.Add(currentHash, (double) v.y > 0.0 ? 0 : 1);
    currentHash = MadHashCode.Add(currentHash, (double) v.z > 0.0 ? 0 : 1);
    return currentHash;
  }

  public static int Add(int currentHash, object obj)
  {
    return currentHash * 13 ^ (obj != null ? obj.GetHashCode() : 0);
  }

  public static int AddArray(int currentHash, object[] arr)
  {
    if (arr == null)
      return MadHashCode.Add(currentHash, (object) null);
    int length = arr.Length;
    for (int index = 0; index < length; ++index)
      currentHash = MadHashCode.Add(currentHash, arr[index]);
    return currentHash;
  }

  public static int AddList<T>(int currentHash, List<T> list)
  {
    if (list == null)
      return MadHashCode.Add(currentHash, (object) null);
    int count = list.Count;
    for (int index = 0; index < count; ++index)
      currentHash = MadHashCode.Add(currentHash, (object) list[index]);
    return currentHash;
  }
}

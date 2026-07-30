// Decompiled with JetBrains decompiler
// Type: WeaponAttrTypeCache
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class WeaponAttrTypeCache : TimerCacheBase
{
  private Dictionary<string, float[]> weaponFixedAttrProperties = new Dictionary<string, float[]>();
  private Dictionary<int, float> weaponAttrProperties = new Dictionary<int, float>();
  private static readonly float TimeOutMinutes = 1f;

  public static WeaponAttrTypeCache Create(
    Dictionary<string, float[]> dict1,
    Dictionary<int, float> dict2)
  {
    WeaponAttrTypeCache weaponAttrTypeCache = new WeaponAttrTypeCache();
    weaponAttrTypeCache.weaponFixedAttrProperties = dict1;
    weaponAttrTypeCache.weaponAttrProperties = dict2;
    weaponAttrTypeCache.MaxWaitMinutes = WeaponAttrTypeCache.TimeOutMinutes;
    weaponAttrTypeCache.UpdateAccessTime();
    return weaponAttrTypeCache;
  }

  public bool GetFloatVal(int key, out float num)
  {
    int num1 = this.weaponAttrProperties.TryGetValue(key, out num) ? 1 : 0;
    this.UpdateAccessTime();
    return num1 != 0;
  }

  public bool GetArrayVal(string key, out float[] array)
  {
    int num = this.weaponFixedAttrProperties.TryGetValue(key, out array) ? 1 : 0;
    this.UpdateAccessTime();
    return num != 0;
  }

  public override void Release()
  {
    if (this.weaponFixedAttrProperties != null)
    {
      this.weaponFixedAttrProperties.Clear();
      this.weaponFixedAttrProperties = (Dictionary<string, float[]>) null;
    }
    if (this.weaponAttrProperties == null)
      return;
    this.weaponAttrProperties.Clear();
    this.weaponAttrProperties = (Dictionary<int, float>) null;
  }
}

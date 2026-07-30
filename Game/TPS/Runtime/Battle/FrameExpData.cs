// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.FrameExpData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using XLua;

#nullable disable
namespace TPS.RunTime.Battle;

[LuaCallCSharp(GenFlag.No)]
public class FrameExpData
{
  private int seqID;
  private readonly Dictionary<int, float> allWeaponExpDict;
  public readonly Dictionary<int, float> curStageWeaponExpDict;
  private readonly Dictionary<int, float> curStageWeaponBoostExpDict;
  private readonly Dictionary<int, float> allWeaponBoostExpDict;

  public int charaID { get; private set; }

  public int frameID { get; private set; }

  public float allFrameExp { get; private set; }

  public float curStageFrameExp { get; private set; }

  public float allBoostFrameExp { get; private set; }

  public float curStageBoostFrameExp { get; private set; }

  public float allWeaponExp { get; private set; }

  public float curStageWeaponExp { get; private set; }

  public float allBoostWeaponExp { get; private set; }

  public float curStageBoostWeaponExp { get; private set; }

  public FrameExpData(int charaId, int frameID)
  {
    this.charaID = charaId;
    this.frameID = frameID;
    this.allFrameExp = 0.0f;
    this.curStageFrameExp = 0.0f;
    this.allBoostFrameExp = 0.0f;
    this.curStageBoostFrameExp = 0.0f;
    this.allWeaponExp = 0.0f;
    this.curStageWeaponExp = 0.0f;
    this.allBoostWeaponExp = 0.0f;
    this.curStageBoostWeaponExp = 0.0f;
    this.allWeaponExpDict = new Dictionary<int, float>();
    this.curStageWeaponExpDict = new Dictionary<int, float>();
    this.curStageWeaponBoostExpDict = new Dictionary<int, float>();
    this.allWeaponBoostExpDict = new Dictionary<int, float>();
  }

  public void AddFrameExp(float expNum)
  {
    this.curStageFrameExp += expNum;
    this.allFrameExp += expNum;
  }

  public void AddFrameBoostExp(float expNum)
  {
    this.curStageBoostFrameExp += expNum;
    this.allBoostFrameExp += expNum;
  }

  public void AddWeaponExp(int weaponIndex, float expNum)
  {
    float num1 = expNum;
    float num2;
    if (this.allWeaponExpDict.TryGetValue(weaponIndex, out num2))
      expNum += num2;
    this.allWeaponExpDict[weaponIndex] = expNum;
    float num3;
    if (this.curStageWeaponExpDict.TryGetValue(weaponIndex, out num3))
      num1 += num3;
    this.curStageWeaponExpDict[weaponIndex] = num1;
    this.allWeaponExp += expNum;
    this.curStageWeaponExp += expNum;
  }

  public float GetCurStageWeaponExp(int weaponIndex)
  {
    return CollectionExtensions.GetValueOrDefault<int, float>((IReadOnlyDictionary<int, float>) this.curStageWeaponExpDict, weaponIndex, 0.0f);
  }

  public void AddWeaponBoostExp(int weaponIndex, float expNum)
  {
    this.allBoostWeaponExp += expNum;
    this.curStageBoostWeaponExp += expNum;
    float num1 = expNum;
    float num2;
    if (this.allWeaponBoostExpDict.TryGetValue(weaponIndex, out num2))
      expNum += num2;
    this.allWeaponBoostExpDict[weaponIndex] = expNum;
    float num3;
    if (this.curStageWeaponBoostExpDict.TryGetValue(weaponIndex, out num3))
      num1 += num3;
    this.curStageWeaponBoostExpDict[weaponIndex] = num1;
  }

  public float GetCurStageWeaponBoostExp(int weaponIndex)
  {
    float num;
    return !this.curStageWeaponBoostExpDict.TryGetValue(weaponIndex, out num) ? 0.0f : num;
  }

  public void Dispose()
  {
    this.allWeaponExpDict?.Clear();
    this.curStageWeaponExpDict?.Clear();
    this.allWeaponBoostExpDict?.Clear();
    this.curStageWeaponBoostExpDict?.Clear();
    this.allFrameExp = 0.0f;
    this.curStageFrameExp = 0.0f;
    this.allBoostFrameExp = 0.0f;
    this.curStageBoostFrameExp = 0.0f;
    this.allWeaponExp = 0.0f;
    this.curStageWeaponExp = 0.0f;
    this.allBoostWeaponExp = 0.0f;
    this.curStageBoostWeaponExp = 0.0f;
  }

  public void DisposeCurStageData()
  {
    this.curStageWeaponExpDict?.Clear();
    this.curStageWeaponBoostExpDict?.Clear();
    this.curStageFrameExp = 0.0f;
    this.curStageBoostFrameExp = 0.0f;
    this.curStageWeaponExp = 0.0f;
    this.curStageBoostWeaponExp = 0.0f;
  }
}

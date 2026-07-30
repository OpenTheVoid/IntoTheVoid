// Decompiled with JetBrains decompiler
// Type: GetRuneEffectIDByIndex
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class GetRuneEffectIDByIndex : 
  IUnitModifier,
  IDynamicReference,
  IDynamicCopy<IUnitModifier>,
  IReference
{
  public SharedPInt Index;
  public SharedPInt RuneEffectID;

  public void SafeSetReferenceID(int uid)
  {
    this.Index?.SafeSetReferenceID(uid);
    this.RuneEffectID?.SafeSetReferenceID(uid);
  }

  public IUnitModifier Copy()
  {
    GetRuneEffectIDByIndex runeEffectIdByIndex = ReferencePool.Acquire<GetRuneEffectIDByIndex>();
    runeEffectIdByIndex.Index = this.Index?.Copy();
    runeEffectIdByIndex.RuneEffectID = this.RuneEffectID?.Copy();
    return (IUnitModifier) runeEffectIdByIndex;
  }

  public void Clear()
  {
    SharedPInt index = this.Index;
    if (index != null)
      ((IReference) index).Release();
    SharedPInt runeEffectId = this.RuneEffectID;
    if (runeEffectId == null)
      return;
    ((IReference) runeEffectId).Release();
  }

  public void Modifier(BeUnit beUnit)
  {
    if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0 || this.Index == null || (Object) beUnit.beObject == (Object) null)
      return;
    if (!(Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) beUnit, "GameEventRunBox") is GameEventRuneBox specifyGameEvents))
    {
      LogManager.LogError($"@策划 obj={beUnit.beObject} 没找到符文宝箱事件");
    }
    else
    {
      int index = this.Index.GetValue();
      this.RuneEffectID?.SetValue(specifyGameEvents.GetEffectIDByIndex(index));
    }
  }
}

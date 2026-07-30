// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ElementBeUnitSnapShot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class ElementBeUnitSnapShot : BeUnitSnapShot
{
  public static ElementBeUnitSnapShot Acquire()
  {
    ElementBeUnitSnapShot elementBeUnitSnapShot = ReferencePool.Acquire<ElementBeUnitSnapShot>();
    elementBeUnitSnapShot.UID = BeUnitSnapShot.Index++;
    return elementBeUnitSnapShot;
  }

  public override BeUnitSnapShot Snap(BeUnit attacker)
  {
    this.OwnerUID = attacker.UID;
    this.owner = attacker;
    BeUnitSnapShot.CopyPosition((BeUnitSnapShot) this, attacker);
    this.FinalValue = GameFramework.Pool.ArrayPool<float>.Shared.Rent(BeUnitSnapShot.SnapAttrCount);
    IBeUnitAttr attr1 = attacker.Attr;
    if (attacker.Attr != null)
    {
      IBeUnitAttr attr2 = attacker.Attr;
      foreach (KeyValuePair<AttributeType, int> keyValuePair in BeUnitSnapShot.SnapAttr)
        this.FinalValue[keyValuePair.Value] = attr2.GetValue((int) keyValuePair.Key);
    }
    return (BeUnitSnapShot) this;
  }

  public override float GetAttrValue(AttributeType type)
  {
    if (this.FinalValue == null)
      return 0.0f;
    int index;
    if (BeUnitSnapShot.SnapAttr.TryGetValue(type, out index))
      return this.FinalValue[index];
    LogManager.LogError($"快照未存储属性{type}");
    return 0.0f;
  }
}

// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnitSnapShot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime.Battle;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class BeUnitSnapShot : SharedData
{
  public static int Index = 0;
  private static readonly int BaseAttrCount = 0;
  protected static readonly Dictionary<AttributeType, int> SnapAttr = new Dictionary<AttributeType, int>()
  {
    {
      AttributeType.BaseCritAdd,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.BaseCritMultAdd,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.BaseTriggerRateAdd,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.CritMult,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Attack,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.PierceRate,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Pierce,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Penetration,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Crit,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.CritRateFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.HpDamageAttackFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.ShieldDamageAttackFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.ExtraAttachFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.WeaponElementFlagDmgFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.EnemyAttackFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.DotMaxRangFixElement7,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.AttackRigidity,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.FrameExtraAttachFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.DotDuration,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.SpecialAtk1,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.SpecialAtk2,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.SpecialAtk3,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.SpecialAtk4,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.WPFrontMultiplier,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.WPBackCirtMultiplier,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.ElementWeaponDmgShow,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.SpellRigidity,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.MaxAttenuationRange,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.WpDotFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.MAXAttenuationFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.AttackDistance,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.OptimalRange,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.AttenuationFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.FalterAdd,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Armor,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.DefFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.DmgIncrease,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Element3ArmorFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.CritFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.CritMultFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.HpDamageDefFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.ShieldDamageDefFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Element0DmgResistFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Element1DmgResistFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Element2DmgResistFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Element3DmgResistFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Element4DmgResistFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Element5DmgResistFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Element6DmgResistFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Element7DmgResistFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Element8DmgResistFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Element9DmgResistFix,
      BeUnitSnapShot.BaseAttrCount++
    },
    {
      AttributeType.Element10DmgResistFix,
      BeUnitSnapShot.BaseAttrCount++
    }
  };
  protected static readonly int SnapAttrCount = BeUnitSnapShot.BaseAttrCount;
  protected static readonly KeyValuePair<AttributeType, int>[] SnapAttrPairs = BeUnitSnapShot.SnapAttr.ToArray<KeyValuePair<AttributeType, int>>();

  public static BeUnitSnapShot Acquire()
  {
    BeUnitSnapShot beUnitSnapShot = ReferencePool.Acquire<BeUnitSnapShot>();
    beUnitSnapShot.UID = BeUnitSnapShot.Index++;
    return beUnitSnapShot;
  }

  public int UID { get; set; }

  public int OwnerUID { get; set; }

  public BeUnit owner { get; set; }

  public Vector3 attackerPosition { get; set; }

  public float[] FinalValue { get; set; }

  public override void Recycle() => Singleton<SnapShotManager>.GetInstance().ReleaseSnapShot(this);

  public static BeUnitSnapShot SnapShotAndUse(BeUnit attacker)
  {
    return attacker is ISnapShootUnit snapUnit ? BeUnitSnapShot.SnapShotAndUse(snapUnit) : Singleton<SnapShotManager>.GetInstance().GetSnapShot(attacker);
  }

  public static BeUnitSnapShot SnapShotUpDate(BeUnit attacker)
  {
    return Singleton<SnapShotManager>.GetInstance().GetSnapShot(attacker, true);
  }

  public static BeUnitSnapShot SnapShotAndUse(ISnapShootUnit snapUnit, bool update = false)
  {
    if (snapUnit.SnapShot == null)
    {
      snapUnit.SnapShot = BeUnitSnapShot.SnapShotAndUse(snapUnit.GetOwner);
      return snapUnit.SnapShot;
    }
    if (!update)
      return snapUnit.SnapShot.Use();
    snapUnit.SnapShot?.Recycle();
    snapUnit.SnapShot = (BeUnitSnapShot) null;
    snapUnit.SnapShot = BeUnitSnapShot.SnapShotAndUse(snapUnit.GetOwner);
    return snapUnit.SnapShot;
  }

  public virtual BeUnitSnapShot Snap(BeUnit attacker)
  {
    this.owner = attacker;
    this.OwnerUID = attacker != null ? attacker.UID : 0;
    BeUnitSnapShot.CopyPosition(this, attacker);
    this.FinalValue = GameFramework.Pool.ArrayPool<float>.Shared.Rent(BeUnitSnapShot.BaseAttrCount);
    if (attacker != null && attacker.Attr != null)
    {
      KeyValuePair<AttributeType, int>[] snapAttrPairs = BeUnitSnapShot.SnapAttrPairs;
      int index = 0;
      for (int length = snapAttrPairs.Length; index < length; ++index)
      {
        KeyValuePair<AttributeType, int> keyValuePair = snapAttrPairs[index];
        this.FinalValue[keyValuePair.Value] = attacker.Attr.GetValue((int) keyValuePair.Key);
      }
    }
    return this;
  }

  protected static void CopyPosition(BeUnitSnapShot snap, BeUnit attacker)
  {
    snap.attackerPosition = (Object) attacker?.beObject != (Object) null ? attacker.beObject.transform.position : Vector3.positiveInfinity;
  }

  public BeUnitSnapShot Use()
  {
    ++this.RefCount;
    return this;
  }

  public override void Clear()
  {
    base.Clear();
    this.owner = (BeUnit) null;
    this.OwnerUID = 0;
    this.attackerPosition = Vector3.positiveInfinity;
    GameFramework.Pool.ArrayPool<float>.Shared.Return(this.FinalValue, true);
    this.FinalValue = (float[]) null;
  }

  public virtual float GetAttrValue(AttributeType type)
  {
    int index;
    if (BeUnitSnapShot.SnapAttr.TryGetValue(type, out index))
      return this.FinalValue[index];
    LogManager.LogError($"快照 SnapAttr 未存储属性{type}");
    return 0.0f;
  }
}

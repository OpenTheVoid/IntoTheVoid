// Decompiled with JetBrains decompiler
// Type: DotModifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class DotModifier : DotModifierBase
{
  public ElementFlag ElementFlag;
  public SharedPFloat Layer;
  public SharedPFloat ElementDmg;

  public override void EditorInit() => this.Layer = SharedPFloat.Acquire();

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.Layer?.SafeSetReferenceID(uid);
    this.ElementDmg?.SafeSetReferenceID(uid);
  }

  public override IDotModifier Copy()
  {
    DotModifier dotModifier = ReferencePool.Acquire<DotModifier>();
    dotModifier.Layer = this.Layer?.Copy();
    dotModifier.ElementDmg = this.ElementDmg?.Copy();
    dotModifier.ElementFlag = this.ElementFlag;
    return (IDotModifier) dotModifier;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPFloat layer = this.Layer;
    if (layer != null)
      ((IReference) layer).Release();
    SharedPFloat elementDmg = this.ElementDmg;
    if (elementDmg == null)
      return;
    ((IReference) elementDmg).Release();
  }

  public override void Invoke(BeUnit attacker, BeUnit target)
  {
    bool flag = attacker is AlliedUnit alliedUnit && alliedUnit.AlliedSht.AlliedType == CampType.AfkTower;
    int[] numArray = flag ? GameConfigUtilities.AfkTowerELMTBUFF : GameConfigUtilities.ELMTBUFF;
    int index = Util.EnumIntToIndex((int) this.ElementFlag);
    if (index > numArray.Length)
    {
      LogManager.LogError($"@策划 {(flag ? (object) "GameConfigUtilities.AfkTowerELMTBUFF" : (object) "GameConfigUtilities.ELMTBUFF")}长度不足, 索引值为{index}, 请检查");
    }
    else
    {
      int buffID = numArray[index];
      switch (this.m_AddOrRemove)
      {
        case DotModifierBase.AddOrRemove.添加:
          SharedPFloat layer1 = this.Layer;
          int buffStack = layer1 != null ? (int) layer1.GetValue() : 1;
          if (buffStack <= 0)
            break;
          SharedPFloat elementDmg = this.ElementDmg;
          float num = elementDmg != null ? elementDmg.GetValue() : 0.0f;
          DamageType damageType = DamageType.FrameDotBuffDamageFormula;
          if ((double) num == 0.0)
          {
            num = attacker.GetAttrValue(DamageCalculator.WpEFlagToEAttr[this.ElementFlag], AttributeStateType.Final, false);
            damageType = DamageType.DotBuffDamageFormula;
          }
          BeUnitSnapShot beUnitSnapShot1 = BeUnitSnapShot.SnapShotAndUse(attacker);
          BeUnitSnapShot beUnitSnapShot2 = BeUnitSnapShot.SnapShotAndUse(target);
          DotInfo dotInfo = ReferencePool.Acquire<DotInfo>();
          dotInfo.AttackerSnapShot = beUnitSnapShot1;
          dotInfo.ReceiverSnapShot = beUnitSnapShot2;
          dotInfo.Damage = num * (float) buffStack;
          dotInfo.CritMult = 1f;
          dotInfo.DamageType = damageType;
          dotInfo.Stack = buffStack;
          Singleton<DotManager>.instance.AddPre(buffID, dotInfo);
          Singleton<BuffManager>.instance.AddBuff((IBuffTarget) target, buffID, buffStack);
          break;
        case DotModifierBase.AddOrRemove.移除:
          SharedPFloat layer2 = this.Layer;
          int layer3 = layer2 != null ? (int) layer2.GetValue() : 1;
          Singleton<DotManager>.instance.RemoveLayer(Singleton<BuffManager>.instance.GetBuff((IBuffTarget) target, buffID), layer3);
          break;
      }
    }
  }
}

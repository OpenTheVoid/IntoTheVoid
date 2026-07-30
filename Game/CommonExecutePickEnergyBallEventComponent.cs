// Decompiled with JetBrains decompiler
// Type: CommonExecutePickEnergyBallEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Guirao.UltimateTextDamage;
using TPS.RunTime;
using TPS.RunTime.Quest;
using UnityEngine;

#nullable disable
public class CommonExecutePickEnergyBallEventComponent : CommonComponentBase
{
  public SharedPBeUnit target;
  public SharedPInt Value;

  public override void EditorInit()
  {
    this.target = SharedPBeUnit.Acquire();
    this.Value = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.target?.SafeSetReferenceID(uid);
    this.Value?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonExecutePickEnergyBallEventComponent ballEventComponent = ReferencePool.Acquire<CommonExecutePickEnergyBallEventComponent>();
    ballEventComponent.target = this.target?.Copy();
    ballEventComponent.Value = this.Value?.Copy();
    return (IComponent) ballEventComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.target;
    if (target != null)
      ((IReference) target).Release();
    SharedPInt reference = this.Value;
    if (reference == null)
      return;
    ((IReference) reference).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt sharedPint = this.Value;
    int num = sharedPint != null ? sharedPint.GetValue() : 1;
    if (this.target?.GetValue() == null)
      this.RecoverEnergy((BeUnit) Singleton<CharacterManager>.instance.Character, (float) num);
    else
      this.RecoverEnergy(this.target.GetValue(), (float) num);
    QuestEvent.PickUpEnergy();
    return true;
  }

  public override bool OnExit() => true;

  private void RecoverEnergy(BeUnit beUnit, float value)
  {
    if ((double) value <= 0.0 || beUnit != Singleton<CharacterManager>.instance.Character)
      return;
    BeObject beObject = beUnit?.beObject;
    if ((Object) beObject == (Object) null || (Object) beObject.HurtBox == (Object) null)
      return;
    UltimateTextDamageManager.ShowOnce(beObject.GetPointGameObject(TPSData.PointType.head).transform.position + new Vector3(0.0f, 0.5f, 0.0f), value, "#33FFFF", "recover");
  }
}

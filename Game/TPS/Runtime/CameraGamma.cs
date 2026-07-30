// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraGamma
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace TPS.RunTime;

public class CameraGamma : Vector4LerpEffectComponent
{
  private PriorityVector4 data;

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    base.TakeEffect(ownerObj, speed);
    this.InitGamma();
  }

  public override Vector4 Getter() => this.data.value;

  public override void Setter(Vector4 val) => this.data.value = val;

  public override void OnSkillEnd(GameObject ownerObj, SkillUnitBase skillUnitBase)
  {
    this.UnInitGamma();
  }

  public override void OnComplete(GameObject ownerObj) => this.UnInitGamma();

  public override void OnKill(GameObject ownerObj) => this.UnInitGamma();

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  private void InitGamma()
  {
    VolumeManager instance = Singleton<VolumeManager>.GetInstance();
    if (instance == null)
      return;
    if (!instance.HasEffectComponent<LiftGammaGain>())
    {
      Debug.LogWarning((object) "LiftGammaGain component not found in current volume");
    }
    else
    {
      LiftGammaGain effectComponent = instance.GetEffectComponent<LiftGammaGain>();
      if ((Object) effectComponent == (Object) null)
        return;
      if (this.data != null)
      {
        this.data.value = effectComponent.gamma.value;
      }
      else
      {
        PriorityVector4 priorityVector4 = new PriorityVector4();
        priorityVector4.priority = this.Priority;
        priorityVector4.value = effectComponent.gamma.value;
        this.data = priorityVector4;
        instance.AddLiftGammaGain(this.data);
      }
    }
  }

  private void UnInitGamma()
  {
    if (this.data == null)
      return;
    Singleton<VolumeManager>.GetInstance().RemoveLiftGammaGain(this.data);
    this.data = (PriorityVector4) null;
  }
}

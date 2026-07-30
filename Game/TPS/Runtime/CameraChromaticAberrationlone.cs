// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraChromaticAberrationlone
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace TPS.RunTime;

public class CameraChromaticAberrationlone : FloatLerpEffectComponent
{
  public int Priority;
  private PriorityFloat data;

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void OnSkillEnd(GameObject ownerObj, SkillUnitBase skillUnitBase)
  {
    this.UnInit();
  }

  public override void OnComplete(GameObject ownerObj) => this.UnInit();

  public override void OnKill(GameObject ownerObj) => this.UnInit();

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    if (QualityManager.EffectLevel <= EffectLevel.Middle)
      return;
    base.TakeEffect(ownerObj, speed);
    this.InitChromaticAberration();
  }

  public override float Getter() => this.data == null ? 0.0f : this.data.value;

  public override void Setter(float val)
  {
    if (this.data == null)
      return;
    this.data.value = val;
  }

  private void InitChromaticAberration()
  {
    VolumeManager instance = Singleton<VolumeManager>.GetInstance();
    if (instance == null)
      return;
    if (!instance.HasEffectComponent<ChromaticAberration>())
    {
      Debug.LogWarning((object) "ChromaticAberration component not found in current volume");
    }
    else
    {
      ChromaticAberration effectComponent = instance.GetEffectComponent<ChromaticAberration>();
      if ((Object) effectComponent == (Object) null)
        return;
      if (this.data != null)
      {
        this.data.value = effectComponent.intensity.value;
      }
      else
      {
        this.data = ReferencePool.Acquire<PriorityFloat>();
        this.data.value = effectComponent.intensity.value;
        this.data.priority = this.Priority;
        instance.AddChromaticAberration(this.data);
      }
    }
  }

  private void UnInit()
  {
    if (this.data == null)
      return;
    PriorityFloat data = this.data;
    if (data != null)
      ((IReference) data).Release();
    Singleton<VolumeManager>.instance.RemoveChromaticAberration(this.data);
    this.data = (PriorityFloat) null;
  }
}

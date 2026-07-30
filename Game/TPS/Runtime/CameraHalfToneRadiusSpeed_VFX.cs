// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraHalfToneRadiusSpeed_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CameraHalfToneRadiusSpeed_VFX : Vector2LerpEffectComponent
{
  public int Priority;
  public HalfTone.PostTypes Mode;
  private PriorityHalfTone data;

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

  public override void OnComplete(GameObject effectOwner) => this.UnInit();

  public override void OnKill(GameObject effectOwner) => this.UnInit();

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    base.TakeEffect(ownerObj, speed);
    this.Init();
  }

  public override Vector2 Getter() => this.data == null ? Vector2.zero : this.data.value;

  public override void Setter(Vector2 val)
  {
    if (this.data == null)
      return;
    this.data.value = val;
  }

  private void Init()
  {
    VolumeManager instance = Singleton<VolumeManager>.GetInstance();
    if (instance == null)
      return;
    if (!instance.HasEffectComponent<HalfTone>())
    {
      Debug.LogWarning((object) "HalfTone component not found in current volume");
    }
    else
    {
      HalfTone effectComponent = instance.GetEffectComponent<HalfTone>();
      if ((Object) effectComponent == (Object) null)
        return;
      if (this.data != null)
      {
        this.data.value = new Vector2(effectComponent.radius.value, effectComponent.speed.value);
      }
      else
      {
        PriorityHalfTone priorityHalfTone = new PriorityHalfTone();
        priorityHalfTone.priority = this.Priority;
        priorityHalfTone.mode = this.Mode;
        priorityHalfTone.value = new Vector2(effectComponent.radius.value, effectComponent.speed.value);
        this.data = priorityHalfTone;
        instance.AddHalfTone(this.data);
      }
    }
  }

  private void UnInit()
  {
    if (this.data == null)
      return;
    Singleton<VolumeManager>.instance.RemoveHalfTone(this.data);
    this.data = (PriorityHalfTone) null;
  }
}

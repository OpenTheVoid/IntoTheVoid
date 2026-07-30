// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraDepthOfField_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace TPS.RunTime;

public class CameraDepthOfField_VFX : FloatLerpEffectComponent
{
  public int Priority;
  public float Start;
  public float End;
  private PriorityVector3 data;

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

  public override float Getter() => this.data == null ? 0.0f : this.data.value.z;

  public override void Setter(float val)
  {
    if (this.data == null)
      return;
    this.data.value.z = val;
  }

  private void Init()
  {
    VolumeManager instance = Singleton<VolumeManager>.GetInstance();
    if (instance == null)
      return;
    if (!instance.HasEffectComponent<DepthOfField>())
    {
      Debug.LogWarning((object) "DepthOfField component not found in current volume");
    }
    else
    {
      DepthOfField effectComponent = instance.GetEffectComponent<DepthOfField>();
      if ((Object) effectComponent == (Object) null)
        return;
      if (this.data != null)
      {
        this.data.value = new Vector3(this.Start, this.End, effectComponent.gaussianMaxRadius.value);
      }
      else
      {
        PriorityVector3 priorityVector3 = new PriorityVector3();
        priorityVector3.priority = this.Priority;
        priorityVector3.value = new Vector3(this.Start, this.End, effectComponent.gaussianMaxRadius.value);
        this.data = priorityVector3;
        instance.AddDepthOfField(this.data);
      }
    }
  }

  private void UnInit()
  {
    if (this.data == null)
      return;
    Singleton<VolumeManager>.instance.RemoveDepthOfField(this.data);
    this.data = (PriorityVector3) null;
  }
}

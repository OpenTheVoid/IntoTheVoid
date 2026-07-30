// Decompiled with JetBrains decompiler
// Type: MultBeUnitScaleComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class MultBeUnitScaleComponent : BuffComponentBase
{
  public SharedPFloat MultScale;

  public override void OnAwake(int uid) => this.MultScale?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    MultBeUnitScaleComponent unitScaleComponent = ReferencePool.Acquire<MultBeUnitScaleComponent>();
    unitScaleComponent.MultScale = this.MultScale?.Copy();
    return (IComponent) unitScaleComponent;
  }

  public override void Clear()
  {
    SharedPFloat multScale = this.MultScale;
    if (multScale == null)
      return;
    ((IReference) multScale).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_BuffTarget == null)
    {
      LogManager.LogError($"[控制单位缩放] m_BuffTarget = null {this.OwnerExcelID}");
      return false;
    }
    if ((Object) this.m_BuffTarget.beObject == (Object) null)
    {
      LogManager.LogError($"[控制单位缩放] m_BuffTarget.beObject = null {this.OwnerExcelID}");
      return false;
    }
    if (this.MultScale == null)
    {
      LogManager.LogError($"[控制单位缩放] MultScale = null {this.OwnerExcelID}");
      return false;
    }
    this.m_BuffTarget.beObject.SetLocalScale(this.m_BuffTarget.beObject.transform.localScale * this.MultScale.Value);
    return true;
  }

  public override bool OnExit() => true;
}

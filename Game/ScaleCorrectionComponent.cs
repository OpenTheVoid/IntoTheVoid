// Decompiled with JetBrains decompiler
// Type: ScaleCorrectionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ScaleCorrectionComponent : EntityComponentBase
{
  public SharedPVector3 scale;
  public SharedPInt Timer;
  private Tween _tween;

  public override void EditorInit()
  {
    this.scale = SharedPVector3.Acquire();
    this.Timer = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.scale?.SafeSetReferenceID(uid);
    this.Timer?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ScaleCorrectionComponent correctionComponent = ReferencePool.Acquire<ScaleCorrectionComponent>();
    correctionComponent.scale = this.scale?.Copy();
    correctionComponent.Timer = this.Timer?.Copy();
    return (IComponent) correctionComponent;
  }

  public override void Clear()
  {
    SharedPVector3 scale = this.scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPInt timer = this.Timer;
    if (timer == null)
      return;
    ((IReference) timer).Release();
  }

  public override bool OnEnter()
  {
    if ((Object) this.m_EntityObj == (Object) null || (Object) this.m_EntityObj.transform == (Object) null)
      return false;
    if (this.scale == null)
    {
      LogManager.LogError("大小修正组件：scale不能为空");
      return false;
    }
    Vector3 endValue = this.scale.GetValue();
    SharedPInt timer = this.Timer;
    int num = timer != null ? timer.GetValue() : 0;
    if (num > 0)
      this._tween = (Tween) TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(this.m_EntityObj.transform, endValue, (float) num / 1000f), false);
    else
      this.m_EntityObj.transform.localScale = endValue;
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    if (this._tween != null && TweenExtensions.IsActive(this._tween))
    {
      TweenExtensions.Kill(this._tween);
      this.m_EntityObj.transform.localScale = this.scale.GetValue();
    }
    this._tween = (Tween) null;
    return base.OnExit();
  }
}

// Decompiled with JetBrains decompiler
// Type: BezierLineRendererGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class BezierLineRendererGroup : MonoBehaviour
{
  private BezierLaser[] _bezierLasers;
  [SerializeField]
  private float rotateSpeedMin = 50f;
  [SerializeField]
  private float rotateSpeedMax = 250f;
  private BezierLaser[] lasers;
  [SerializeField]
  private float[] controlPointRate = new float[2]
  {
    0.1f,
    0.3f
  };
  [SerializeField]
  private float[] controlPointRandomSphere = new float[2]
  {
    0.2f,
    0.3f
  };
  public Transform target;
  public Transform start;
  private List<Tweener> _tweeners;
  private bool isRun;

  public void SetTarget(Transform start, Transform target)
  {
    this.transform.position = start.position;
    this.transform.rotation = start.rotation;
    if (this.isRun && (Object) start == (Object) this.start && (Object) target == (Object) this.target)
      return;
    this.start = start;
    this.target = target;
    this.Run();
  }

  public void Run()
  {
    this.isRun = true;
    this.lasers = this.GetComponentsInChildren<BezierLaser>();
    this._tweeners = new List<Tweener>();
    float num = Vector3.Distance(this.target.position, this.start.position);
    foreach (BezierLaser laser in this.lasers)
    {
      laser.enabled = true;
      laser.SetTarget(this.target);
      Vector3 lhs = Random.insideUnitSphere * this.controlPointRandomSphere[0];
      laser.points[1].localPosition = new Vector3(0.0f, 0.0f, num * this.controlPointRate[0]) + lhs;
      Vector3 rhs = Random.insideUnitSphere * this.controlPointRandomSphere[1];
      while ((double) Vector3.Dot(lhs, rhs) > 0.5)
        rhs = Random.insideUnitSphere * this.controlPointRandomSphere[1];
      laser.points[2].localPosition = new Vector3(0.0f, 0.0f, num * this.controlPointRate[1]) + rhs;
      this._tweeners.Add((Tweener) TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOLocalMoveY(laser.points[1], -lhs.y, 1f), -1, LoopType.Yoyo)));
      this._tweeners.Add((Tweener) TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOLocalMoveY(laser.points[2], -rhs.y, 1f), -1, LoopType.Yoyo)));
      this._tweeners.Add((Tweener) TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOLocalMoveZ(laser.points[1], num * this.controlPointRate[0] - lhs.z, 1f), -1, LoopType.Yoyo)));
      this._tweeners.Add((Tweener) TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOLocalMoveZ(laser.points[2], num * this.controlPointRate[1] - lhs.z, 1f), -1, LoopType.Yoyo)));
    }
  }

  public void Update()
  {
    if (!this.isRun)
      return;
    foreach (Component laser in this.lasers)
      laser.transform.Rotate(Vector3.forward, Random.Range(this.rotateSpeedMin, this.rotateSpeedMax) * Time.deltaTime);
  }

  public void Dispose()
  {
    this.isRun = false;
    if (this.lasers != null)
    {
      foreach (BezierLaser laser in this.lasers)
      {
        if ((bool) (Object) laser)
          laser.enabled = false;
      }
    }
    if (this._tweeners == null)
      return;
    foreach (Tweener tweener in this._tweeners)
    {
      if (tweener != null)
        TweenExtensions.Kill((Tween) tweener);
    }
    this._tweeners.Clear();
    this._tweeners = (List<Tweener>) null;
  }
}

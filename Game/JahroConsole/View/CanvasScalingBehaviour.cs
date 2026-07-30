// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.CanvasScalingBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class CanvasScalingBehaviour : MonoBehaviour
{
  private const float MAX_SCALE = 1.5f;
  private const float MIN_SCALE = -2f;
  private const float SCALE_STEP = 0.25f;
  internal const float OPTIMAL_SCALE = 0.75f;
  private readonly Vector2 minResolution = new Vector2(678f, 418f);
  private float currentScale;
  private Vector2 initialReferenceResolution;
  public CanvasScaler CanvasScaler;

  public event Action<float> OnScaleChanged;

  private void Awake()
  {
    this.initialReferenceResolution = this.minResolution;
    this.currentScale = float.MinValue;
  }

  internal void SetScale(float scaleValue)
  {
    if ((double) this.currentScale == (double) scaleValue)
      return;
    this.currentScale = scaleValue;
    this.CanvasScaler.referenceResolution = this.initialReferenceResolution * (2f - this.currentScale);
    this.StartCoroutine(this.EventFireScale());
  }

  private IEnumerator EventFireScale()
  {
    yield return (object) new WaitForEndOfFrame();
    Action<float> onScaleChanged = this.OnScaleChanged;
    if (onScaleChanged != null)
      onScaleChanged(this.currentScale);
  }

  internal void ScaleIn() => this.SetScale(Mathf.Clamp(this.currentScale + 0.25f, -2f, 1.5f));

  internal void ScaleOut() => this.SetScale(Mathf.Clamp(this.currentScale - 0.25f, -2f, 1.5f));

  internal string GetReadableScale()
  {
    return ((float) (100.0 - (double) ((0.75f - this.currentScale) / Mathf.Abs(-2.75f)) * 100.0)).ToString("0") + "%";
  }

  internal float GetScale() => this.currentScale;
}

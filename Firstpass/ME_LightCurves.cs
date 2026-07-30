// Decompiled with JetBrains decompiler
// Type: ME_LightCurves
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class ME_LightCurves : MonoBehaviour
{
  public AnimationCurve LightCurve = AnimationCurve.EaseInOut(0.0f, 0.0f, 1f, 1f);
  public float GraphTimeMultiplier = 1f;
  public float GraphIntensityMultiplier = 1f;
  public bool IsLoop;
  private bool canUpdate;
  private float startTime;
  private Light lightSource;

  private void Awake()
  {
    this.lightSource = this.GetComponent<Light>();
    this.lightSource.intensity = this.LightCurve.Evaluate(0.0f);
  }

  private void OnEnable()
  {
    this.startTime = Time.time;
    this.canUpdate = true;
  }

  private void Update()
  {
    float num = Time.time - this.startTime;
    if (this.canUpdate)
      this.lightSource.intensity = this.LightCurve.Evaluate(num / this.GraphTimeMultiplier) * this.GraphIntensityMultiplier;
    if ((double) num < (double) this.GraphTimeMultiplier)
      return;
    if (this.IsLoop)
      this.startTime = Time.time;
    else
      this.canUpdate = false;
  }
}

// Decompiled with JetBrains decompiler
// Type: HurtFlashEffect
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
public class HurtFlashEffect : MonoBehaviour
{
  private const int DefaultFlashCount = 3;
  public int flashCount = 3;
  public Color flashColor = Color.white;
  [Range(0.008333334f, 0.06666667f)]
  public float interval = 0.0166666675f;
  public string fillPhaseProperty = "_FillPhase";
  public string fillColorProperty = "_FillColor";
  private MaterialPropertyBlock mpb;
  private MeshRenderer meshRenderer;

  public void Flash()
  {
    if (this.mpb == null)
      this.mpb = new MaterialPropertyBlock();
    if ((Object) this.meshRenderer == (Object) null)
      this.meshRenderer = this.GetComponent<MeshRenderer>();
    this.meshRenderer.GetPropertyBlock(this.mpb);
    this.StartCoroutine(this.FlashRoutine());
  }

  private IEnumerator FlashRoutine()
  {
    if (this.flashCount < 0)
      this.flashCount = 3;
    int fillPhase = Shader.PropertyToID(this.fillPhaseProperty);
    int fillColor = Shader.PropertyToID(this.fillColorProperty);
    WaitForSeconds wait = new WaitForSeconds(this.interval);
    for (int i = 0; i < this.flashCount; ++i)
    {
      this.mpb.SetColor(fillColor, this.flashColor);
      this.mpb.SetFloat(fillPhase, 1f);
      this.meshRenderer.SetPropertyBlock(this.mpb);
      yield return (object) wait;
      this.mpb.SetFloat(fillPhase, 0.0f);
      this.meshRenderer.SetPropertyBlock(this.mpb);
      yield return (object) wait;
    }
    yield return (object) null;
  }
}

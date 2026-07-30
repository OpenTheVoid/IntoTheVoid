// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.SkeletonGhostRenderer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Modules;

public class SkeletonGhostRenderer : MonoBehaviour
{
  private static readonly Color32 TransparentBlack = new Color32((byte) 0, (byte) 0, (byte) 0, (byte) 0);
  private const string colorPropertyName = "_Color";
  private float fadeSpeed = 10f;
  private Color32 startColor;
  private MeshFilter meshFilter;
  private MeshRenderer meshRenderer;
  private MaterialPropertyBlock mpb;
  private int colorId;

  private void Awake()
  {
    this.meshRenderer = this.gameObject.AddComponent<MeshRenderer>();
    this.meshFilter = this.gameObject.AddComponent<MeshFilter>();
    this.colorId = Shader.PropertyToID("_Color");
    this.mpb = new MaterialPropertyBlock();
  }

  public void Initialize(
    Mesh mesh,
    Material[] materials,
    Color32 color,
    bool additive,
    float speed,
    int sortingLayerID,
    int sortingOrder)
  {
    this.StopAllCoroutines();
    this.gameObject.SetActive(true);
    this.meshRenderer.sharedMaterials = materials;
    this.meshRenderer.sortingLayerID = sortingLayerID;
    this.meshRenderer.sortingOrder = sortingOrder;
    this.meshFilter.sharedMesh = Object.Instantiate<Mesh>(mesh);
    this.startColor = color;
    this.mpb.SetColor(this.colorId, (Color) color);
    this.meshRenderer.SetPropertyBlock(this.mpb);
    this.fadeSpeed = speed;
    if (additive)
      this.StartCoroutine(this.FadeAdditive());
    else
      this.StartCoroutine(this.Fade());
  }

  private IEnumerator Fade()
  {
    SkeletonGhostRenderer skeletonGhostRenderer = this;
    Color32 startColor = skeletonGhostRenderer.startColor;
    Color32 black = SkeletonGhostRenderer.TransparentBlack;
    float t = 1f;
    for (float hardTimeLimit = 5f; (double) hardTimeLimit > 0.0; hardTimeLimit -= Time.deltaTime)
    {
      Color32 color32 = Color32.Lerp(black, skeletonGhostRenderer.startColor, t);
      skeletonGhostRenderer.mpb.SetColor(skeletonGhostRenderer.colorId, (Color) color32);
      skeletonGhostRenderer.meshRenderer.SetPropertyBlock(skeletonGhostRenderer.mpb);
      t = Mathf.Lerp(t, 0.0f, Time.deltaTime * skeletonGhostRenderer.fadeSpeed);
      if ((double) t > 0.0)
        yield return (object) null;
      else
        break;
    }
    Object.Destroy((Object) skeletonGhostRenderer.meshFilter.sharedMesh);
    skeletonGhostRenderer.gameObject.SetActive(false);
  }

  private IEnumerator FadeAdditive()
  {
    SkeletonGhostRenderer skeletonGhostRenderer = this;
    Color32 startColor = skeletonGhostRenderer.startColor;
    Color32 black = SkeletonGhostRenderer.TransparentBlack;
    float t = 1f;
    for (float hardTimeLimit = 5f; (double) hardTimeLimit > 0.0; hardTimeLimit -= Time.deltaTime)
    {
      Color32 color32 = Color32.Lerp(black, skeletonGhostRenderer.startColor, t);
      skeletonGhostRenderer.mpb.SetColor(skeletonGhostRenderer.colorId, (Color) color32);
      skeletonGhostRenderer.meshRenderer.SetPropertyBlock(skeletonGhostRenderer.mpb);
      t = Mathf.Lerp(t, 0.0f, Time.deltaTime * skeletonGhostRenderer.fadeSpeed);
      if ((double) t > 0.0)
        yield return (object) null;
      else
        break;
    }
    Object.Destroy((Object) skeletonGhostRenderer.meshFilter.sharedMesh);
    skeletonGhostRenderer.gameObject.SetActive(false);
  }

  public void Cleanup()
  {
    if ((Object) this.meshFilter != (Object) null && (Object) this.meshFilter.sharedMesh != (Object) null)
      Object.Destroy((Object) this.meshFilter.sharedMesh);
    Object.Destroy((Object) this.gameObject);
  }
}

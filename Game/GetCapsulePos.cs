// Decompiled with JetBrains decompiler
// Type: GetCapsulePos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetCapsulePos : MonoBehaviour
{
  [Range(1f, 5f)]
  public float ClipIntensity = 1f;
  [Range(0.0f, 5f)]
  public float ClipDist;
  private Material[] materials;
  private CapsuleCollider capsuleCollider;
  private List<Material> meshRendersMats;
  private BeUnit _beUnit;
  private static readonly int CapsulePosC = Shader.PropertyToID("_CapsulePosC");
  private static readonly int CapsulePosH = Shader.PropertyToID("_CapsulePosH");
  private static readonly int CapsulePosF = Shader.PropertyToID("_CapsulePosF");
  private static readonly int Intensity = Shader.PropertyToID("_ClipIntensity");
  private static readonly int Dist = Shader.PropertyToID("_ClipDist");
  private MaterialPropertyBlock _block;
  private Transform _mainCam;
  private List<Renderer> _renderers;
  private Transform _renderParent;
  private int rate = 1;
  private int count;

  private Transform renderParent
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this._renderParent)
      {
        Transform renderObjParent = Singleton<CharacterManager>.instance?.GetRenderObjParent(this.transform);
        this._renderParent = (bool) (UnityEngine.Object) renderObjParent ? renderObjParent.transform : (Transform) null;
      }
      return this._renderParent;
    }
  }

  public void SetBeUnit(BeUnit beUnit) => this._beUnit = beUnit;

  private void Start()
  {
    this.capsuleCollider = this.GetComponentInChildren<CapsuleCollider>();
    this._block = new MaterialPropertyBlock();
    Camera main = Camera.main;
    if (!((UnityEngine.Object) main != (UnityEngine.Object) null))
      return;
    this._mainCam = main.transform;
  }

  public void RefreshRenderers()
  {
    if (!(bool) (UnityEngine.Object) this.renderParent)
      return;
    if (this._renderers == null)
      this._renderers = new List<Renderer>(this.renderParent.transform.childCount);
    this._renderers.Clear();
    this._renderParent.GetComponentsInChildren<Renderer>(true, this._renderers);
  }

  private float GetDistance(Vector3 cameraPos, Vector3 center, Vector3 localPos)
  {
    return Mathf.Min(Vector3.Distance(cameraPos, center - localPos), Mathf.Min(Vector3.Distance(cameraPos, center * 2f + localPos), Vector3.Distance(cameraPos, center + localPos)));
  }

  private void TickLogic()
  {
    BeUnit beUnit = this._beUnit;
    // ISSUE: explicit non-virtual call
    if ((beUnit != null ? ((beUnit.LFlag).HasFlag((Enum) StateFlag.BlockInputCamera) ? 1 : 0) : 1) != 0)
      return;
    this.SetMaterial();
  }

  private void SetMaterial()
  {
    if ((UnityEngine.Object) this.renderParent == (UnityEngine.Object) null || this._renderers == null)
    {
      LogManager.LogError($"@wsy [GetCapsulePos] => cannot find render parent for unit:{this._beUnit?.ExcelID}");
    }
    else
    {
      if ((UnityEngine.Object) this._mainCam == (UnityEngine.Object) null)
      {
        Camera main = Camera.main;
        if ((UnityEngine.Object) main != (UnityEngine.Object) null)
          this._mainCam = main.transform;
      }
      if ((UnityEngine.Object) this._mainCam == (UnityEngine.Object) null)
        return;
      float distance = this.GetDistance(this._mainCam.position, this.capsuleCollider.center, this.transform.position);
      foreach (Renderer renderer in this._renderers)
      {
        if ((bool) (UnityEngine.Object) renderer)
        {
          renderer.GetPropertyBlock(this._block);
          this._block.SetFloat(GetCapsulePos.CapsulePosC, distance);
          this._block.SetFloat(GetCapsulePos.Intensity, this.ClipIntensity);
          this._block.SetFloat(GetCapsulePos.Dist, this.ClipDist);
          renderer.SetPropertyBlock(this._block);
        }
      }
    }
  }

  private void UpdateRate()
  {
    float num = Vector3.Distance(this.transform.position with
    {
      y = 0.0f
    }, ((UnityEngine.Object) this._mainCam != (UnityEngine.Object) null ? this._mainCam.position : ((UnityEngine.Object) Camera.main != (UnityEngine.Object) null ? Camera.main.transform.position : Vector3.zero)) with
    {
      y = 0.0f
    });
    if ((double) num > 2.0)
      this.rate = 5;
    else if ((double) num > 1.0)
      this.rate = 3;
    else if ((double) num > 0.8)
      this.rate = 2;
    else
      this.rate = 1;
  }

  private void LateUpdate()
  {
    ++this.count;
    if (this.count < this.rate)
      return;
    this.count = 0;
    if ((UnityEngine.Object) Camera.main == (UnityEngine.Object) null && (UnityEngine.Object) this._mainCam == (UnityEngine.Object) null)
      return;
    this.UpdateRate();
    this.TickLogic();
  }

  private void OnDestroy()
  {
    this._renderParent = (Transform) null;
    this._block?.Clear();
    this._block = (MaterialPropertyBlock) null;
    this._renderers?.Clear();
    this._mainCam = (Transform) null;
  }
}

// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.RectDepth
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.InputSystem;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (RectTransform))]
[AddComponentMenu("Hex UI/Animation/Rect Depth")]
public class RectDepth : MonoBehaviour
{
  [Header("Settings")]
  [SerializeField]
  [Range(0.05f, 1f)]
  private float smoothness = 0.25f;
  [SerializeField]
  [Range(0.5f, 10f)]
  private float multiplier = 2f;
  [SerializeField]
  [Range(1f, 2f)]
  private float maxRectScale = 1f;
  [Header("Resources")]
  [SerializeField]
  private RectTransform targetRect;
  private Canvas m_targetCanvas;
  private Camera m_targetCamera;
  private Vector2 mousePos;

  private Canvas targetCanvas
  {
    get
    {
      if ((Object) this.m_targetCanvas == (Object) null)
        this.m_targetCanvas = this.targetRect.GetComponentInParent<Canvas>();
      return this.m_targetCanvas;
    }
  }

  private Camera targetCamera
  {
    get
    {
      if ((Object) this.m_targetCamera == (Object) null)
        this.m_targetCamera = GameEntry.Lua.GetUICamera();
      return this.m_targetCamera;
    }
  }

  private bool isValid
  {
    get
    {
      return (Object) this.targetCamera != (Object) null && (Object) this.targetCanvas != (Object) null;
    }
  }

  private void Awake()
  {
    if ((Object) this.targetRect == (Object) null)
      this.targetRect = this.GetComponent<RectTransform>();
    this.targetRect.transform.localScale = new Vector3(this.maxRectScale, this.maxRectScale, this.maxRectScale);
  }

  private void OnEnable() => this.targetRect.anchoredPosition = new Vector2(0.0f, 0.0f);

  private void Update()
  {
    if (!this.isValid)
      return;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(this.targetCanvas.transform as RectTransform, Mouse.current.position.ReadValue(), this.targetCamera, out this.mousePos);
    this.targetRect.anchoredPosition = Vector2.Lerp(this.targetRect.anchoredPosition, (Vector2) (this.targetCanvas.transform.TransformPoint((Vector3) this.mousePos) * this.multiplier), this.smoothness / (this.multiplier * 4f));
  }
}

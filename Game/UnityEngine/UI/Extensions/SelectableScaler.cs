// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.SelectableScaler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Selectable Scalar")]
[RequireComponent(typeof (Button))]
public class SelectableScaler : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler
{
  public AnimationCurve animCurve;
  [Tooltip("Animation speed multiplier")]
  public float speed = 1f;
  private Vector3 initScale;
  public Transform target;
  private Selectable selectable;

  public Selectable Target
  {
    get
    {
      if ((Object) this.selectable == (Object) null)
        this.selectable = this.GetComponent<Selectable>();
      return this.selectable;
    }
  }

  private void Awake()
  {
    if ((Object) this.target == (Object) null)
      this.target = this.transform;
    this.initScale = this.target.localScale;
  }

  private void OnEnable() => this.target.localScale = this.initScale;

  public void OnPointerDown(PointerEventData eventData)
  {
    if ((Object) this.Target != (Object) null && !this.Target.interactable)
      return;
    this.StopCoroutine("ScaleOUT");
    this.StartCoroutine("ScaleIN");
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    if ((Object) this.Target != (Object) null && !this.Target.interactable)
      return;
    this.StopCoroutine("ScaleIN");
    this.StartCoroutine("ScaleOUT");
  }

  private IEnumerator ScaleIN()
  {
    if (this.animCurve.keys.Length != 0)
    {
      this.target.localScale = this.initScale;
      float t = 0.0f;
      float maxT = this.animCurve.keys[this.animCurve.length - 1].time;
      while ((double) t < (double) maxT)
      {
        t += this.speed * Time.unscaledDeltaTime;
        this.target.localScale = Vector3.one * this.animCurve.Evaluate(t);
        yield return (object) null;
      }
    }
  }

  private IEnumerator ScaleOUT()
  {
    SelectableScaler selectableScaler = this;
    if (selectableScaler.animCurve.keys.Length != 0)
    {
      float t = 0.0f;
      float maxT = selectableScaler.animCurve.keys[selectableScaler.animCurve.length - 1].time;
      while ((double) t < (double) maxT)
      {
        t += selectableScaler.speed * Time.unscaledDeltaTime;
        selectableScaler.target.localScale = Vector3.one * selectableScaler.animCurve.Evaluate(maxT - t);
        yield return (object) null;
      }
      selectableScaler.transform.localScale = selectableScaler.initScale;
    }
  }
}

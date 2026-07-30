// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.HexagonContainerItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (CanvasGroup))]
public class HexagonContainerItem : MonoBehaviour
{
  [HideInInspector]
  public HexagonContainer container;
  private CanvasGroup cg;
  private Vector3 defaultScale = new Vector3(1f, 1f, 1f);

  private void Awake()
  {
    this.defaultScale = this.transform.localScale;
    this.cg = this.GetComponent<CanvasGroup>();
    this.cg.alpha = 0.0f;
  }

  private void OnDisable()
  {
    if (this.container.playOnce && this.container.isPlayedOnce)
    {
      this.cg.alpha = 1f;
      this.transform.localScale = this.defaultScale;
    }
    else
    {
      this.cg.alpha = 0.0f;
      this.transform.localScale = new Vector3(0.0f, 0.0f, 0.0f);
    }
  }

  public void Process(float time)
  {
    if (!this.gameObject.activeInHierarchy)
      return;
    this.StartCoroutine(this.ProcessHexagonScale(time));
  }

  private IEnumerator ProcessHexagonScale(float time)
  {
    HexagonContainerItem hexagonContainerItem = this;
    hexagonContainerItem.transform.localScale = new Vector3(0.0f, 0.0f, 0.0f);
    if (hexagonContainerItem.container.updateMode == HexagonContainer.UpdateMode.DeltaTime)
      yield return (object) new WaitForSeconds(time);
    else
      yield return (object) new WaitForSecondsRealtime(time);
    float elapsedTime = 0.0f;
    float startingPoint = 0.0f;
    bool fadeStarted = false;
    while ((double) elapsedTime < 1.0)
    {
      float num = Mathf.Lerp(startingPoint, hexagonContainerItem.defaultScale.x, hexagonContainerItem.container.animationCurve.Evaluate(elapsedTime));
      hexagonContainerItem.transform.localScale = new Vector3(num, num, num);
      if ((double) hexagonContainerItem.transform.localScale.x > (double) hexagonContainerItem.container.fadeAfterScale && !fadeStarted)
      {
        fadeStarted = true;
        hexagonContainerItem.StartCoroutine("ProcessHexagonFade");
      }
      if (hexagonContainerItem.container.updateMode == HexagonContainer.UpdateMode.DeltaTime)
        elapsedTime += Time.deltaTime * hexagonContainerItem.container.curveSpeed;
      else
        elapsedTime += Time.unscaledDeltaTime * hexagonContainerItem.container.curveSpeed;
      yield return (object) null;
    }
    hexagonContainerItem.transform.localScale = hexagonContainerItem.defaultScale;
  }

  private IEnumerator ProcessHexagonFade()
  {
    this.cg.alpha = 0.0f;
    while ((double) this.cg.alpha < 0.99000000953674316)
    {
      if (this.container.updateMode == HexagonContainer.UpdateMode.DeltaTime)
        this.cg.alpha += Time.deltaTime * this.container.fadeSpeed;
      else
        this.cg.alpha += Time.unscaledDeltaTime * this.container.fadeSpeed;
      yield return (object) null;
    }
    this.cg.alpha = 1f;
  }
}

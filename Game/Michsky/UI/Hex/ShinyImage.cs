// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ShinyImage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[AddComponentMenu("Hex UI/Animation/Shiny Image")]
public class ShinyImage : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private RectTransform targetRect;
  [SerializeField]
  private RectTransform parentRect;
  [Header("Animation")]
  [SerializeField]
  [Range(0.0f, 4f)]
  private float delay = 0.25f;
  [SerializeField]
  [Range(0.25f, 4f)]
  private float animationSpeed = 1f;
  [SerializeField]
  private AnimationCurve animationCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });

  private void OnEnable() => this.StartShiny();

  public void StartShiny()
  {
    this.gameObject.SetActive(true);
    if ((Object) this.targetRect == (Object) null)
      this.targetRect = this.GetComponent<RectTransform>();
    if ((Object) this.parentRect == (Object) null)
      this.parentRect = this.transform.parent.GetComponent<RectTransform>();
    this.StopCoroutine("ShinyAnimation");
    this.StartCoroutine("ShinyAnimation");
  }

  private IEnumerator ShinyAnimation()
  {
    ShinyImage shinyImage = this;
    float elapsedTime = 0.0f;
    Vector2 startPos = new Vector2(-shinyImage.parentRect.sizeDelta.x, shinyImage.targetRect.anchoredPosition.y);
    Vector2 endPos = new Vector2(shinyImage.parentRect.sizeDelta.x, shinyImage.targetRect.anchoredPosition.y);
    shinyImage.targetRect.anchoredPosition = startPos;
    while ((double) shinyImage.targetRect.anchoredPosition.x < (double) endPos.x - 0.10000000149011612)
    {
      elapsedTime += Time.unscaledDeltaTime;
      shinyImage.targetRect.anchoredPosition = new Vector2(Mathf.Lerp(startPos.x, endPos.x, shinyImage.animationCurve.Evaluate(elapsedTime * shinyImage.animationSpeed)), shinyImage.targetRect.anchoredPosition.y);
      yield return (object) null;
    }
    shinyImage.targetRect.anchoredPosition = endPos;
    if ((double) shinyImage.delay == 0.0)
      shinyImage.StartCoroutine(nameof (ShinyAnimation));
    else
      shinyImage.StartCoroutine("ShinyAnimationDelay");
  }

  private IEnumerator ShinyAnimationDelay()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    ShinyImage shinyImage = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      shinyImage.StartCoroutine("ShinyAnimation");
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSecondsRealtime(shinyImage.delay);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}

// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ScrollRectTweener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (ScrollRect))]
[AddComponentMenu("UI/Extensions/ScrollRectTweener")]
public class ScrollRectTweener : MonoBehaviour, IDragHandler, IEventSystemHandler
{
  private ScrollRect scrollRect;
  private Vector2 startPos;
  private Vector2 targetPos;
  private bool wasHorizontal;
  private bool wasVertical;
  public float moveSpeed = 5000f;
  public bool disableDragWhileTweening;

  private void Awake()
  {
    this.scrollRect = this.GetComponent<ScrollRect>();
    this.wasHorizontal = this.scrollRect.horizontal;
    this.wasVertical = this.scrollRect.vertical;
  }

  public void ScrollHorizontal(float normalizedX)
  {
    this.Scroll(new Vector2(normalizedX, this.scrollRect.verticalNormalizedPosition));
  }

  public void ScrollHorizontal(float normalizedX, float duration)
  {
    this.Scroll(new Vector2(normalizedX, this.scrollRect.verticalNormalizedPosition), duration);
  }

  public void ScrollVertical(float normalizedY)
  {
    this.Scroll(new Vector2(this.scrollRect.horizontalNormalizedPosition, normalizedY));
  }

  public void ScrollVertical(float normalizedY, float duration)
  {
    this.Scroll(new Vector2(this.scrollRect.horizontalNormalizedPosition, normalizedY), duration);
  }

  public void Scroll(Vector2 normalizedPos)
  {
    this.Scroll(normalizedPos, this.GetScrollDuration(normalizedPos));
  }

  private float GetScrollDuration(Vector2 normalizedPos)
  {
    return Vector2.Distance(this.DeNormalize(this.GetCurrentPos()), this.DeNormalize(normalizedPos)) / this.moveSpeed;
  }

  private Vector2 DeNormalize(Vector2 normalizedPos)
  {
    return new Vector2(normalizedPos.x * this.scrollRect.content.rect.width, normalizedPos.y * this.scrollRect.content.rect.height);
  }

  private Vector2 GetCurrentPos()
  {
    return new Vector2(this.scrollRect.horizontalNormalizedPosition, this.scrollRect.verticalNormalizedPosition);
  }

  public void Scroll(Vector2 normalizedPos, float duration)
  {
    this.startPos = this.GetCurrentPos();
    this.targetPos = normalizedPos;
    if (this.disableDragWhileTweening)
      this.LockScrollability();
    this.StopAllCoroutines();
    this.StartCoroutine(this.DoMove(duration));
  }

  private IEnumerator DoMove(float duration)
  {
    if ((double) duration >= 0.05000000074505806)
    {
      Vector2 posOffset = this.targetPos - this.startPos;
      float currentTime = 0.0f;
      while ((double) currentTime < (double) duration)
      {
        currentTime += Time.deltaTime;
        this.scrollRect.normalizedPosition = this.EaseVector(currentTime, this.startPos, posOffset, duration);
        yield return (object) null;
      }
      this.scrollRect.normalizedPosition = this.targetPos;
      if (this.disableDragWhileTweening)
        this.RestoreScrollability();
    }
  }

  public Vector2 EaseVector(
    float currentTime,
    Vector2 startValue,
    Vector2 changeInValue,
    float duration)
  {
    return new Vector2(changeInValue.x * Mathf.Sin((float) ((double) currentTime / (double) duration * 1.5707963705062866)) + startValue.x, changeInValue.y * Mathf.Sin((float) ((double) currentTime / (double) duration * 1.5707963705062866)) + startValue.y);
  }

  public void OnDrag(PointerEventData eventData)
  {
    if (this.disableDragWhileTweening)
      return;
    this.StopScroll();
  }

  private void StopScroll()
  {
    this.StopAllCoroutines();
    if (!this.disableDragWhileTweening)
      return;
    this.RestoreScrollability();
  }

  private void LockScrollability()
  {
    this.scrollRect.horizontal = false;
    this.scrollRect.vertical = false;
  }

  private void RestoreScrollability()
  {
    this.scrollRect.horizontal = this.wasHorizontal;
    this.scrollRect.vertical = this.wasVertical;
  }
}

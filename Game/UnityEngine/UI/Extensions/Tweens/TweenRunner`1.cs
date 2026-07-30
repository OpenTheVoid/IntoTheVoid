// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.Tweens.TweenRunner`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;

#nullable disable
namespace UnityEngine.UI.Extensions.Tweens;

internal class TweenRunner<T> where T : struct, ITweenValue
{
  protected MonoBehaviour m_CoroutineContainer;
  protected IEnumerator m_Tween;

  private static IEnumerator Start(T tweenInfo)
  {
    if (tweenInfo.ValidTarget())
    {
      float elapsedTime = 0.0f;
      while ((double) elapsedTime < (double) tweenInfo.duration)
      {
        elapsedTime += tweenInfo.ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
        tweenInfo.TweenValue(Mathf.Clamp01(elapsedTime / tweenInfo.duration));
        yield return (object) null;
      }
      tweenInfo.TweenValue(1f);
      tweenInfo.Finished();
    }
  }

  public void Init(MonoBehaviour coroutineContainer)
  {
    this.m_CoroutineContainer = coroutineContainer;
  }

  public void StartTween(T info)
  {
    if ((Object) this.m_CoroutineContainer == (Object) null)
    {
      Debug.LogWarning((object) "Coroutine container not configured... did you forget to call Init?");
    }
    else
    {
      if (this.m_Tween != null)
      {
        this.m_CoroutineContainer.StopCoroutine(this.m_Tween);
        this.m_Tween = (IEnumerator) null;
      }
      if (!this.m_CoroutineContainer.gameObject.activeInHierarchy)
      {
        info.TweenValue(1f);
      }
      else
      {
        this.m_Tween = TweenRunner<T>.Start(info);
        this.m_CoroutineContainer.StartCoroutine(this.m_Tween);
      }
    }
  }
}

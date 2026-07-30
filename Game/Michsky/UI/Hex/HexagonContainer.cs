// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.HexagonContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

public class HexagonContainer : MonoBehaviour
{
  [Header("Animation")]
  public AnimationCurve animationCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  [Range(0.5f, 10f)]
  public float curveSpeed = 1f;
  [Tooltip("Add a delay on enable for the animation process.")]
  [Range(0.0f, 5f)]
  public float animationDelay;
  [Header("Fading")]
  [Tooltip("Start fade-in transition after the specified transform scale (between 0-1).")]
  [Range(0.0f, 0.99f)]
  public float fadeAfterScale = 0.6f;
  [Range(0.1f, 10f)]
  public float fadeSpeed = 5f;
  [Header("Settings")]
  public HexagonContainer.UpdateMode updateMode;
  [Tooltip("Add a cooldown before skipping to the next hexagon item.")]
  [Range(0.0f, 1f)]
  public float itemCooldown = 0.1f;
  [Tooltip("Play the animation only once.")]
  public bool playOnce;
  private List<HexagonContainerItem> cachedItems = new List<HexagonContainerItem>();
  [HideInInspector]
  public bool isPlayedOnce;

  private void Awake()
  {
    foreach (Component component in this.transform)
    {
      HexagonContainerItem hexagonContainerItem = component.gameObject.AddComponent<HexagonContainerItem>();
      hexagonContainerItem.container = this;
      this.cachedItems.Add(hexagonContainerItem);
    }
  }

  private void OnEnable() => this.Animate();

  public void Animate()
  {
    if (this.playOnce && this.isPlayedOnce)
      return;
    this.StopAllCoroutines();
    this.StartCoroutine(this.AnimateHelper());
  }

  private IEnumerator AnimateHelper()
  {
    if (this.updateMode == HexagonContainer.UpdateMode.DeltaTime)
      yield return (object) new WaitForSeconds(this.animationDelay);
    else
      yield return (object) new WaitForSecondsRealtime(this.animationDelay);
    float time = 0.0f;
    if (this.cachedItems.Count > 0)
    {
      foreach (HexagonContainerItem cachedItem in this.cachedItems)
      {
        cachedItem.Process(time);
        time += this.itemCooldown;
      }
    }
    this.isPlayedOnce = true;
  }

  public enum UpdateMode
  {
    DeltaTime,
    UnscaledTime,
  }
}

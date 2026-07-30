// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.TextTimeCounter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (TextMeshProUGUI))]
[AddComponentMenu("Hex UI/Misc/Text Time Counter")]
public class TextTimeCounter : MonoBehaviour
{
  private TextMeshProUGUI tmpText;
  private RectTransform tmpRect;
  private int minutes;
  private float seconds;

  private void OnEnable()
  {
    if ((Object) this.tmpText == (Object) null)
      this.tmpText = this.GetComponent<TextMeshProUGUI>();
    if ((Object) this.tmpRect == (Object) null)
      this.tmpRect = this.tmpText.GetComponent<RectTransform>();
    this.ResetTimer();
  }

  public void ResetTimer()
  {
    this.minutes = 0;
    this.seconds = 0.0f;
    this.tmpText.text = "0:00";
    this.StopCoroutine("Count");
    this.StartCoroutine("Count");
  }

  private IEnumerator Count()
  {
    while (true)
    {
      if ((double) this.seconds == 60.0)
      {
        this.seconds = 0.0f;
        ++this.minutes;
      }
      if ((double) this.seconds < 10.0)
        this.tmpText.text = $"{this.minutes.ToString()}:0{this.seconds.ToString("F0")}";
      else
        this.tmpText.text = $"{this.minutes.ToString()}:{this.seconds.ToString("F0")}";
      LayoutRebuilder.ForceRebuildLayoutImmediate(this.tmpRect);
      ++this.seconds;
      yield return (object) new WaitForSeconds(1f);
    }
  }
}

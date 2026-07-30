// Decompiled with JetBrains decompiler
// Type: MyInk.ScrollTextDisplay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace MyInk;

public class ScrollTextDisplay : MyTextDisplay
{
  public ScrollRect _ScrollRect;

  protected override void Awake()
  {
    base.Awake();
    if (!(bool) (UnityEngine.Object) this._ScrollRect)
      return;
    this._SetCharCallBack = new Action<int>(this.SetScrollView);
  }

  protected override void OnComplete() => base.OnComplete();

  private void SetScrollView(int index)
  {
    if (index <= 0)
      return;
    float num1 = this.m_textUI.preferredHeight / (float) this.m_textUI.textInfo.lineCount;
    float num2 = (float) (int) Math.Round((double) (this._ScrollRect.viewport.rect.height / num1));
    if ((double) num2 >= (double) (this.m_textUI.textInfo.characterInfo[index - 1].lineNumber + 1))
    {
      this._ScrollRect.verticalNormalizedPosition = 1f;
    }
    else
    {
      TMP_CharacterInfo tmpCharacterInfo = this.m_textUI.textInfo.characterInfo[index - 1];
      ref TMP_LineInfo local = ref this.m_textUI.textInfo.lineInfo[tmpCharacterInfo.lineNumber];
      this._ScrollRect.verticalNormalizedPosition = 1f;
      this.m_textUI.rectTransform.anchoredPosition += new Vector2(0.0f, ((float) (tmpCharacterInfo.lineNumber + 1) - num2) * num1);
    }
  }
}

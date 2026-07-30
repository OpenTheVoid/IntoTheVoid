// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EffectToText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TMPro;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class EffectToText : EffectToBase
{
  public SharedPString Format;
  private TMP_Text text;

  public override void SafeSetReferenceID(int uid) => this.Format?.SafeSetReferenceID(uid);

  public override EffectToBase Copy()
  {
    EffectToText effectToText = ReferencePool.Acquire<EffectToText>();
    effectToText.Format = this.Format?.Copy();
    return (EffectToBase) effectToText;
  }

  public override void Clear()
  {
    SharedPString format = this.Format;
    if (format == null)
      return;
    ((IReference) format).Release();
  }

  public override void Init(Transform child)
  {
    this.text = child.gameObject.GetComponent<TMP_Text>();
  }

  public override void UnInit() => this.text = (TMP_Text) null;

  public override void Invoke(float value)
  {
    if ((Object) this.text == (Object) null)
      return;
    string str = value.ToString(this.Format?.GetValue() ?? "0");
    if (this.text.text == str)
      return;
    this.text.text = str;
  }
}

// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlStringToTMP
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class EditorControlStringToTMP : EditorControlTo<string>
{
  private TMP_Text m_TMP;

  public override void Init(Transform child)
  {
    if ((Object) child == (Object) null)
      return;
    this.m_TMP = child.GetComponent<TMP_Text>();
  }

  public override void UnInit() => this.m_TMP = (TMP_Text) null;

  public override void Invoke(string value)
  {
    if ((Object) this.m_TMP == (Object) null)
      return;
    this.m_TMP.text = value;
  }
}

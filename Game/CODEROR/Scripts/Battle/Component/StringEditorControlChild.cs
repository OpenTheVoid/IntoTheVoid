// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.StringEditorControlChild
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class StringEditorControlChild : EditorControlChildBase<string>
{
  protected override bool TryGetValue(out string value)
  {
    if (!this.From.TryGetValue(out value) || this.m_OldValue == value)
      return false;
    this.m_OldValue = value;
    return true;
  }
}

// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.LogicAndCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class LogicAndCond : EditorControlFromCharacterBoolCondBase
{
  public EditorControlFrom<bool>[] Cond;

  public override void Init()
  {
    if (this.Cond == null)
      return;
    for (int index = 0; index < this.Cond.Length; ++index)
    {
      EditorControlFrom<bool> editorControlFrom = this.Cond[index];
      if (editorControlFrom is EditorControlFromCharacterBoolCondBase characterBoolCondBase)
        characterBoolCondBase.SetCharacter(this._characterUnit);
      editorControlFrom?.Init();
    }
  }

  public override bool TryGetValue(out bool value)
  {
    value = this.Cond == null || this.Cond._invoke();
    return true;
  }
}

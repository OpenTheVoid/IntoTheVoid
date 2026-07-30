// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlFromCharacter`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public abstract class EditorControlFromCharacter<T> : EditorControlFrom<T>
{
  protected CharacterUnit _characterUnit;

  public void SetCharacter(CharacterUnit characterUnit) => this._characterUnit = characterUnit;
}

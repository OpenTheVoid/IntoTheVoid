// Decompiled with JetBrains decompiler
// Type: Modify_CharaInvisible
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class Modify_CharaInvisible : Modify_BInvisible
{
  private CharacterUnit charaUnit;

  public void Init(CharacterUnit beUnit)
  {
    this.Init((BeUnit) beUnit);
    this.charaUnit = beUnit;
  }

  public override void Dispose() => ReferencePool.Release((IReference) this);

  public override void Clear()
  {
    base.Clear();
    this.charaUnit = (CharacterUnit) null;
  }
}

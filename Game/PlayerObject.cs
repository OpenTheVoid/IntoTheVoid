// Decompiled with JetBrains decompiler
// Type: PlayerObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class PlayerObject : CharacterObject
{
  protected override void BindBeUnit(object userData)
  {
    this.beUnit = (CharacterUnit) (userData as PlayerUnit);
    if (this.beUnit == null)
      return;
    this.beUnit.beObject = (CharacterObject) this;
  }
}

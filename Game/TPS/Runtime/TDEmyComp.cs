// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TDEmyComp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class TDEmyComp : IEnemyComponent
{
  public int tdSeekRootGroupUID { get; private set; }

  public int currentMoveIndex { get; private set; }

  public TDEmyComp(int rootID)
  {
    this.tdSeekRootGroupUID = rootID;
    this.currentMoveIndex = 0;
  }

  public void SetMoveIndex(int index) => this.currentMoveIndex = index;

  public void Dispose() => this.tdSeekRootGroupUID = this.currentMoveIndex = 0;
}

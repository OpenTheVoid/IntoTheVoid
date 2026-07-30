// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventMachineGun
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Mathematics;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventMachineGun : IGameEvent
{
  private int index;
  private int _maxCount;
  private bool _loop;

  public override string GameEventTag => nameof (GameEventMachineGun);

  public int CurIndex => this.GetCurIndex();

  public int Center => (int) math.floor((float) (this._maxCount / 2));

  public void Invoke(int maxCount, bool loop)
  {
    this._loop = loop;
    ++this.index;
    this._maxCount = maxCount;
  }

  private int GetCurIndex()
  {
    if (!this._loop)
      return this.index % this._maxCount;
    if (this._maxCount == 0)
      return 0;
    return this.index / this._maxCount % 2 == 0 ? this.index % this._maxCount : this._maxCount - this.index % this._maxCount;
  }

  public override void Init(BaseUnit baseUnit) => this.index = -1;

  public override void UnInit()
  {
  }
}

// Decompiled with JetBrains decompiler
// Type: CondInRoomIDChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CondInRoomIDChecker : ConditionBase
{
  public CondInRoomIDChecker.Operator TheOperator;
  public SharedPInt CheckValue;

  public override void EditorInit() => this.CheckValue = SharedPInt.Acquire();

  public override void OnAwake(int uid) => this.CheckValue?.SafeSetReferenceID(uid);

  public override void Clear()
  {
    SharedPInt checkValue = this.CheckValue;
    if (checkValue == null)
      return;
    ((IReference) checkValue).Release();
  }

  public override bool OnCondition()
  {
    int levelId = Singleton<LevelManager>.instance.levelID;
    bool flag;
    switch (this.TheOperator)
    {
      case CondInRoomIDChecker.Operator.等于:
        flag = levelId == this.CheckValue.Value;
        break;
      case CondInRoomIDChecker.Operator.不等于:
        flag = levelId != this.CheckValue.Value;
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }

  public override IConditionComponent Copy()
  {
    CondInRoomIDChecker condInRoomIdChecker = ReferencePool.Acquire<CondInRoomIDChecker>();
    condInRoomIdChecker.CheckValue = this.CheckValue?.Copy();
    return (IConditionComponent) condInRoomIdChecker;
  }

  public enum Operator
  {
    等于,
    不等于,
  }
}

// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.LocalPlayerByCreatorPredict
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class LocalPlayerByCreatorPredict : IBeUnitPredict
{
  public SharedPBeUnit BeUnit;

  protected override bool _invoke(BeUnit unit)
  {
    BeUnit beUnit = this.BeUnit?.GetValue();
    if (beUnit == null)
    {
      LogManager.LogError("筛选器 判断单位的玩家标记是否一致，用于对比的单位为空");
      return false;
    }
    switch (unit)
    {
      case AlliedUnit _:
      case CharacterUnit _:
        return !Singleton<RoomManagerDemo>.instance.isInMultiplayer || beUnit.OriginalCreator.UID == unit.UID;
      default:
        return false;
    }
  }

  public override void Clear() => this.BeUnit?.Clear();

  public override void SafeSetReferenceID(int uid) => this.BeUnit?.SafeSetReferenceID(uid);

  public override IBeUnitPredict Copy()
  {
    LocalPlayerByCreatorPredict byCreatorPredict = ReferencePool.Acquire<LocalPlayerByCreatorPredict>();
    byCreatorPredict.m_Reverse = this.m_Reverse;
    byCreatorPredict.BeUnit = this.BeUnit?.Copy();
    return (IBeUnitPredict) byCreatorPredict;
  }
}

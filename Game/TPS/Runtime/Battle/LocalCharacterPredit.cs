// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.LocalCharacterPredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle;

public class LocalCharacterPredit : IBeUnitPredict
{
  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IBeUnitPredict Copy()
  {
    LocalCharacterPredit localCharacterPredit = ReferencePool.Acquire<LocalCharacterPredit>();
    localCharacterPredit.m_Reverse = this.m_Reverse;
    return (IBeUnitPredict) localCharacterPredit;
  }

  protected override bool _invoke(BeUnit unit)
  {
    if ((Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || Singleton<RoomManagerDemo>.instance.IsInTown) && unit.IsNetworkedPlayer())
      return false;
    foreach (BaseUnit baseUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
    {
      if (baseUnit.UID == unit.UID)
        return true;
    }
    return false;
  }

  public override void Clear()
  {
  }
}

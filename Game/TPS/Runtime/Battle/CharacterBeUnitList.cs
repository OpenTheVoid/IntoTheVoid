// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CharacterBeUnitList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle;

public class CharacterBeUnitList : 
  ICommonBeUnitList,
  IDynamicParams<ICommonBeUnitList>,
  IDynamicReference,
  IDynamicCopy<ICommonBeUnitList>,
  IReference,
  IDynamicEditorInit
{
  public bool Invoke(ref List<BeUnit> list)
  {
    if (list == null)
      return false;
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      IReadOnlyList<CharacterUnit> allCharacter = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetAllCharacter();
      list.AddRange((IEnumerable<BeUnit>) allCharacter);
      return true;
    }
    if (Singleton<RoomManagerDemo>.instance.IsInTown)
    {
      list.Add((BeUnit) Singleton<CharacterManager>.GetInstance().Character);
      IReadOnlyList<CharacterUnit> allCharacter = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetAllCharacter();
      list.AddRange((IEnumerable<BeUnit>) allCharacter);
      return true;
    }
    list.AddRange((IEnumerable<BeUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnitAsBeUnit());
    return true;
  }

  public void SafeSetReferenceID(int id)
  {
  }

  public ICommonBeUnitList Copy()
  {
    return (ICommonBeUnitList) ReferencePool.Acquire<CharacterBeUnitList>();
  }

  public void Clear()
  {
  }

  public void EditorInit()
  {
  }
}

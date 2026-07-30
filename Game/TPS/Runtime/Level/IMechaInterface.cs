// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.IMechaInterface
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.Lua;

#nullable disable
namespace TPS.RunTime.Level;

public interface IMechaInterface
{
  int mechaCount { get; }

  int GetMechaID();

  bool calculateAttr { get; }

  bool GetMechaCharaByID(int id, out int charaID);

  bool GetMechaByCharacterID(int characterID, out ItemData itemData);

  bool GetMechaData(out ItemData mechaData);

  ItemData[] GetAllMecha();

  void Dispose();
}

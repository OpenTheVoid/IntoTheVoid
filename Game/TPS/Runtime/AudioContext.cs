// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AudioContext
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Map;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public struct AudioContext
{
  public int ObjectID;
  public int FrameID;
  public int DynamicsID;
  public int NetworkID;
  public int SkillIndex;
  public int Index;
  public int MagazineIndex;
  public string CharacterName;
  public string KnotName;
  public TPSData.SurfaceType? SurfaceType;
  public TPSData.MaterialType? MaterialType;

  public string GetFrameIndex()
  {
    if (this.FrameID != 0)
      return $"{this.FrameID % 1000:D3}";
    return this.DynamicsID != 0 ? $"{this.DynamicsID % 1000:D3}" : AudioResAsset.GetCharacterUnit(this.ObjectID, this.NetworkID)?.GetFrameSkillIndex() ?? "000";
  }

  public string GetWeaponIndex()
  {
    return this.DynamicsID != 0 ? $"{this.DynamicsID % 1000:D3}" : AudioResAsset.GetCharacterUnit(this.ObjectID, this.NetworkID)?.GetWeaponSkillIndex() ?? "000";
  }

  public string GetWeaponType()
  {
    if (this.ObjectID == 0)
      return "";
    CharacterUnit characterUnit = AudioResAsset.GetCharacterUnit(this.ObjectID, this.NetworkID);
    if (characterUnit != null)
      return characterUnit.GetWeaponAudioType();
    CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(this.ObjectID);
    if ((characterSht != null ? (characterSht.WeaponType != 0 ? 1 : 0) : 1) != 0)
      return characterSht.WeaponType.ToString();
    LogManager.LogError($"@策划 [播放音效组件] 无法获取武器类型 {this.ObjectID}");
    return "";
  }

  public string GetEnemySkillIndex()
  {
    if (this.DynamicsID != 0)
      return $"{this.DynamicsID:D2}";
    LogManager.LogError($"@策划 [播放音效组件] EnemySkillIndex 不能为0 {this.ObjectID}");
    return "00";
  }

  public string GetRoomID()
  {
    return Singleton<MapManager>.instance.activeRoom?.roomSht?.ID.ToString() ?? "0";
  }
}

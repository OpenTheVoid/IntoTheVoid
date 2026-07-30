// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TempCharacterUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class TempCharacterUnit : SelfUnit
{
  public CharacterPreinstallSht charaPreinstallSht { get; private set; }

  public override int AttrCharaID => this.charaPreinstallSht.ID;

  public override void OnInit()
  {
    this.charaPreinstallSht = Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(Singleton<LevelManager>.instance.GetPreCharacter(this.ExcelID).PreinstallID);
    if (this.charaPreinstallSht == null)
      LogManager.LogError($"@重大Bug 该角色不是临时角色 id={this.ExcelID}!!!!!!!");
    else
      base.OnInit();
  }

  protected override void InitFrameData()
  {
    int frameShtID;
    int frameItemID;
    int frameRank;
    if (Singleton<FriendlyUnitAttributeService>.instance.GetUnitFrameData(Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this), out frameShtID, out frameItemID, out frameRank, out int _, FriendCampUnitType.TempCharacter))
      this.frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameShtID);
    if (this.frameSht == null)
    {
      LogManager.LogError($"@策划 人物ID={this.characterSht.ID}没有找到对应的战甲数据");
    }
    else
    {
      this.frameID = this.frameSht.ID;
      this.frameItemID = frameItemID;
      this.frameRank = frameRank;
    }
  }

  protected override void InitWeaponData()
  {
    int weaponID;
    int weaponSeqID;
    int weaponItemID;
    int weaponRank;
    Singleton<FriendlyUnitAttributeService>.instance.GetUnitWeaponData(Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this), out weaponID, out weaponSeqID, out weaponItemID, out int _, out weaponRank, FriendCampUnitType.TempCharacter);
    this.WeaponID = weaponID;
    this.WeaponRank = weaponRank;
    this.WeaponIndex = weaponSeqID;
    this.WeaponItemID = weaponItemID;
    this.weaponSht = Singleton<ExcelDataLoader>.GetInstance().Get<WeaponSht>(this.WeaponID);
    WeaponSht weaponSht1 = this.weaponSht;
    this.weaponElementFlagDmg = weaponSht1 != null ? ((IEnumerable<float>) weaponSht1.WeaponElementFlagDmg).Sum() : 0.0f;
    WeaponSht weaponSht2 = this.weaponSht;
    this.WeaponIsSniper = weaponSht2 != null && ((IEnumerable<ModType>) weaponSht2.ModType).Contains<ModType>(ModType.Sniper);
    WeaponSht weaponSht3 = this.weaponSht;
    this.WeaponAudioType = weaponSht3 != null ? weaponSht3.WeaponAudioType : ModType.Null;
  }

  protected override void InitModData()
  {
    this.weaponMods = new List<Tuple<ModSht, int>>();
    this.frameMods = new List<Tuple<ModSht, int>>();
    this.allMods = new List<Tuple<ModSht, int>>();
    ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this);
    Singleton<FriendlyUnitAttributeService>.instance.GetWeaponMod(itemDataByCharacter, this.weaponMods, FriendCampUnitType.TempCharacter);
    Singleton<FriendlyUnitAttributeService>.instance.GetFrameMod(itemDataByCharacter, this.frameMods, FriendCampUnitType.TempCharacter);
    this.allMods = this.weaponMods.Concat<Tuple<ModSht, int>>((IEnumerable<Tuple<ModSht, int>>) this.frameMods).ToList<Tuple<ModSht, int>>();
  }

  public override void InitAttr()
  {
    this.InitAttr<CharacterAttr>();
    this.beObject.SyncAttrToAbility();
  }
}

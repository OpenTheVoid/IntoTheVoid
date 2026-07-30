// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TempMechaUnit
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

public class TempMechaUnit : SelfUnit
{
  public CharacterPreinstallSht mechaPreinstallSht { get; private set; }

  public override int AttrCharaID => this.mechaPreinstallSht.ID;

  public override void OnInit()
  {
    this.mechaPreinstallSht = Singleton<LevelManager>.instance.levelMechaData.GetPreinstallShtByTempCharacterID(this.ExcelID);
    if (this.mechaPreinstallSht == null)
      LogManager.LogError($"@Bug 该角色不是临时机甲 id={this.ExcelID}!!!!!!!");
    else
      base.OnInit();
  }

  protected override void InitModData()
  {
    this.weaponMods = new List<Tuple<ModSht, int>>();
    this.frameMods = new List<Tuple<ModSht, int>>();
    this.allMods = new List<Tuple<ModSht, int>>();
    ItemData itemData;
    Singleton<LevelManager>.instance.levelMechaData.GetMechaData(out itemData);
    Singleton<FriendlyUnitAttributeService>.instance.GetWeaponMod(itemData, this.weaponMods, FriendCampUnitType.TempCharacter);
    Singleton<FriendlyUnitAttributeService>.instance.GetFrameMod(itemData, this.frameMods, FriendCampUnitType.TempCharacter);
    this.allMods = this.weaponMods.Concat<Tuple<ModSht, int>>((IEnumerable<Tuple<ModSht, int>>) this.frameMods).ToList<Tuple<ModSht, int>>();
  }

  public override void InitAttr()
  {
    this.InitAttr<CharacterAttr>();
    this.beObject.SyncAttrToAbility();
  }
}

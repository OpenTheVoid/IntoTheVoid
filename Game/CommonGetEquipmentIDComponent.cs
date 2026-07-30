// Decompiled with JetBrains decompiler
// Type: CommonGetEquipmentIDComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonGetEquipmentIDComponent : CommonComponentBase
{
  public SharedPBeUnit inputUnit;
  public SharedPInt R_ID;

  public override void EditorInit() => this.R_ID = SharedPInt.Acquire();

  public override void OnAwake(int uid)
  {
    this.inputUnit?.SafeSetReferenceID(uid);
    this.R_ID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetEquipmentIDComponent equipmentIdComponent = ReferencePool.Acquire<CommonGetEquipmentIDComponent>();
    equipmentIdComponent.inputUnit = this.inputUnit?.Copy();
    equipmentIdComponent.R_ID = this.R_ID?.Copy();
    return (IComponent) equipmentIdComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit inputUnit = this.inputUnit;
    if (inputUnit != null)
      ((IReference) inputUnit).Release();
    SharedPInt rId = this.R_ID;
    if (rId == null)
      return;
    ((IReference) rId).Release();
  }

  public override bool OnEnter()
  {
    this.R_ID?.SetValue(0);
    if (!((this.inputUnit?.Value ?? this.Caster) is CharacterUnit characterUnit))
    {
      LogManager.LogError($"@策划 【通用获取战甲ID】无效的单位类型 (配置ID: {this.OwnerExcelID})");
      return false;
    }
    this.R_ID?.SetValue(characterUnit.frameID);
    return true;
  }

  public override bool OnExit() => true;
}

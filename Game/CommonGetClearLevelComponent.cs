// Decompiled with JetBrains decompiler
// Type: CommonGetClearLevelComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonGetClearLevelComponent : CommonComponentBase
{
  public SharedPBool R_IsClear;
  public SharedPInt LevelID;

  public override void OnAwake(int uid)
  {
    this.R_IsClear?.SafeSetReferenceID(uid);
    this.LevelID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetClearLevelComponent clearLevelComponent = ReferencePool.Acquire<CommonGetClearLevelComponent>();
    clearLevelComponent.R_IsClear = this.R_IsClear?.Copy();
    clearLevelComponent.LevelID = this.LevelID?.Copy();
    return (IComponent) clearLevelComponent;
  }

  public override void Clear()
  {
    SharedPBool rIsClear = this.R_IsClear;
    if (rIsClear != null)
      ((IReference) rIsClear).Release();
    SharedPInt levelId = this.LevelID;
    if (levelId == null)
      return;
    ((IReference) levelId).Release();
  }

  public override bool OnEnter()
  {
    if (this.LevelID == null || this.LevelID.Value <= 0)
    {
      LogManager.LogError("通用组件CommonGetClearLevelComponent配置错误, LevelID不正确>>>>>>>>>>>>");
      return false;
    }
    this.R_IsClear.SetValue(GameEntry.Lua.GetLevelClear(this.LevelID.Value));
    return true;
  }

  public override bool OnExit() => true;
}

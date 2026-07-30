// Decompiled with JetBrains decompiler
// Type: CommonChangeCharacterFrame
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.Lua;
using TPS.RunTime;

#nullable disable
public class CommonChangeCharacterFrame : CommonComponentBase
{
  public SharedPInt FrameID;
  public SharedPInt PreinstallID;

  public override void OnAwake(int uid)
  {
    this.FrameID?.SafeSetReferenceID(uid);
    this.PreinstallID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonChangeCharacterFrame changeCharacterFrame = ReferencePool.Acquire<CommonChangeCharacterFrame>();
    changeCharacterFrame.FrameID = this.FrameID?.Copy();
    changeCharacterFrame.PreinstallID = this.PreinstallID?.Copy();
    return (IComponent) changeCharacterFrame;
  }

  public override void Clear()
  {
    SharedPInt frameId = this.FrameID;
    if (frameId != null)
      ((IReference) frameId).Release();
    SharedPInt preinstallId = this.PreinstallID;
    if (preinstallId == null)
      return;
    ((IReference) preinstallId).Release();
  }

  public override bool OnEnter()
  {
    int characterId = Singleton<CharacterManager>.instance.characterID;
    ItemData preCharacter = Singleton<LevelManager>.instance.GetPreCharacter(characterId);
    SharedPInt sharedPint = preCharacter != null ? this.PreinstallID : this.FrameID;
    if (sharedPint == null)
    {
      LogManager.LogError($"{this.Self.ExcelID} FrameID == null");
      return false;
    }
    if (preCharacter == null)
      Singleton<TeamManager>.GetInstance().ReplaceCharacterFrame(characterId, sharedPint.Value);
    else
      Singleton<TeamManager>.GetInstance().ReplacePreinstallCharaFrame(characterId, sharedPint.Value);
    return true;
  }

  public override bool OnExit() => true;
}

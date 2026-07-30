// Decompiled with JetBrains decompiler
// Type: CommonSetScreenEfxComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Map;

#nullable disable
public class CommonSetScreenEfxComponent : CommonComponentBase
{
  public SharedPInt EfxID;

  public override void EditorInit() => this.EfxID = SharedPInt.Acquire();

  public override void OnAwake(int uid) => this.EfxID?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonSetScreenEfxComponent screenEfxComponent = ReferencePool.Acquire<CommonSetScreenEfxComponent>();
    screenEfxComponent.EfxID = this.EfxID?.Copy();
    return (IComponent) screenEfxComponent;
  }

  public override void Clear()
  {
    SharedPInt efxId = this.EfxID;
    if (efxId == null)
      return;
    ((IReference) efxId).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt efxId = this.EfxID;
    if ((efxId != null ? (efxId.Value > 0 ? 1 : 0) : 0) == 0 || Singleton<MapManager>.instance.activeRoom == null)
      return false;
    Singleton<MapManager>.instance.activeRoom.SetRoomScreenEfx(this.EfxID.Value);
    return true;
  }

  public override bool OnExit() => true;
}

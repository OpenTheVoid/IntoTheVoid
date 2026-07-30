// Decompiled with JetBrains decompiler
// Type: CommonChangeFogPrefab
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Map;

#nullable disable
public class CommonChangeFogPrefab : CommonComponentBase
{
  public SharedPInt FogID;
  public SharedPBool ResetFog;

  public override void OnAwake(int uid)
  {
    this.FogID?.SafeSetReferenceID(uid);
    this.ResetFog?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonChangeFogPrefab commonChangeFogPrefab = ReferencePool.Acquire<CommonChangeFogPrefab>();
    commonChangeFogPrefab.FogID = this.FogID?.Copy();
    commonChangeFogPrefab.ResetFog = this.ResetFog?.Copy();
    return (IComponent) commonChangeFogPrefab;
  }

  public override void Clear()
  {
    SharedPInt fogId = this.FogID;
    if (fogId != null)
      ((IReference) fogId).Release();
    SharedPBool resetFog = this.ResetFog;
    if (resetFog == null)
      return;
    ((IReference) resetFog).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt fogId = this.FogID;
    if ((fogId != null ? (fogId.Value > 0 ? 1 : 0) : 0) != 0)
      Singleton<MapManager>.GetInstance().activeRoom?.RefreshFog(this.FogID.Value);
    SharedPBool resetFog = this.ResetFog;
    if ((resetFog != null ? (resetFog.Value ? 1 : 0) : 0) != 0)
      Singleton<MapManager>.GetInstance().activeRoom?.ResetFog();
    return true;
  }

  public override bool OnExit() => true;
}

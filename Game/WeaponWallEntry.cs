// Decompiled with JetBrains decompiler
// Type: WeaponWallEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class WeaponWallEntry : MonoBehaviour
{
  [SerializeField]
  private GameObject goBuildSystem;
  [SerializeField]
  private Transform showWeaponGridRoot;
  [SerializeField]
  private Camera camera;
  [SerializeField]
  private Transform lockRoot;

  private void Awake()
  {
    Singleton<WeaponWallManager>.GetInstance().OnEnterWeaponWall(this.transform, this.goBuildSystem, this.showWeaponGridRoot, this.camera, this.lockRoot);
  }

  private void OnDestroy() => Singleton<WeaponWallManager>.GetInstance().OnExitWeaponWall();
}

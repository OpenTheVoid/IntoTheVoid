// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ItemAssist.ShieldProjectile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Items.Actions;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.ItemAssist;

public class ShieldProjectile : MagicProjectile
{
  private int Hp = 5;

  public new void Initialize(
    Vector3 velocity,
    Vector3 torque,
    GameObject originator,
    MagicItem magicItem,
    uint castID)
  {
    this.isTrigger = false;
    this.Initialize(velocity, torque, originator);
  }

  protected override void OnCollision(RaycastHit? hit)
  {
    base.OnCollision(hit);
    if (!hit.HasValue || hit.Value.transform.gameObject.layer == LayerManager.MovingPlatform)
      return;
    Debug.LogError((object) ("11111111111111111=" + hit.Value.transform.gameObject.name));
    this.Hp -= 2;
    if (this.Hp > 0)
      return;
    Object.Destroy((Object) this.gameObject);
    this.m_GameObject = (GameObject) null;
  }

  private void ReturnToObjectPool() => ObjectPoolBase.Destroy(this.m_GameObject);
}

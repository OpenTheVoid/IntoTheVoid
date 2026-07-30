// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameLayerManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class GameLayerManager
{
  private static bool HasLayer(LayerEnum layerEnum, LayerEnum target) => (layerEnum & target) != 0;

  private static bool HasLayerMask(LayerMask layerMask, LayerMask target)
  {
    return (layerMask.value & 1 << (int) target) != 0;
  }

  public static LayerMask ToLayer(LayerEnum layerEnum)
  {
    LayerMask layer = new LayerMask();
    if (GameLayerManager.HasLayer(layerEnum, LayerEnum.MovingPlatform))
      layer = (LayerMask) ((int) layer | 1 << LayerManager.MovingPlatform);
    if (GameLayerManager.HasLayer(layerEnum, LayerEnum.Character))
      layer = (LayerMask) ((int) layer | 1 << LayerManager.Character | 1 << LayerManager.NeutralHostility);
    if (GameLayerManager.HasLayer(layerEnum, LayerEnum.SubCharacter))
      layer = (LayerMask) ((int) layer | 1 << LayerManager.SubCharacter);
    if (GameLayerManager.HasLayer(layerEnum, LayerEnum.Enemy))
      layer = (LayerMask) ((int) layer | 1 << LayerManager.Enemy | 1 << LayerManager.NeutralHostility);
    if (GameLayerManager.HasLayer(layerEnum, LayerEnum.Wall))
      layer = (LayerMask) ((int) layer | 1 << LayerManager.Wall);
    if (GameLayerManager.HasLayer(layerEnum, LayerEnum.AirWall))
      layer = (LayerMask) ((int) layer | 1 << LayerManager.AirWall);
    if (GameLayerManager.HasLayer(layerEnum, LayerEnum.InteractiveObject))
      layer = (LayerMask) ((int) layer | 1 << LayerManager.InteractiveObject | 1 << LayerManager.Neutral);
    if (GameLayerManager.HasLayer(layerEnum, LayerEnum.Visual))
      layer = (LayerMask) ((int) layer | 1 << LayerManager.VisualEffect | 1 << LayerManager.CamEffect);
    if (GameLayerManager.HasLayer(layerEnum, LayerEnum.Bullet))
      layer = (LayerMask) ((int) layer | 1 << LayerManager.SelfBullet);
    if (GameLayerManager.HasLayer(layerEnum, LayerEnum.BeUnitObstacle))
      layer = (LayerMask) ((int) layer | 1 << LayerManager.Ignore);
    if (GameLayerManager.HasLayer(layerEnum, LayerEnum.FlyGround))
      layer = (LayerMask) ((int) layer | 1 << LayerManager.DropLayer);
    GameLayerManager.HasLayer(layerEnum, LayerEnum.BulletObstacle);
    return layer;
  }

  public static LayerEnum LayerMaskToEnums(LayerMask layerMark)
  {
    LayerEnum enums = LayerEnum.None;
    if (GameLayerManager.HasLayerMask(layerMark, (LayerMask) LayerManager.MovingPlatform))
      enums |= LayerEnum.MovingPlatform;
    if (GameLayerManager.HasLayerMask(layerMark, (LayerMask) LayerManager.Character))
      enums |= LayerEnum.Character;
    if (GameLayerManager.HasLayerMask(layerMark, (LayerMask) LayerManager.SubCharacter))
      enums |= LayerEnum.SubCharacter;
    if (GameLayerManager.HasLayerMask(layerMark, (LayerMask) LayerManager.Enemy))
      enums |= LayerEnum.Enemy;
    if (GameLayerManager.HasLayerMask(layerMark, (LayerMask) LayerManager.Wall))
      enums |= LayerEnum.Wall;
    if (GameLayerManager.HasLayerMask(layerMark, (LayerMask) LayerManager.InteractiveObject))
      enums |= LayerEnum.InteractiveObject;
    if (GameLayerManager.HasLayerMask(layerMark, (LayerMask) LayerManager.VisualEffect))
      enums |= LayerEnum.Visual;
    if (GameLayerManager.HasLayerMask(layerMark, (LayerMask) LayerManager.CamEffect))
      enums |= LayerEnum.Visual;
    if (GameLayerManager.HasLayerMask(layerMark, (LayerMask) LayerManager.SelfBullet))
      enums |= LayerEnum.Bullet;
    if (GameLayerManager.HasLayerMask(layerMark, (LayerMask) LayerManager.Ignore))
      enums |= LayerEnum.BeUnitObstacle;
    if (GameLayerManager.HasLayerMask(layerMark, (LayerMask) LayerManager.DropLayer))
      enums |= LayerEnum.FlyGround;
    return enums;
  }
}

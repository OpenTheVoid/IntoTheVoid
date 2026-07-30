// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions.ModifyAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Traits;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions;

public class ModifyAttribute : ImpactAction
{
  [Tooltip("The attribute that should be modified")]
  [SerializeField]
  protected AttributeModifier m_AttributeModifier = new AttributeModifier();

  public AttributeModifier AttributeModifier
  {
    get => this.m_AttributeModifier;
    set => this.m_AttributeModifier = value;
  }

  protected override void ImpactInternal(
    uint castID,
    GameObject source,
    GameObject target,
    RaycastHit hit)
  {
    AttributeManager cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<AttributeManager>(target);
    if ((UnityEngine.Object) cachedParentComponent == (UnityEngine.Object) null)
      return;
    AttributeModifier attributeModifier = GenericObjectPool.Get<AttributeModifier>();
    if (!attributeModifier.Initialize(this.m_AttributeModifier, cachedParentComponent))
    {
      GenericObjectPool.Return<AttributeModifier>(attributeModifier);
    }
    else
    {
      attributeModifier.EnableModifier(true);
      if (attributeModifier.AutoUpdating && (double) attributeModifier.AutoUpdateDuration > 0.0)
        Opsive.Shared.Events.EventHandler.RegisterEvent<AttributeModifier, bool>((object) attributeModifier, "OnAttributeModifierAutoUpdateEnable", new Action<AttributeModifier, bool>(this.ModifierAutoUpdateEnabled));
      else
        GenericObjectPool.Return<AttributeModifier>(attributeModifier);
    }
  }

  private void ModifierAutoUpdateEnabled(AttributeModifier attributeModifier, bool enable)
  {
    if (enable)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<AttributeModifier, bool>((object) attributeModifier, "OnAttributeModifierAutoUpdateEnable", new Action<AttributeModifier, bool>(this.ModifierAutoUpdateEnabled));
    GenericObjectPool.Return<AttributeModifier>(attributeModifier);
  }
}

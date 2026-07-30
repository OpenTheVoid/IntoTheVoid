// Decompiled with JetBrains decompiler
// Type: Spine.Unity.BoundingBoxFollower
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

[ExecuteAlways]
public class BoundingBoxFollower : MonoBehaviour
{
  internal static bool DebugMessages = true;
  public SkeletonRenderer skeletonRenderer;
  [SpineSlot("", "skeletonRenderer", true, true, false)]
  public string slotName;
  public bool isTrigger;
  public bool clearStateOnDisable = true;
  private Spine.Slot slot;
  private BoundingBoxAttachment currentAttachment;
  private string currentAttachmentName;
  private PolygonCollider2D currentCollider;
  public readonly Dictionary<BoundingBoxAttachment, PolygonCollider2D> colliderTable = new Dictionary<BoundingBoxAttachment, PolygonCollider2D>();
  public readonly Dictionary<BoundingBoxAttachment, string> nameTable = new Dictionary<BoundingBoxAttachment, string>();

  public Spine.Slot Slot => this.slot;

  public BoundingBoxAttachment CurrentAttachment => this.currentAttachment;

  public string CurrentAttachmentName => this.currentAttachmentName;

  public PolygonCollider2D CurrentCollider => this.currentCollider;

  public bool IsTrigger => this.isTrigger;

  private void Start() => this.Initialize();

  private void OnEnable()
  {
    if ((Object) this.skeletonRenderer != (Object) null)
    {
      this.skeletonRenderer.OnRebuild -= new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRebuild);
      this.skeletonRenderer.OnRebuild += new SkeletonRenderer.SkeletonRendererDelegate(this.HandleRebuild);
    }
    this.Initialize();
  }

  private void HandleRebuild(SkeletonRenderer sr) => this.Initialize();

  public void Initialize(bool overwrite = false)
  {
    if ((Object) this.skeletonRenderer == (Object) null)
      return;
    this.skeletonRenderer.Initialize(false);
    if (string.IsNullOrEmpty(this.slotName) || !overwrite && this.colliderTable.Count > 0 && this.slot != null && this.skeletonRenderer.skeleton == this.slot.Skeleton && this.slotName == this.slot.data.name)
      return;
    this.DisposeColliders();
    Skeleton skeleton = this.skeletonRenderer.skeleton;
    this.slot = skeleton.FindSlot(this.slotName);
    int slotIndex = skeleton.FindSlotIndex(this.slotName);
    if (this.slot == null)
    {
      if (!BoundingBoxFollower.DebugMessages)
        return;
      Debug.LogWarning((object) $"Slot '{this.slotName}' not found for BoundingBoxFollower on '{this.gameObject.name}'. (Previous colliders were disposed.)");
    }
    else
    {
      if (this.gameObject.activeInHierarchy)
      {
        foreach (Skin skin in skeleton.Data.Skins)
          this.AddSkin(skin, slotIndex);
        if (skeleton.skin != null)
          this.AddSkin(skeleton.skin, slotIndex);
      }
      if (!BoundingBoxFollower.DebugMessages || this.colliderTable.Count != 0)
        return;
      if (this.gameObject.activeInHierarchy)
        Debug.LogWarning((object) $"Bounding Box Follower not valid! Slot [{this.slotName}] does not contain any Bounding Box Attachments!");
      else
        Debug.LogWarning((object) "Bounding Box Follower tried to rebuild as a prefab.");
    }
  }

  private void AddSkin(Skin skin, int slotIndex)
  {
    if (skin == null)
      return;
    List<string> names = new List<string>();
    skin.FindNamesForSlot(slotIndex, names);
    foreach (string name in names)
    {
      Attachment attachment = skin.GetAttachment(slotIndex, name);
      BoundingBoxAttachment boundingBoxAttachment = attachment as BoundingBoxAttachment;
      if (BoundingBoxFollower.DebugMessages && attachment != null && boundingBoxAttachment == null)
        Debug.Log((object) ("BoundingBoxFollower tried to follow a slot that contains non-boundingbox attachments: " + this.slotName));
      if (boundingBoxAttachment != null && !this.colliderTable.ContainsKey(boundingBoxAttachment))
      {
        PolygonCollider2D polygonCollider2D = SkeletonUtility.AddBoundingBoxAsComponent(boundingBoxAttachment, this.slot, this.gameObject, this.isTrigger);
        polygonCollider2D.enabled = false;
        polygonCollider2D.hideFlags = HideFlags.NotEditable;
        polygonCollider2D.isTrigger = this.IsTrigger;
        this.colliderTable.Add(boundingBoxAttachment, polygonCollider2D);
        this.nameTable.Add(boundingBoxAttachment, name);
      }
    }
  }

  private void OnDisable()
  {
    if (!this.clearStateOnDisable)
      return;
    this.ClearState();
  }

  public void ClearState()
  {
    if (this.colliderTable != null)
    {
      foreach (Behaviour behaviour in this.colliderTable.Values)
        behaviour.enabled = false;
    }
    this.currentAttachment = (BoundingBoxAttachment) null;
    this.currentAttachmentName = (string) null;
    this.currentCollider = (PolygonCollider2D) null;
  }

  private void DisposeColliders()
  {
    PolygonCollider2D[] components = this.GetComponents<PolygonCollider2D>();
    if (components.Length == 0)
      return;
    if (Application.isEditor)
    {
      if (Application.isPlaying)
      {
        foreach (PolygonCollider2D polygonCollider2D in components)
        {
          if ((Object) polygonCollider2D != (Object) null)
            Object.Destroy((Object) polygonCollider2D);
        }
      }
      else
      {
        foreach (PolygonCollider2D polygonCollider2D in components)
        {
          if ((Object) polygonCollider2D != (Object) null)
            Object.DestroyImmediate((Object) polygonCollider2D);
        }
      }
    }
    else
    {
      foreach (PolygonCollider2D polygonCollider2D in components)
      {
        if ((Object) polygonCollider2D != (Object) null)
          Object.Destroy((Object) polygonCollider2D);
      }
    }
    this.slot = (Spine.Slot) null;
    this.currentAttachment = (BoundingBoxAttachment) null;
    this.currentAttachmentName = (string) null;
    this.currentCollider = (PolygonCollider2D) null;
    this.colliderTable.Clear();
    this.nameTable.Clear();
  }

  private void LateUpdate()
  {
    if (this.slot == null || this.slot.Attachment == this.currentAttachment)
      return;
    this.MatchAttachment(this.slot.Attachment);
  }

  private void MatchAttachment(Attachment attachment)
  {
    BoundingBoxAttachment key = attachment as BoundingBoxAttachment;
    if (BoundingBoxFollower.DebugMessages && attachment != null && key == null)
      Debug.LogWarning((object) "BoundingBoxFollower tried to match a non-boundingbox attachment. It will treat it as null.");
    if ((Object) this.currentCollider != (Object) null)
      this.currentCollider.enabled = false;
    if (key == null)
    {
      this.currentCollider = (PolygonCollider2D) null;
      this.currentAttachment = (BoundingBoxAttachment) null;
      this.currentAttachmentName = (string) null;
    }
    else
    {
      PolygonCollider2D polygonCollider2D;
      this.colliderTable.TryGetValue(key, out polygonCollider2D);
      if ((Object) polygonCollider2D != (Object) null)
      {
        this.currentCollider = polygonCollider2D;
        this.currentCollider.enabled = true;
        this.currentAttachment = key;
        this.currentAttachmentName = this.nameTable[key];
      }
      else
      {
        this.currentCollider = (PolygonCollider2D) null;
        this.currentAttachment = key;
        this.currentAttachmentName = (string) null;
        if (!BoundingBoxFollower.DebugMessages)
          return;
        Debug.LogFormat("Collider for BoundingBoxAttachment named '{0}' was not initialized. It is possibly from a new skin. currentAttachmentName will be null. You may need to call BoundingBoxFollower.Initialize(overwrite: true);", new object[1]
        {
          (object) key.Name
        });
      }
    }
  }
}

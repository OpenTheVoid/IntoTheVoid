// Decompiled with JetBrains decompiler
// Type: ObjectLineLinkData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Game;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class ObjectLineLinkData : ObjectLinkBase
{
  private ObjectLineLinkData.LinkNode _head;
  private ObjectLineLinkData.IRayLink _rayLine;
  private List<int> indexList;

  public override void OnEnter(MultiObjectRayLinkComponent component)
  {
    base.OnEnter(component);
    if (this._head != null)
    {
      LogManager.LogError("已经串联过，无法重置串联");
    }
    else
    {
      ObjectLineLinkData.LinkNode linkNode1 = new ObjectLineLinkData.LinkNode();
      linkNode1.hurtBox = this.beUnits[0];
      this._head = linkNode1;
      this.indexList = this.indexList ?? new List<int>(this.beUnits.Count);
      this.indexList.Clear();
      this.indexList.Capacity = this.beUnits.Count;
      this.indexList.Add(0);
      ObjectLineLinkData.LinkNode linkNode2 = this._head;
      for (int count = this.beUnits.Count; count > 0; --count)
      {
        float num = float.MaxValue;
        int index1 = 0;
        for (int index2 = 1; index2 < this.beUnits.Count; ++index2)
        {
          if ((bool) (UnityEngine.Object) this.beUnits[index2] && !this.indexList.Contains(index2))
          {
            float sqrMagnitude = (this.beUnits[index2].transform.position - linkNode2.hurtBox.transform.position).sqrMagnitude;
            if ((double) sqrMagnitude < (double) num)
            {
              num = sqrMagnitude;
              index1 = index2;
            }
          }
        }
        if (index1 > 0)
        {
          ObjectLineLinkData.LinkNode linkNode3 = new ObjectLineLinkData.LinkNode();
          linkNode3.hurtBox = this.beUnits[index1];
          linkNode3.preLink = linkNode2;
          ObjectLineLinkData.LinkNode linkNode4 = linkNode3;
          linkNode2.nextLink = linkNode4;
          linkNode2 = linkNode2.nextLink;
          this.indexList.Add(index1);
        }
        else
          break;
      }
      switch (this.linkType)
      {
        case RayLinkType.MultiLineRender:
          this._rayLine = (ObjectLineLinkData.IRayLink) new ObjectLineLinkData.Draw_MultiLineRender();
          break;
        case RayLinkType.SingleLineRender:
          this._rayLine = (ObjectLineLinkData.IRayLink) new ObjectLineLinkData.Draw_SingleLineRender();
          break;
        case RayLinkType.BezierLineRender:
          this._rayLine = (ObjectLineLinkData.IRayLink) new ObjectLineLinkData.Draw_BezierLineRender();
          break;
        default:
          this._rayLine = (ObjectLineLinkData.IRayLink) new ObjectLineLinkData.Draw_EffectScaleLine();
          break;
      }
      this.timerHandle = Timing.CallPeriodicallyAwake(this.lifeTime, 0.0f, new Action(this.UpdateLine), new Action(this.lifeDone), MEC.Segment.LateUpdate);
    }
  }

  public override void OnExit()
  {
    while (this._head != null)
      this.Dispose();
    base.OnExit();
  }

  private void Dispose()
  {
    for (ObjectLineLinkData.LinkNode linkNode = this._head; linkNode != null; linkNode = linkNode.nextLink)
    {
      if (!LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) linkNode.nodeEffects))
      {
        foreach (EffectData nodeEffect in linkNode.nodeEffects)
          nodeEffect?.Recycle();
      }
      linkNode.linkEffect?.Recycle();
      this.beUnits?.Remove(linkNode.hurtBox);
      linkNode.linkEffect = (EffectData) null;
      linkNode.nodeEffects?.Clear();
      linkNode.nodeEffects = (List<EffectData>) null;
      linkNode.lineRenderGroup = (LineRendererGroup) null;
    }
    this.beUnits?.Clear();
    this._head = (ObjectLineLinkData.LinkNode) null;
  }

  private void RefreshUtils()
  {
    if (!this.IsRefreshCurrentUnits())
      return;
    ObjectLineLinkData.LinkNode linkNode = new ObjectLineLinkData.LinkNode()
    {
      nextLink = this._head
    };
    this._head.preLink = linkNode;
    ObjectLineLinkData.LinkNode node = this._head;
    while (node != null)
      node = !this.HurtBoxIsValid(node.hurtBox) || !this.curUnits.Contains(node.hurtBox) ? this.ReleaseLinkNode(node) : node.nextLink;
    this._head = linkNode.nextLink;
    this._head.preLink = (ObjectLineLinkData.LinkNode) null;
    foreach (HurtBox curUnit in this.curUnits)
    {
      if ((bool) (UnityEngine.Object) curUnit && !this.beUnits.Contains(curUnit))
        this.InsertNewUnit(curUnit);
    }
  }

  private ObjectLineLinkData.LinkNode ReleaseLinkNode(ObjectLineLinkData.LinkNode node)
  {
    if (this.beUnits.Contains(node.hurtBox))
      this.beUnits.Remove(node.hurtBox);
    List<EffectData> nodeEffects = node.nodeEffects;
    if (!LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) nodeEffects))
    {
      foreach (EffectData effectData in nodeEffects)
        effectData?.Recycle();
    }
    node.linkEffect?.Recycle();
    node.nodeEffects?.Clear();
    node.nodeEffects = (List<EffectData>) null;
    node.linkEffect = (EffectData) null;
    if ((bool) (UnityEngine.Object) node.lineRenderGroup)
    {
      node.lineRenderGroup.Dispose();
      node.lineRenderGroup = (LineRendererGroup) null;
    }
    ObjectLineLinkData.LinkNode nextLink = node.nextLink;
    if (nextLink == null)
      return (ObjectLineLinkData.LinkNode) null;
    nextLink.preLink = node.preLink;
    node.preLink.nextLink = nextLink;
    return nextLink;
  }

  private void InsertNewUnit(HurtBox hurtBox)
  {
    this.beUnits.Add(hurtBox);
    if (this.NodeLength() <= 0)
    {
      ObjectLineLinkData.LinkNode linkNode = new ObjectLineLinkData.LinkNode();
      linkNode.hurtBox = hurtBox;
      this._head = linkNode;
    }
    else
    {
      ObjectLineLinkData.LinkNode linkNode1 = new ObjectLineLinkData.LinkNode();
      linkNode1.hurtBox = hurtBox;
      ObjectLineLinkData.LinkNode linkNode2 = linkNode1;
      ObjectLineLinkData.LinkNode linkNode3 = (ObjectLineLinkData.LinkNode) null;
      ObjectLineLinkData.LinkNode linkNode4 = this._head;
      float num = float.MaxValue;
      for (; linkNode4 != null; linkNode4 = linkNode4.nextLink)
      {
        float sqrMagnitude = (hurtBox.transform.position - linkNode4.hurtBox.transform.position).sqrMagnitude;
        if ((double) sqrMagnitude <= (double) num)
        {
          num = sqrMagnitude;
          linkNode3 = linkNode4;
        }
      }
      if (linkNode3 == null)
        return;
      ObjectLineLinkData.LinkNode nextLink = linkNode3.nextLink;
      linkNode3.nextLink = linkNode2;
      linkNode2.nextLink = nextLink;
      linkNode2.preLink = linkNode3;
      if (nextLink == null)
        return;
      nextLink.preLink = linkNode2;
    }
  }

  private void UpdateLine()
  {
    if (this._head == null || this._head.nextLink == null)
    {
      this._head = (ObjectLineLinkData.LinkNode) null;
      this.Dispose();
    }
    else
    {
      float globalDeltaTime = GameGlobalManager.GlobalDeltaTime;
      this.updateTimer += globalDeltaTime;
      this.refreshTimer += globalDeltaTime;
      if ((double) this.refreshTimer >= (double) this.refreshUnitTime)
      {
        this.refreshTimer = 0.0f;
        this.RefreshUtils();
      }
      if (this._head == null)
        return;
      if (this.NodeLength() <= 1)
      {
        this.Dispose();
      }
      else
      {
        this.RmvInvalidLink();
        if (this.NodeLength() <= 1)
        {
          this.Dispose();
        }
        else
        {
          if ((double) this.updateTimer >= (double) this.dmgInterval)
          {
            this.updateTimer = 0.0f;
            this.CalculateDmg(this._head.hurtBox);
            this.CalculateAttr();
            if (this.repeatNodeEffect)
              this.CreateNodeEffect();
          }
          if (!this.repeatNodeEffect)
            this.CreateNodeEffect();
          this.ReDrawLine();
        }
      }
    }
  }

  private void lifeDone() => this.Dispose();

  private void RmvInvalidLink()
  {
    ObjectLineLinkData.LinkNode linkNode = new ObjectLineLinkData.LinkNode()
    {
      nextLink = this._head
    };
    this._head.preLink = linkNode;
    ObjectLineLinkData.LinkNode node = this._head;
    while (node.nextLink != null)
      node = this.HurtBoxIsValid(node.nextLink.hurtBox) ? node.nextLink : this.ReleaseLinkNode(node);
    this._head = linkNode.nextLink;
    this._head.preLink = (ObjectLineLinkData.LinkNode) null;
  }

  private void ReDrawLine() => this._rayLine?.DrawLine(this);

  private void CreateNodeEffect()
  {
    for (ObjectLineLinkData.LinkNode linkNode = this._head; linkNode != null; linkNode = linkNode.nextLink)
    {
      linkNode.nodeEffects = linkNode.nodeEffects ?? new List<EffectData>();
      GameObject pointObj = linkNode.GetPointObj();
      Vector3 pos = linkNode.GetPos();
      Vector3 scale = this.nodeEffectScale == Vector3.zero ? Vector3.one : this.nodeEffectScale;
      if (LinqExtensions.IsNullOrEmpty<EffectData>((IList<EffectData>) linkNode.nodeEffects) || this.repeatNodeEffect)
      {
        EffectData effect = this.CreateEffect(pos, pointObj, scale, linkNode.hurtBox.gameObject);
        linkNode.nodeEffects.Add(effect);
      }
    }
  }

  private EffectData CreateEffect(
    Vector3 pos,
    GameObject followObj,
    Vector3 scale,
    GameObject parent)
  {
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = this.nodeEffectID,
      Position = pos,
      Rotation = Quaternion.identity,
      Scale = scale,
      Independent = false,
      ForceFollow = true,
      Parent = parent,
      ForceFollowObject = followObj,
      PosOffset = Vector3.zero,
      DurationTime = this.nodeEffectLifeTime,
      FollowRotation = true,
      OriginalCreator = (BeUnit) this.creator
    };
    return Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  public int NodeLength()
  {
    int num = 0;
    for (ObjectLineLinkData.LinkNode linkNode = this._head; linkNode != null; linkNode = linkNode.nextLink)
      ++num;
    return num;
  }

  private class LinkNode : ObjectLinkBase.NodeBase
  {
    public ObjectLineLinkData.LinkNode nextLink;
    public ObjectLineLinkData.LinkNode preLink;
  }

  public interface IRayLink
  {
    bool DrawLine(ObjectLineLinkData data);
  }

  private class Draw_SingleLineRender : ObjectLineLinkData.IRayLink
  {
    public bool DrawLine(ObjectLineLinkData data)
    {
      if (!(bool) (UnityEngine.Object) data._head.lineRenderGroup)
      {
        GameObject pointObj = data._head.GetPointObj();
        Vector3 pos = data._head.GetPos();
        EffectCompose compose = new EffectCompose()
        {
          ExcelID = data.linkEffectID,
          Position = pos,
          Rotation = Quaternion.identity,
          Scale = Vector3.one,
          Independent = false,
          ForceFollow = true,
          Parent = data._head.hurtBox.gameObject,
          ForceFollowObject = pointObj,
          PosOffset = Vector3.zero,
          DurationTime = -1f,
          FollowRotation = false,
          OriginalCreator = (BeUnit) data.creator
        };
        data._head.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));
      }
      else
        this.SingleLingRenderSetPos(data._head.lineRenderGroup, data._head, data.NodeLength());
      return true;

      void CallBack(EffectObject effectObject)
      {
        if (!(bool) (UnityEngine.Object) effectObject)
          return;
        LineRendererGroup component = effectObject.GetComponent<LineRendererGroup>();
        if (!(bool) (UnityEngine.Object) component)
        {
          LogManager.LogError("@策划 LineRender连线 要使用LineRendererGroup");
        }
        else
        {
          data._head.lineRenderGroup = component;
          this.SingleLingRenderSetPos(component, data._head, data.NodeLength());
        }
      }
    }

    private void SingleLingRenderSetPos(
      LineRendererGroup renderGroup,
      ObjectLineLinkData.LinkNode head,
      int count)
    {
      renderGroup.SetPosCount(count);
      int index = 0;
      for (ObjectLineLinkData.LinkNode linkNode = head; linkNode != null; linkNode = linkNode.nextLink)
      {
        renderGroup.SetPos(index, linkNode.GetPos());
        ++index;
      }
    }
  }

  private class Draw_MultiLineRender : ObjectLineLinkData.IRayLink
  {
    public bool DrawLine(ObjectLineLinkData data)
    {
      for (ObjectLineLinkData.LinkNode node = data._head; node.nextLink != null; node = node.nextLink)
      {
        if (!(bool) (UnityEngine.Object) node.lineRenderGroup)
        {
          this.CreateLineRender(node, node.nextLink, data);
        }
        else
        {
          GameObject pointObj1 = node.GetPointObj();
          GameObject pointObj2 = node.nextLink.GetPointObj();
          this.SetLineRendererGroupBolt(node.lineRenderGroup, (ObjectLinkBase) data, pointObj1, pointObj2);
        }
      }
      return true;
    }

    private void CreateLineRender(
      ObjectLineLinkData.LinkNode node,
      ObjectLineLinkData.LinkNode nextNode,
      ObjectLineLinkData data)
    {
      GameObject pointObj = node.GetPointObj();
      Vector3 pos = node.GetPos();
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = data.linkEffectID,
        Position = pos,
        Rotation = Quaternion.identity,
        Scale = Vector3.one,
        Independent = false,
        ForceFollow = true,
        Parent = node.hurtBox.gameObject,
        ForceFollowObject = pointObj,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        FollowRotation = false,
        OriginalCreator = (BeUnit) data.creator
      };
      node.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));

      void CallBack(EffectObject effectObject)
      {
        if (!(bool) (UnityEngine.Object) effectObject)
          return;
        LineRendererGroup component = effectObject.GetComponent<LineRendererGroup>();
        if (!(bool) (UnityEngine.Object) component)
        {
          LogManager.LogError("@策划 LineRender连线 要使用LineRendererGroup");
        }
        else
        {
          node.lineRenderGroup = component;
          component.SetUVRandomOffset();
          this.SetLineRendererGroupBolt(component, (ObjectLinkBase) data, node.GetPointObj(), nextNode.GetPointObj());
        }
      }
    }

    private void SetLineRendererGroupBolt(
      LineRendererGroup lineRenderer,
      ObjectLinkBase linkData,
      GameObject start,
      GameObject end)
    {
      SharedPBool showBolt = linkData.multiLinkCompent.m_ShowBolt;
      if ((showBolt != null ? (showBolt.Value ? 1 : 0) : 0) == 0)
      {
        lineRenderer.SetPosCount(2);
        lineRenderer.SetPos(0, start.transform.position + linkData.startOffset);
        lineRenderer.SetPos(1, end.transform.position);
      }
      else
      {
        SharedPInt boltGenerations = linkData.multiLinkCompent.m_BoltGenerations;
        int generations = boltGenerations != null ? boltGenerations.Value : 1;
        SharedPFloat boltChaosFactor = linkData.multiLinkCompent.m_BoltChaosFactor;
        float chaosFactor = boltChaosFactor != null ? boltChaosFactor.Value : 0.2f;
        SharedPFloat boltDuration = linkData.multiLinkCompent.m_BoltDuration;
        float duration = boltDuration != null ? boltDuration.Value : 1f;
        lineRenderer.SetLightningBolt(start, end, generations, chaosFactor, duration, linkData.startOffset);
      }
    }
  }

  private class Draw_EffectScaleLine : ObjectLineLinkData.IRayLink
  {
    public bool DrawLine(ObjectLineLinkData data)
    {
      for (ObjectLineLinkData.LinkNode node = data._head; node.nextLink != null; node = node.nextLink)
      {
        if (node.linkEffect == null)
        {
          this.CreateEffectLine(node, node.nextLink, data);
        }
        else
        {
          Vector3 pos = node.GetPos();
          Vector3 forward = node.nextLink.GetPos() - pos;
          Quaternion quaternion = Quaternion.LookRotation(forward);
          node.linkEffect.BeObject.transform.rotation = quaternion;
          node.linkEffect.BeObject.transform.SetLocalScaleZ(forward.magnitude);
        }
      }
      return true;
    }

    private void CreateEffectLine(
      ObjectLineLinkData.LinkNode node,
      ObjectLineLinkData.LinkNode nextNode,
      ObjectLineLinkData data)
    {
      GameObject pointObj = node.GetPointObj();
      Vector3 pos = node.GetPos();
      Vector3 dir = nextNode.GetPos() - pos;
      Vector3 vector3 = new Vector3(data.linkEffectScale.x, data.linkEffectScale.y, dir.magnitude);
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = data.linkEffectID,
        Position = pos,
        Rotation = Quaternion.identity,
        Scale = vector3,
        Independent = false,
        ForceFollow = true,
        Parent = node.hurtBox.gameObject,
        ForceFollowObject = pointObj,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        FollowRotation = false,
        OriginalCreator = (BeUnit) data.creator
      };
      node.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));

      void CallBack(EffectObject effectObject)
      {
        if (!(bool) (UnityEngine.Object) effectObject)
          return;
        Quaternion quaternion = Quaternion.LookRotation(dir);
        effectObject.transform.rotation = quaternion;
      }
    }
  }

  private class Draw_BezierLineRender : ObjectLineLinkData.IRayLink
  {
    public bool DrawLine(ObjectLineLinkData data)
    {
      if (data?.indexList == null || data.indexList.Count < 2)
        return false;
      ObjectLineLinkData.LinkNode head = data._head;
      ObjectLineLinkData.LinkNode second = head.nextLink;
      if (head == null || second == null)
        return false;
      if (head.linkEffect == null)
      {
        GameObject pointObj = head.GetPointObj();
        Vector3 pos = head.GetPos();
        EffectCompose compose = new EffectCompose()
        {
          ExcelID = data.linkEffectID,
          Position = pos,
          Rotation = Quaternion.identity,
          Scale = Vector3.one,
          Independent = false,
          ForceFollow = true,
          Parent = head.GetPointObj(),
          ForceFollowObject = pointObj,
          PosOffset = Vector3.zero,
          DurationTime = -1f,
          FollowRotation = false,
          OriginalCreator = (BeUnit) data.creator
        };
        head.linkEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));
      }
      else if ((UnityEngine.Object) head.lineRenderGroup != (UnityEngine.Object) null)
        head.lineRenderGroup.SetBezier(head.GetPointObj(), second.GetPointObj());
      return true;

      void CallBack(EffectObject effectObject)
      {
        if (!(bool) (UnityEngine.Object) effectObject)
          return;
        LineRendererGroup cachedComponent = GameObjectExtensions.GetCachedComponent<LineRendererGroup>(effectObject.gameObject);
        if (!(bool) (UnityEngine.Object) cachedComponent)
        {
          LogManager.LogError("@策划 LineRender连线 要使用LineRendererGroup  " + effectObject.name);
        }
        else
        {
          head.lineRenderGroup = cachedComponent;
          cachedComponent.SetBezier(head.GetPointObj(), second.GetPointObj());
        }
      }
    }
  }
}

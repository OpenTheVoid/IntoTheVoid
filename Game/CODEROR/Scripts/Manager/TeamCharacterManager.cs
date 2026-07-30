// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Manager.TeamCharacterManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Threading;
using TPS.Lua;
using TPS.UI;
using UI.ThreeDimensional;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Manager;

public class TeamCharacterManager : 
  BaseCharacterManager<TeamCharacterManager.TeamLoadRequest, TeamEntityData>
{
  public const int MaxLoadEndCnt = 4;
  public static readonly int TeamLightShaderProperty = Shader.PropertyToID("_TeamViewLight");
  private readonly Dictionary<int, Queue<TeamCharacterManager.TeamLoadRequest>> _loadQueueDic = new Dictionary<int, Queue<TeamCharacterManager.TeamLoadRequest>>();
  private readonly Dictionary<int, TeamCharacterManager.TeamLoadRequest> _loadingRequestMap = new Dictionary<int, TeamCharacterManager.TeamLoadRequest>();
  private readonly Dictionary<int, CancellationTokenSource> _loadTokenMap = new Dictionary<int, CancellationTokenSource>();
  private Dictionary<int, bool> _processingMap = new Dictionary<int, bool>();

  public void RequestSwitchTeam(
    Dictionary<int, TeamUnitData> teamMap,
    Vector3 targetPos,
    Action<TeamCharacterManager.TeamLoadRequest> loadBeforeEvent,
    Action<TeamEntityData> onLoadendEvent,
    Action<string> onErrorEvent = null)
  {
    for (int index = 1; index <= 4; ++index)
    {
      TeamUnitData teamUnitData;
      if (teamMap.TryGetValue(index, out teamUnitData))
      {
        CancellationTokenSource cancellationTokenSource;
        if (this._loadTokenMap.TryGetValue(index, out cancellationTokenSource))
        {
          cancellationTokenSource.Cancel();
          cancellationTokenSource.Dispose();
        }
        this.LoadCharacterByID_WithToken(index, teamUnitData, targetPos, loadBeforeEvent, onLoadendEvent, onErrorEvent);
      }
    }
  }

  public void LoadCharacterByID_WithToken(
    int posIndex,
    TeamUnitData teamUnitData,
    Vector3 position,
    Action<TeamCharacterManager.TeamLoadRequest> onLoadBefore,
    Action<TeamEntityData> onLoaded,
    Action<string> onError = null)
  {
    CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
    this._loadTokenMap[posIndex] = cancellationTokenSource;
    TeamCharacterManager.TeamLoadRequest teamLoadRequest1 = new TeamCharacterManager.TeamLoadRequest();
    teamLoadRequest1.ResID = teamUnitData.resID;
    teamLoadRequest1.PosIndex = posIndex;
    teamLoadRequest1.ParentPosition = position;
    teamLoadRequest1.AnimData = (IUIObject3DAnimInter) teamUnitData.animData;
    teamLoadRequest1.OtherLoadInfo = teamUnitData.asyncData;
    teamLoadRequest1.CallBack = teamUnitData.callBack;
    teamLoadRequest1.OnLoadedBefore = onLoadBefore;
    teamLoadRequest1.OnLoaded = onLoaded;
    teamLoadRequest1.OnError = onError;
    teamLoadRequest1.TokenSource = cancellationTokenSource;
    TeamCharacterManager.TeamLoadRequest teamLoadRequest2 = teamLoadRequest1;
    if (!this._loadQueueDic.ContainsKey(posIndex))
      this._loadQueueDic[posIndex] = new Queue<TeamCharacterManager.TeamLoadRequest>();
    this._loadQueueDic[posIndex].Enqueue(teamLoadRequest2);
    if (this._processingMap.ContainsKey(posIndex))
      return;
    this.ProcessLoadQueue(posIndex);
  }

  protected override TeamEntityData GetOrCreateData(TeamCharacterManager.TeamLoadRequest request)
  {
    TeamEntityData data;
    if (this.DataPool.TryGetValue(request.ResID, out data))
    {
      data.SetLoadData(request.ResID, request.PosIndex, request.ParentPosition, request.AnimData, request.OtherLoadInfo, request.CallBack);
      this.ReferenceCount[request.ResID] = CollectionExtensions.GetValueOrDefault<int, int>((IReadOnlyDictionary<int, int>) this.ReferenceCount, request.ResID, 0) + 1;
      this.LastAccessTime[request.ResID] = Time.time;
      return data;
    }
    TeamEntityData dataInternal = this.GetOrCreateData_Internal(request);
    dataInternal.SetLoadData(request.ResID, request.PosIndex, request.ParentPosition, request.AnimData, request.OtherLoadInfo, request.CallBack);
    this.DataPool[request.ResID] = dataInternal;
    this.ReferenceCount[request.ResID] = 1;
    this.LastAccessTime[request.ResID] = Time.time;
    return dataInternal;
  }

  private TeamEntityData GetOrCreateData_Internal(TeamCharacterManager.TeamLoadRequest request)
  {
    if (request.OtherLoadInfo is CharaWFData)
      return (TeamEntityData) new TeamCharacterData();
    return request.OtherLoadInfo is PetHelpData ? (TeamEntityData) new TeamPetData() : (TeamEntityData) new TeamCharacterData();
  }

  protected override void ReleaseData(int resID, TeamEntityData data)
  {
    data?.Release();
    this.UnmarkCharacterAsDisplayed(resID);
  }

  private async UniTaskVoid ProcessLoadQueue(int posIndex)
  {
    TeamCharacterManager manager = this;
    manager._processingMap[posIndex] = true;
    TeamCharacterManager.TeamLoadRequest currentRequest;
    Queue<TeamCharacterManager.TeamLoadRequest> teamLoadRequestQueue1;
    if (!manager._loadQueueDic.TryGetValue(posIndex, out teamLoadRequestQueue1))
      currentRequest = (TeamCharacterManager.TeamLoadRequest) null;
    else if (teamLoadRequestQueue1.Count == 0)
    {
      currentRequest = (TeamCharacterManager.TeamLoadRequest) null;
    }
    else
    {
      currentRequest = (TeamCharacterManager.TeamLoadRequest) null;
      while (teamLoadRequestQueue1.Count > 0)
      {
        TeamCharacterManager.TeamLoadRequest teamLoadRequest = teamLoadRequestQueue1.Dequeue();
        if (teamLoadRequestQueue1.Count > 0)
        {
          teamLoadRequest.TokenSource?.Cancel();
          Action<string> onError = teamLoadRequest.OnError;
          if (onError != null)
            onError("Cancelled due to newer request");
        }
        else
        {
          currentRequest = teamLoadRequest;
          break;
        }
      }
      if (currentRequest == null)
      {
        currentRequest = (TeamCharacterManager.TeamLoadRequest) null;
      }
      else
      {
        try
        {
          currentRequest.InitData(manager);
          Action<TeamCharacterManager.TeamLoadRequest> onLoadedBefore = currentRequest.OnLoadedBefore;
          if (onLoadedBefore != null)
            onLoadedBefore(currentRequest);
          currentRequest.TeamCharacterData.SetToken(currentRequest.TokenSource.Token);
          currentRequest.TeamCharacterData.StartLoad();
          manager._loadingRequestMap[posIndex] = currentRequest;
          await manager.WaitForCharacterLoadComplete(currentRequest, currentRequest.TokenSource.Token);
          currentRequest = (TeamCharacterManager.TeamLoadRequest) null;
        }
        catch (Exception ex)
        {
          Action<string> onError = currentRequest.OnError;
          if (onError == null)
          {
            currentRequest = (TeamCharacterManager.TeamLoadRequest) null;
          }
          else
          {
            onError("Exception: " + ex.Message);
            currentRequest = (TeamCharacterManager.TeamLoadRequest) null;
          }
        }
        finally
        {
          manager._processingMap.Remove(posIndex);
          manager._loadingRequestMap.Remove(posIndex);
          manager._loadTokenMap.Remove(posIndex);
          Queue<TeamCharacterManager.TeamLoadRequest> teamLoadRequestQueue2;
          if (manager._loadQueueDic.TryGetValue(posIndex, out teamLoadRequestQueue2) && teamLoadRequestQueue2.Count > 0)
            manager.ProcessLoadQueue(posIndex);
        }
      }
    }
  }

  private async UniTask WaitForCharacterLoadComplete(
    TeamCharacterManager.TeamLoadRequest request,
    CancellationToken token)
  {
    TeamCharacterManager characterManager = this;
    TeamEntityData characterData = request.TeamCharacterData;
    float startTime = Time.time;
    while ((double) Time.time - (double) startTime < 10.0)
    {
      if (token.IsCancellationRequested)
      {
        Action<string> onError = request.OnError;
        if (onError == null)
        {
          characterData = (TeamEntityData) null;
          return;
        }
        onError("Load cancelled");
        characterData = (TeamEntityData) null;
        return;
      }
      if ((UnityEngine.Object) characterData.BeObject != (UnityEngine.Object) null && characterData.IsLoadingComplete)
      {
        TeamCharacterManager.TeamLoadRequest teamLoadRequest;
        if (!characterManager._loadingRequestMap.TryGetValue(request.PosIndex, out teamLoadRequest))
        {
          characterData = (TeamEntityData) null;
          return;
        }
        if (teamLoadRequest != request)
        {
          characterData = (TeamEntityData) null;
          return;
        }
        characterManager.LastAccessTime[characterData.ResID] = Time.time;
        characterManager.MarkCharacterAsDisplayed(characterData.ResID);
        Action<TeamEntityData> onLoaded = request.OnLoaded;
        if (onLoaded == null)
        {
          characterData = (TeamEntityData) null;
          return;
        }
        onLoaded(characterData);
        characterData = (TeamEntityData) null;
        return;
      }
      int num = await UniTask.DelayFrame(1, cancellationToken: token);
    }
    Action<string> onError1 = request.OnError;
    if (onError1 == null)
    {
      characterData = (TeamEntityData) null;
    }
    else
    {
      onError1($"Character {characterData.ResID} load timeout");
      characterData = (TeamEntityData) null;
    }
  }

  public override void ClearAll()
  {
    base.ClearAll();
    this.ClearRequestData();
  }

  public void ClearRequestData()
  {
    foreach (KeyValuePair<int, TeamCharacterManager.TeamLoadRequest> loadingRequest in this._loadingRequestMap)
    {
      loadingRequest.Value.TeamCharacterData?.Release();
      loadingRequest.Value.TeamCharacterData?.Recycle();
    }
    this._loadingRequestMap.Clear();
    this._loadQueueDic.Clear();
    this._processingMap.Clear();
    foreach (CancellationTokenSource cancellationTokenSource in this._loadTokenMap.Values)
      cancellationTokenSource?.Cancel();
    this._loadTokenMap.Clear();
  }

  public class TeamLoadRequest : BaseLoadRequest<TeamCharacterManager, TeamEntityData>
  {
    public int PosIndex;
    public Vector3 ParentPosition;
    public TeamEntityData TeamCharacterData;
    public Action<TeamCharacterManager.TeamLoadRequest> OnLoadedBefore;
    public CancellationTokenSource TokenSource;

    public override void InitData(TeamCharacterManager manager)
    {
      this.TeamCharacterData = manager.GetOrCreateData(this);
    }
  }
}

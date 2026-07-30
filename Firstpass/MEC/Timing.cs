// Decompiled with JetBrains decompiler
// Type: MEC.Timing
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

#nullable disable
namespace MEC;

public class Timing : MonoBehaviour
{
  [Tooltip("How quickly the SlowUpdate segment ticks.")]
  public float TimeBetweenSlowUpdateCalls = 0.142857149f;
  [Tooltip("How much data should be sent to the profiler window when it's open.")]
  public DebugInfoType ProfilerDebugAmount;
  [Tooltip("A count of the number of Update coroutines that are currently running.")]
  [Space(12f)]
  public int UpdateCoroutines;
  [Tooltip("A count of the number of FixedUpdate coroutines that are currently running.")]
  public int FixedUpdateCoroutines;
  [Tooltip("A count of the number of LateUpdate coroutines that are currently running.")]
  public int LateUpdateCoroutines;
  [Tooltip("A count of the number of SlowUpdate coroutines that are currently running.")]
  public int SlowUpdateCoroutines;
  [NonSerialized]
  public float localTime;
  [NonSerialized]
  public float deltaTime;
  public static Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>> ReplacementFunction;
  public const float WaitForOneFrame = float.NegativeInfinity;
  private static object _tmpRef;
  private static bool _tmpBool;
  private static CoroutineHandle _tmpHandle;
  private int _currentUpdateFrame;
  private int _currentLateUpdateFrame;
  private int _currentSlowUpdateFrame;
  private int _nextUpdateProcessSlot;
  private int _nextLateUpdateProcessSlot;
  private int _nextFixedUpdateProcessSlot;
  private int _nextSlowUpdateProcessSlot;
  private int _lastUpdateProcessSlot;
  private int _lastLateUpdateProcessSlot;
  private int _lastFixedUpdateProcessSlot;
  private int _lastSlowUpdateProcessSlot;
  private float _lastUpdateTime;
  private float _lastLateUpdateTime;
  private float _lastFixedUpdateTime;
  private float _lastSlowUpdateTime;
  private float _lastSlowUpdateDeltaTime;
  private ushort _framesSinceUpdate;
  private ushort _expansions = 1;
  [SerializeField]
  [HideInInspector]
  private byte _instanceID;
  private readonly Dictionary<CoroutineHandle, HashSet<CoroutineHandle>> _waitingTriggers = new Dictionary<CoroutineHandle, HashSet<CoroutineHandle>>();
  private readonly HashSet<CoroutineHandle> _allWaiting = new HashSet<CoroutineHandle>();
  private readonly Dictionary<CoroutineHandle, Timing.ProcessIndex> _handleToIndex = new Dictionary<CoroutineHandle, Timing.ProcessIndex>();
  private readonly Dictionary<Timing.ProcessIndex, CoroutineHandle> _indexToHandle = new Dictionary<Timing.ProcessIndex, CoroutineHandle>();
  private readonly Dictionary<CoroutineHandle, string> _processTags = new Dictionary<CoroutineHandle, string>();
  private readonly Dictionary<string, HashSet<CoroutineHandle>> _taggedProcesses = new Dictionary<string, HashSet<CoroutineHandle>>();
  private IEnumerator<float>[] UpdateProcesses = new IEnumerator<float>[256 /*0x0100*/];
  private IEnumerator<float>[] LateUpdateProcesses = new IEnumerator<float>[8];
  private IEnumerator<float>[] FixedUpdateProcesses = new IEnumerator<float>[64 /*0x40*/];
  private IEnumerator<float>[] SlowUpdateProcesses = new IEnumerator<float>[64 /*0x40*/];
  private bool[] UpdatePaused = new bool[256 /*0x0100*/];
  private bool[] LateUpdatePaused = new bool[8];
  private bool[] FixedUpdatePaused = new bool[64 /*0x40*/];
  private bool[] SlowUpdatePaused = new bool[64 /*0x40*/];
  private bool[] UpdateHeld = new bool[256 /*0x0100*/];
  private bool[] LateUpdateHeld = new bool[8];
  private bool[] FixedUpdateHeld = new bool[64 /*0x40*/];
  private bool[] SlowUpdateHeld = new bool[64 /*0x40*/];
  private const ushort FramesUntilMaintenance = 64 /*0x40*/;
  private const int ProcessArrayChunkSize = 64 /*0x40*/;
  private const int InitialBufferSizeLarge = 256 /*0x0100*/;
  private const int InitialBufferSizeMedium = 64 /*0x40*/;
  private const int InitialBufferSizeSmall = 8;
  private static Timing[] ActiveInstances = new Timing[16 /*0x10*/];
  private static Timing _instance;

  public static float LocalTime => Timing.Instance.localTime;

  public static float DeltaTime => Timing.Instance.deltaTime;

  public static event Action OnPreExecute;

  public static Thread MainThread { get; private set; }

  public static CoroutineHandle CurrentCoroutine
  {
    get
    {
      CoroutineHandle currentCoroutine;
      for (int index = 0; index < Timing.ActiveInstances.Length; ++index)
      {
        if ((UnityEngine.Object) Timing.ActiveInstances[index] != (UnityEngine.Object) null)
        {
          currentCoroutine = Timing.ActiveInstances[index].currentCoroutine;
          if (currentCoroutine.IsValid)
            return Timing.ActiveInstances[index].currentCoroutine;
        }
      }
      currentCoroutine = new CoroutineHandle();
      return currentCoroutine;
    }
  }

  public CoroutineHandle currentCoroutine { get; private set; }

  public static Timing Instance
  {
    get
    {
      if ((UnityEngine.Object) Timing._instance == (UnityEngine.Object) null || !(bool) (UnityEngine.Object) Timing._instance.gameObject)
      {
        GameObject target = GameObject.Find("Timing Controller");
        if ((UnityEngine.Object) target == (UnityEngine.Object) null)
        {
          GameObject gameObject = new GameObject();
          gameObject.name = "Timing Controller";
          target = gameObject;
          UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
        }
        Timing._instance = target.GetComponent<Timing>() ?? target.AddComponent<Timing>();
        Timing._instance.InitializeInstanceID();
      }
      return Timing._instance;
    }
    set => Timing._instance = value;
  }

  private void OnDestroy()
  {
    if (!((UnityEngine.Object) Timing._instance == (UnityEngine.Object) this))
      return;
    if ((UnityEngine.Object) Timing._instance.gameObject != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) Timing._instance.gameObject);
    Timing._instance = (Timing) null;
  }

  private void OnEnable()
  {
    new Dictionary<Timing.ProcessIndex, CoroutineHandle>().TryGetValue(new Timing.ProcessIndex(), out CoroutineHandle _);
    if (Timing.MainThread == null)
      Timing.MainThread = Thread.CurrentThread;
    this.InitializeInstanceID();
  }

  private void OnDisable()
  {
    if ((int) this._instanceID >= Timing.ActiveInstances.Length)
      return;
    Timing.ActiveInstances[(int) this._instanceID] = (Timing) null;
  }

  private void InitializeInstanceID()
  {
    if (!((UnityEngine.Object) Timing.ActiveInstances[(int) this._instanceID] == (UnityEngine.Object) null))
      return;
    if (this._instanceID == (byte) 0)
      ++this._instanceID;
    for (; this._instanceID <= (byte) 16 /*0x10*/; ++this._instanceID)
    {
      if (this._instanceID == (byte) 16 /*0x10*/)
      {
        UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
        throw new OverflowException("You are only allowed 15 different contexts for MEC to run inside at one time.");
      }
      if ((UnityEngine.Object) Timing.ActiveInstances[(int) this._instanceID] == (UnityEngine.Object) null)
      {
        Timing.ActiveInstances[(int) this._instanceID] = this;
        break;
      }
    }
  }

  private void Update()
  {
    if (Timing.OnPreExecute != null)
      Timing.OnPreExecute();
    if ((double) this._lastSlowUpdateTime + (double) this.TimeBetweenSlowUpdateCalls < (double) Time.realtimeSinceStartup && this._nextSlowUpdateProcessSlot > 0)
    {
      Timing.ProcessIndex key = new Timing.ProcessIndex()
      {
        seg = Segment.SlowUpdate
      };
      if (this.UpdateTimeValues(key.seg))
        this._lastSlowUpdateProcessSlot = this._nextSlowUpdateProcessSlot;
      for (key.i = 0; key.i < this._lastSlowUpdateProcessSlot; ++key.i)
      {
        try
        {
          if (!this.SlowUpdatePaused[key.i])
          {
            if (!this.SlowUpdateHeld[key.i])
            {
              if (this.SlowUpdateProcesses[key.i] != null)
              {
                if ((double) this.localTime >= (double) this.SlowUpdateProcesses[key.i].Current)
                {
                  this.currentCoroutine = this._indexToHandle[key];
                  if (this.ProfilerDebugAmount != DebugInfoType.None)
                    this._indexToHandle.ContainsKey(key);
                  if (!this.SlowUpdateProcesses[key.i].MoveNext())
                  {
                    if (this._indexToHandle.ContainsKey(key))
                      this.KillCoroutinesOnInstance(this._indexToHandle[key]);
                  }
                  else if (this.SlowUpdateProcesses[key.i] != null && float.IsNaN(this.SlowUpdateProcesses[key.i].Current))
                  {
                    if (Timing.ReplacementFunction != null)
                    {
                      this.SlowUpdateProcesses[key.i] = Timing.ReplacementFunction(this.SlowUpdateProcesses[key.i], this._indexToHandle[key]);
                      Timing.ReplacementFunction = (Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>) null;
                    }
                    --key.i;
                  }
                  int profilerDebugAmount = (int) this.ProfilerDebugAmount;
                }
              }
            }
          }
        }
        catch (Exception ex)
        {
          Debug.LogException(ex);
          if (ex is MissingReferenceException)
            Debug.LogError((object) "This exception can probably be fixed by adding \"CancelWith(gameObject)\" when you run the coroutine.\nExample: Timing.RunCoroutine(_foo().CancelWith(gameObject), Segment.SlowUpdate);");
        }
      }
    }
    if (this._nextUpdateProcessSlot > 0)
    {
      Timing.ProcessIndex key = new Timing.ProcessIndex()
      {
        seg = Segment.Update
      };
      if (this.UpdateTimeValues(key.seg))
        this._lastUpdateProcessSlot = this._nextUpdateProcessSlot;
      for (key.i = 0; key.i < this._lastUpdateProcessSlot; ++key.i)
      {
        try
        {
          if (!this.ArrayIsOutIndex(this.UpdatePaused, key.i))
          {
            if (!this.ArrayIsOutIndex(this.UpdateHeld, key.i))
            {
              if (!this.UpdatePaused[key.i])
              {
                if (!this.UpdateHeld[key.i])
                {
                  if (this.UpdateProcesses[key.i] != null)
                  {
                    if ((double) this.localTime >= (double) this.UpdateProcesses[key.i].Current)
                    {
                      this.currentCoroutine = this._indexToHandle[key];
                      if (this.ProfilerDebugAmount != DebugInfoType.None)
                        this._indexToHandle.ContainsKey(key);
                      if (!this.UpdateProcesses[key.i].MoveNext())
                      {
                        if (this._indexToHandle.ContainsKey(key))
                          this.KillCoroutinesOnInstance(this._indexToHandle[key]);
                      }
                      else if (this.UpdateProcesses[key.i] != null && float.IsNaN(this.UpdateProcesses[key.i].Current))
                      {
                        if (Timing.ReplacementFunction != null)
                        {
                          this.UpdateProcesses[key.i] = Timing.ReplacementFunction(this.UpdateProcesses[key.i], this._indexToHandle[key]);
                          Timing.ReplacementFunction = (Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>) null;
                        }
                        --key.i;
                      }
                      int profilerDebugAmount = (int) this.ProfilerDebugAmount;
                    }
                  }
                }
              }
            }
          }
        }
        catch (Exception ex)
        {
          Debug.LogException(ex);
          if (ex is MissingReferenceException)
            Debug.LogError((object) "This exception can probably be fixed by adding \"CancelWith(gameObject)\" when you run the coroutine.\nExample: Timing.RunCoroutine(_foo().CancelWith(gameObject));");
        }
      }
    }
    this.currentCoroutine = new CoroutineHandle();
    if (++this._framesSinceUpdate <= (ushort) 64 /*0x40*/)
      return;
    this._framesSinceUpdate = (ushort) 0;
    int profilerDebugAmount1 = (int) this.ProfilerDebugAmount;
    this.RemoveUnused();
    int profilerDebugAmount2 = (int) this.ProfilerDebugAmount;
  }

  public bool ArrayIsOutIndex(bool[] array, int index)
  {
    return LinqExtensions.IsNullOrEmpty<bool>((IList<bool>) array) || index < 0 || index >= array.Length;
  }

  private void FixedUpdate()
  {
    if (Timing.OnPreExecute != null)
      Timing.OnPreExecute();
    if (this._nextFixedUpdateProcessSlot <= 0)
      return;
    Timing.ProcessIndex key = new Timing.ProcessIndex()
    {
      seg = Segment.FixedUpdate
    };
    if (this.UpdateTimeValues(key.seg))
      this._lastFixedUpdateProcessSlot = this._nextFixedUpdateProcessSlot;
    for (key.i = 0; key.i < this._lastFixedUpdateProcessSlot; ++key.i)
    {
      try
      {
        if (!this.FixedUpdatePaused[key.i])
        {
          if (!this.FixedUpdateHeld[key.i])
          {
            if (this.FixedUpdateProcesses[key.i] != null)
            {
              if ((double) this.localTime >= (double) this.FixedUpdateProcesses[key.i].Current)
              {
                this.currentCoroutine = this._indexToHandle[key];
                if (this.ProfilerDebugAmount != DebugInfoType.None)
                  this._indexToHandle.ContainsKey(key);
                if (!this.FixedUpdateProcesses[key.i].MoveNext())
                {
                  if (this._indexToHandle.ContainsKey(key))
                    this.KillCoroutinesOnInstance(this._indexToHandle[key]);
                }
                else if (this.FixedUpdateProcesses[key.i] != null && float.IsNaN(this.FixedUpdateProcesses[key.i].Current))
                {
                  if (Timing.ReplacementFunction != null)
                  {
                    this.FixedUpdateProcesses[key.i] = Timing.ReplacementFunction(this.FixedUpdateProcesses[key.i], this._indexToHandle[key]);
                    Timing.ReplacementFunction = (Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>) null;
                  }
                  --key.i;
                }
                int profilerDebugAmount = (int) this.ProfilerDebugAmount;
              }
            }
          }
        }
      }
      catch (Exception ex)
      {
        Debug.LogException(ex);
        if (ex is MissingReferenceException)
          Debug.LogError((object) "This exception can probably be fixed by adding \"CancelWith(gameObject)\" when you run the coroutine.\nExample: Timing.RunCoroutine(_foo().CancelWith(gameObject), Segment.FixedUpdate);");
      }
    }
    this.currentCoroutine = new CoroutineHandle();
  }

  private void LateUpdate()
  {
    if (Timing.OnPreExecute != null)
      Timing.OnPreExecute();
    if (this._nextLateUpdateProcessSlot <= 0)
      return;
    Timing.ProcessIndex key = new Timing.ProcessIndex()
    {
      seg = Segment.LateUpdate
    };
    if (this.UpdateTimeValues(key.seg))
      this._lastLateUpdateProcessSlot = this._nextLateUpdateProcessSlot;
    for (key.i = 0; key.i < this._lastLateUpdateProcessSlot; ++key.i)
    {
      try
      {
        if (!this.LateUpdatePaused[key.i])
        {
          if (!this.LateUpdateHeld[key.i])
          {
            if (this.LateUpdateProcesses[key.i] != null)
            {
              if ((double) this.localTime >= (double) this.LateUpdateProcesses[key.i].Current)
              {
                this.currentCoroutine = this._indexToHandle[key];
                if (this.ProfilerDebugAmount != DebugInfoType.None)
                  this._indexToHandle.ContainsKey(key);
                if (!this.LateUpdateProcesses[key.i].MoveNext())
                {
                  if (this._indexToHandle.ContainsKey(key))
                    this.KillCoroutinesOnInstance(this._indexToHandle[key]);
                }
                else if (this.LateUpdateProcesses[key.i] != null && float.IsNaN(this.LateUpdateProcesses[key.i].Current))
                {
                  if (Timing.ReplacementFunction != null)
                  {
                    this.LateUpdateProcesses[key.i] = Timing.ReplacementFunction(this.LateUpdateProcesses[key.i], this._indexToHandle[key]);
                    Timing.ReplacementFunction = (Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>) null;
                  }
                  --key.i;
                }
                int profilerDebugAmount = (int) this.ProfilerDebugAmount;
              }
            }
          }
        }
      }
      catch (Exception ex)
      {
        Debug.LogException(ex);
        if (ex is MissingReferenceException)
          Debug.LogError((object) "This exception can probably be fixed by adding \"CancelWith(gameObject)\" when you run the coroutine.\nExample: Timing.RunCoroutine(_foo().CancelWith(gameObject), Segment.LateUpdate);");
      }
    }
    this.currentCoroutine = new CoroutineHandle();
  }

  private void RemoveUnused()
  {
    Dictionary<CoroutineHandle, HashSet<CoroutineHandle>>.Enumerator enumerator = this._waitingTriggers.GetEnumerator();
    while (enumerator.MoveNext())
    {
      KeyValuePair<CoroutineHandle, HashSet<CoroutineHandle>> current = enumerator.Current;
      if (current.Value.Count == 0)
      {
        Dictionary<CoroutineHandle, HashSet<CoroutineHandle>> waitingTriggers = this._waitingTriggers;
        current = enumerator.Current;
        CoroutineHandle key = current.Key;
        waitingTriggers.Remove(key);
        enumerator = this._waitingTriggers.GetEnumerator();
      }
      else
      {
        Dictionary<CoroutineHandle, Timing.ProcessIndex> handleToIndex1 = this._handleToIndex;
        current = enumerator.Current;
        CoroutineHandle key1 = current.Key;
        if (handleToIndex1.ContainsKey(key1))
        {
          Dictionary<CoroutineHandle, Timing.ProcessIndex> handleToIndex2 = this._handleToIndex;
          current = enumerator.Current;
          CoroutineHandle key2 = current.Key;
          if (this.CoindexIsNull(handleToIndex2[key2]))
          {
            current = enumerator.Current;
            this.CloseWaitingProcess(current.Key);
            enumerator = this._waitingTriggers.GetEnumerator();
          }
        }
      }
    }
    Timing.ProcessIndex key3;
    Timing.ProcessIndex key4;
    key3.seg = key4.seg = Segment.Update;
    for (key3.i = key4.i = 0; key3.i < this._nextUpdateProcessSlot; ++key3.i)
    {
      if (this.UpdateProcesses[key3.i] != null)
      {
        if (key3.i != key4.i)
        {
          this.UpdateProcesses[key4.i] = this.UpdateProcesses[key3.i];
          this.UpdatePaused[key4.i] = this.UpdatePaused[key3.i];
          this.UpdateHeld[key4.i] = this.UpdateHeld[key3.i];
          if (this._indexToHandle.ContainsKey(key4))
          {
            this.RemoveTag(this._indexToHandle[key4]);
            this._handleToIndex.Remove(this._indexToHandle[key4]);
            this._indexToHandle.Remove(key4);
          }
          this._handleToIndex[this._indexToHandle[key3]] = key4;
          this._indexToHandle.Add(key4, this._indexToHandle[key3]);
          this._indexToHandle.Remove(key3);
        }
        ++key4.i;
      }
    }
    for (key3.i = key4.i; key3.i < this._nextUpdateProcessSlot; ++key3.i)
    {
      this.UpdateProcesses[key3.i] = (IEnumerator<float>) null;
      this.UpdatePaused[key3.i] = false;
      this.UpdateHeld[key3.i] = false;
      if (this._indexToHandle.ContainsKey(key3))
      {
        this.RemoveTag(this._indexToHandle[key3]);
        this._handleToIndex.Remove(this._indexToHandle[key3]);
        this._indexToHandle.Remove(key3);
      }
    }
    this._lastUpdateProcessSlot -= this._nextUpdateProcessSlot - key4.i;
    this.UpdateCoroutines = this._nextUpdateProcessSlot = key4.i;
    key3.seg = key4.seg = Segment.FixedUpdate;
    for (key3.i = key4.i = 0; key3.i < this._nextFixedUpdateProcessSlot; ++key3.i)
    {
      if (this.FixedUpdateProcesses[key3.i] != null)
      {
        if (key3.i != key4.i)
        {
          this.FixedUpdateProcesses[key4.i] = this.FixedUpdateProcesses[key3.i];
          this.FixedUpdatePaused[key4.i] = this.FixedUpdatePaused[key3.i];
          this.FixedUpdateHeld[key4.i] = this.FixedUpdateHeld[key3.i];
          if (this._indexToHandle.ContainsKey(key4))
          {
            this.RemoveTag(this._indexToHandle[key4]);
            this._handleToIndex.Remove(this._indexToHandle[key4]);
            this._indexToHandle.Remove(key4);
          }
          this._handleToIndex[this._indexToHandle[key3]] = key4;
          this._indexToHandle.Add(key4, this._indexToHandle[key3]);
          this._indexToHandle.Remove(key3);
        }
        ++key4.i;
      }
    }
    for (key3.i = key4.i; key3.i < this._nextFixedUpdateProcessSlot; ++key3.i)
    {
      this.FixedUpdateProcesses[key3.i] = (IEnumerator<float>) null;
      this.FixedUpdatePaused[key3.i] = false;
      this.FixedUpdateHeld[key3.i] = false;
      if (this._indexToHandle.ContainsKey(key3))
      {
        this.RemoveTag(this._indexToHandle[key3]);
        this._handleToIndex.Remove(this._indexToHandle[key3]);
        this._indexToHandle.Remove(key3);
      }
    }
    this._lastFixedUpdateProcessSlot -= this._nextFixedUpdateProcessSlot - key4.i;
    this.FixedUpdateCoroutines = this._nextFixedUpdateProcessSlot = key4.i;
    key3.seg = key4.seg = Segment.LateUpdate;
    for (key3.i = key4.i = 0; key3.i < this._nextLateUpdateProcessSlot; ++key3.i)
    {
      if (this.LateUpdateProcesses[key3.i] != null)
      {
        if (key3.i != key4.i)
        {
          this.LateUpdateProcesses[key4.i] = this.LateUpdateProcesses[key3.i];
          this.LateUpdatePaused[key4.i] = this.LateUpdatePaused[key3.i];
          this.LateUpdateHeld[key4.i] = this.LateUpdateHeld[key3.i];
          if (this._indexToHandle.ContainsKey(key4))
          {
            this.RemoveTag(this._indexToHandle[key4]);
            this._handleToIndex.Remove(this._indexToHandle[key4]);
            this._indexToHandle.Remove(key4);
          }
          this._handleToIndex[this._indexToHandle[key3]] = key4;
          this._indexToHandle.Add(key4, this._indexToHandle[key3]);
          this._indexToHandle.Remove(key3);
        }
        ++key4.i;
      }
    }
    for (key3.i = key4.i; key3.i < this._nextLateUpdateProcessSlot; ++key3.i)
    {
      this.LateUpdateProcesses[key3.i] = (IEnumerator<float>) null;
      this.LateUpdatePaused[key3.i] = false;
      this.LateUpdateHeld[key3.i] = false;
      if (this._indexToHandle.ContainsKey(key3))
      {
        this.RemoveTag(this._indexToHandle[key3]);
        this._handleToIndex.Remove(this._indexToHandle[key3]);
        this._indexToHandle.Remove(key3);
      }
    }
    this._lastLateUpdateProcessSlot -= this._nextLateUpdateProcessSlot - key4.i;
    this.LateUpdateCoroutines = this._nextLateUpdateProcessSlot = key4.i;
    key3.seg = key4.seg = Segment.SlowUpdate;
    for (key3.i = key4.i = 0; key3.i < this._nextSlowUpdateProcessSlot; ++key3.i)
    {
      if (this.SlowUpdateProcesses[key3.i] != null)
      {
        if (key3.i != key4.i)
        {
          this.SlowUpdateProcesses[key4.i] = this.SlowUpdateProcesses[key3.i];
          this.SlowUpdatePaused[key4.i] = this.SlowUpdatePaused[key3.i];
          this.SlowUpdateHeld[key4.i] = this.SlowUpdateHeld[key3.i];
          if (this._indexToHandle.ContainsKey(key4))
          {
            this.RemoveTag(this._indexToHandle[key4]);
            this._handleToIndex.Remove(this._indexToHandle[key4]);
            this._indexToHandle.Remove(key4);
          }
          this._handleToIndex[this._indexToHandle[key3]] = key4;
          this._indexToHandle.Add(key4, this._indexToHandle[key3]);
          this._indexToHandle.Remove(key3);
        }
        ++key4.i;
      }
    }
    for (key3.i = key4.i; key3.i < this._nextSlowUpdateProcessSlot; ++key3.i)
    {
      this.SlowUpdateProcesses[key3.i] = (IEnumerator<float>) null;
      this.SlowUpdatePaused[key3.i] = false;
      this.SlowUpdateHeld[key3.i] = false;
      if (this._indexToHandle.ContainsKey(key3))
      {
        this.RemoveTag(this._indexToHandle[key3]);
        this._handleToIndex.Remove(this._indexToHandle[key3]);
        this._indexToHandle.Remove(key3);
      }
    }
    this._lastSlowUpdateProcessSlot -= this._nextSlowUpdateProcessSlot - key4.i;
    this.SlowUpdateCoroutines = this._nextSlowUpdateProcessSlot = key4.i;
  }

  public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine)
  {
    return coroutine != null ? Timing.Instance.RunCoroutineInternal(coroutine, Segment.Update, (string) null, new CoroutineHandle(Timing.Instance._instanceID), true) : new CoroutineHandle();
  }

  public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, string tag)
  {
    return coroutine != null ? Timing.Instance.RunCoroutineInternal(coroutine, Segment.Update, tag, new CoroutineHandle(Timing.Instance._instanceID), true) : new CoroutineHandle();
  }

  public static CoroutineHandle RunCoroutine(IEnumerator<float> coroutine, Segment segment)
  {
    return coroutine != null ? Timing.Instance.RunCoroutineInternal(coroutine, segment, (string) null, new CoroutineHandle(Timing.Instance._instanceID), true) : new CoroutineHandle();
  }

  public static CoroutineHandle RunCoroutine(
    IEnumerator<float> coroutine,
    Segment segment,
    string tag)
  {
    return coroutine != null ? Timing.Instance.RunCoroutineInternal(coroutine, segment, tag, new CoroutineHandle(Timing.Instance._instanceID), true) : new CoroutineHandle();
  }

  public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine)
  {
    return coroutine != null ? this.RunCoroutineInternal(coroutine, Segment.Update, (string) null, new CoroutineHandle(this._instanceID), true) : new CoroutineHandle();
  }

  public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, string tag)
  {
    return coroutine != null ? this.RunCoroutineInternal(coroutine, Segment.Update, tag, new CoroutineHandle(this._instanceID), true) : new CoroutineHandle();
  }

  public CoroutineHandle RunCoroutineOnInstance(IEnumerator<float> coroutine, Segment segment)
  {
    return coroutine != null ? this.RunCoroutineInternal(coroutine, segment, (string) null, new CoroutineHandle(this._instanceID), true) : new CoroutineHandle();
  }

  public CoroutineHandle RunCoroutineOnInstance(
    IEnumerator<float> coroutine,
    Segment segment,
    string tag)
  {
    return coroutine != null ? this.RunCoroutineInternal(coroutine, segment, tag, new CoroutineHandle(this._instanceID), true) : new CoroutineHandle();
  }

  private CoroutineHandle RunCoroutineInternal(
    IEnumerator<float> coroutine,
    Segment segment,
    string tag,
    CoroutineHandle handle,
    bool prewarm)
  {
    Timing.ProcessIndex key = new Timing.ProcessIndex()
    {
      seg = segment
    };
    if (this._handleToIndex.ContainsKey(handle))
    {
      this._indexToHandle.Remove(this._handleToIndex[handle]);
      this._handleToIndex.Remove(handle);
    }
    float localTime = this.localTime;
    float deltaTime = this.deltaTime;
    CoroutineHandle currentCoroutine = this.currentCoroutine;
    this.currentCoroutine = handle;
    switch (segment)
    {
      case Segment.Update:
        if (this._nextUpdateProcessSlot >= this.UpdateProcesses.Length)
        {
          IEnumerator<float>[] updateProcesses = this.UpdateProcesses;
          bool[] updatePaused = this.UpdatePaused;
          bool[] updateHeld = this.UpdateHeld;
          this.UpdateProcesses = new IEnumerator<float>[this.UpdateProcesses.Length + 64 /*0x40*/ * (int) this._expansions++];
          this.UpdatePaused = new bool[this.UpdateProcesses.Length];
          this.UpdateHeld = new bool[this.UpdateProcesses.Length];
          for (int index = 0; index < updateProcesses.Length; ++index)
          {
            this.UpdateProcesses[index] = updateProcesses[index];
            this.UpdatePaused[index] = updatePaused[index];
            this.UpdateHeld[index] = updateHeld[index];
          }
        }
        if (this.UpdateTimeValues(key.seg))
          this._lastUpdateProcessSlot = this._nextUpdateProcessSlot;
        key.i = this._nextUpdateProcessSlot++;
        this.UpdateProcesses[key.i] = coroutine;
        if (tag != null)
          this.AddTag(tag, handle);
        this._indexToHandle.Add(key, handle);
        this._handleToIndex.Add(handle, key);
        while (prewarm)
        {
          if (!this.UpdateProcesses[key.i].MoveNext())
          {
            if (this._indexToHandle.ContainsKey(key))
              this.KillCoroutinesOnInstance(this._indexToHandle[key]);
            prewarm = false;
          }
          else if (this.UpdateProcesses[key.i] != null && float.IsNaN(this.UpdateProcesses[key.i].Current))
          {
            if (Timing.ReplacementFunction != null)
            {
              this.UpdateProcesses[key.i] = Timing.ReplacementFunction(this.UpdateProcesses[key.i], this._indexToHandle[key]);
              Timing.ReplacementFunction = (Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>) null;
            }
            prewarm = !this.UpdatePaused[key.i] && !this.UpdateHeld[key.i];
          }
          else
            prewarm = false;
        }
        break;
      case Segment.FixedUpdate:
        if (this._nextFixedUpdateProcessSlot >= this.FixedUpdateProcesses.Length)
        {
          IEnumerator<float>[] fixedUpdateProcesses = this.FixedUpdateProcesses;
          bool[] fixedUpdatePaused = this.FixedUpdatePaused;
          bool[] fixedUpdateHeld = this.FixedUpdateHeld;
          this.FixedUpdateProcesses = new IEnumerator<float>[this.FixedUpdateProcesses.Length + 64 /*0x40*/ * (int) this._expansions++];
          this.FixedUpdatePaused = new bool[this.FixedUpdateProcesses.Length];
          this.FixedUpdateHeld = new bool[this.FixedUpdateProcesses.Length];
          for (int index = 0; index < fixedUpdateProcesses.Length; ++index)
          {
            this.FixedUpdateProcesses[index] = fixedUpdateProcesses[index];
            this.FixedUpdatePaused[index] = fixedUpdatePaused[index];
            this.FixedUpdateHeld[index] = fixedUpdateHeld[index];
          }
        }
        if (this.UpdateTimeValues(key.seg))
          this._lastFixedUpdateProcessSlot = this._nextFixedUpdateProcessSlot;
        key.i = this._nextFixedUpdateProcessSlot++;
        this.FixedUpdateProcesses[key.i] = coroutine;
        if (tag != null)
          this.AddTag(tag, handle);
        this._indexToHandle.Add(key, handle);
        this._handleToIndex.Add(handle, key);
        while (prewarm)
        {
          if (!this.FixedUpdateProcesses[key.i].MoveNext())
          {
            if (this._indexToHandle.ContainsKey(key))
              this.KillCoroutinesOnInstance(this._indexToHandle[key]);
            prewarm = false;
          }
          else if (this.FixedUpdateProcesses[key.i] != null && float.IsNaN(this.FixedUpdateProcesses[key.i].Current))
          {
            if (Timing.ReplacementFunction != null)
            {
              this.FixedUpdateProcesses[key.i] = Timing.ReplacementFunction(this.FixedUpdateProcesses[key.i], this._indexToHandle[key]);
              Timing.ReplacementFunction = (Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>) null;
            }
            prewarm = !this.FixedUpdatePaused[key.i] && !this.FixedUpdateHeld[key.i];
          }
          else
            prewarm = false;
        }
        break;
      case Segment.LateUpdate:
        if (this._nextLateUpdateProcessSlot >= this.LateUpdateProcesses.Length)
        {
          IEnumerator<float>[] lateUpdateProcesses = this.LateUpdateProcesses;
          bool[] lateUpdatePaused = this.LateUpdatePaused;
          bool[] lateUpdateHeld = this.LateUpdateHeld;
          this.LateUpdateProcesses = new IEnumerator<float>[this.LateUpdateProcesses.Length + 64 /*0x40*/ * (int) this._expansions++];
          this.LateUpdatePaused = new bool[this.LateUpdateProcesses.Length];
          this.LateUpdateHeld = new bool[this.LateUpdateProcesses.Length];
          for (int index = 0; index < lateUpdateProcesses.Length; ++index)
          {
            this.LateUpdateProcesses[index] = lateUpdateProcesses[index];
            this.LateUpdatePaused[index] = lateUpdatePaused[index];
            this.LateUpdateHeld[index] = lateUpdateHeld[index];
          }
        }
        if (this.UpdateTimeValues(key.seg))
          this._lastLateUpdateProcessSlot = this._nextLateUpdateProcessSlot;
        key.i = this._nextLateUpdateProcessSlot++;
        this.LateUpdateProcesses[key.i] = coroutine;
        if (tag != null)
          this.AddTag(tag, handle);
        this._indexToHandle.Add(key, handle);
        this._handleToIndex.Add(handle, key);
        while (prewarm)
        {
          if (!this.LateUpdateProcesses[key.i].MoveNext())
          {
            if (this._indexToHandle.ContainsKey(key))
              this.KillCoroutinesOnInstance(this._indexToHandle[key]);
            prewarm = false;
          }
          else if (this.LateUpdateProcesses[key.i] != null && float.IsNaN(this.LateUpdateProcesses[key.i].Current))
          {
            if (Timing.ReplacementFunction != null)
            {
              this.LateUpdateProcesses[key.i] = Timing.ReplacementFunction(this.LateUpdateProcesses[key.i], this._indexToHandle[key]);
              Timing.ReplacementFunction = (Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>) null;
            }
            prewarm = !this.LateUpdatePaused[key.i] && !this.LateUpdateHeld[key.i];
          }
          else
            prewarm = false;
        }
        break;
      case Segment.SlowUpdate:
        if (this._nextSlowUpdateProcessSlot >= this.SlowUpdateProcesses.Length)
        {
          IEnumerator<float>[] slowUpdateProcesses = this.SlowUpdateProcesses;
          bool[] slowUpdatePaused = this.SlowUpdatePaused;
          bool[] slowUpdateHeld = this.SlowUpdateHeld;
          this.SlowUpdateProcesses = new IEnumerator<float>[this.SlowUpdateProcesses.Length + 64 /*0x40*/ * (int) this._expansions++];
          this.SlowUpdatePaused = new bool[this.SlowUpdateProcesses.Length];
          this.SlowUpdateHeld = new bool[this.SlowUpdateProcesses.Length];
          for (int index = 0; index < slowUpdateProcesses.Length; ++index)
          {
            this.SlowUpdateProcesses[index] = slowUpdateProcesses[index];
            this.SlowUpdatePaused[index] = slowUpdatePaused[index];
            this.SlowUpdateHeld[index] = slowUpdateHeld[index];
          }
        }
        if (this.UpdateTimeValues(key.seg))
          this._lastSlowUpdateProcessSlot = this._nextSlowUpdateProcessSlot;
        key.i = this._nextSlowUpdateProcessSlot++;
        this.SlowUpdateProcesses[key.i] = coroutine;
        if (tag != null)
          this.AddTag(tag, handle);
        this._indexToHandle.Add(key, handle);
        this._handleToIndex.Add(handle, key);
        while (prewarm)
        {
          if (!this.SlowUpdateProcesses[key.i].MoveNext())
          {
            if (this._indexToHandle.ContainsKey(key))
              this.KillCoroutinesOnInstance(this._indexToHandle[key]);
            prewarm = false;
          }
          else if (this.SlowUpdateProcesses[key.i] != null && float.IsNaN(this.SlowUpdateProcesses[key.i].Current))
          {
            if (Timing.ReplacementFunction != null)
            {
              this.SlowUpdateProcesses[key.i] = Timing.ReplacementFunction(this.SlowUpdateProcesses[key.i], this._indexToHandle[key]);
              Timing.ReplacementFunction = (Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>) null;
            }
            prewarm = !this.SlowUpdatePaused[key.i] && !this.SlowUpdateHeld[key.i];
          }
          else
            prewarm = false;
        }
        break;
      default:
        handle = new CoroutineHandle();
        break;
    }
    this.localTime = localTime;
    this.deltaTime = deltaTime;
    this.currentCoroutine = currentCoroutine;
    return handle;
  }

  public static int KillCoroutines()
  {
    return !((UnityEngine.Object) Timing._instance == (UnityEngine.Object) null) ? Timing._instance.KillCoroutinesOnInstance() : 0;
  }

  public int KillCoroutinesOnInstance()
  {
    int num = this._nextUpdateProcessSlot + this._nextLateUpdateProcessSlot + this._nextFixedUpdateProcessSlot + this._nextSlowUpdateProcessSlot;
    this.UpdateProcesses = new IEnumerator<float>[256 /*0x0100*/];
    this.UpdatePaused = new bool[256 /*0x0100*/];
    this.UpdateHeld = new bool[256 /*0x0100*/];
    this.UpdateCoroutines = 0;
    this._nextUpdateProcessSlot = 0;
    this.LateUpdateProcesses = new IEnumerator<float>[8];
    this.LateUpdatePaused = new bool[8];
    this.LateUpdateHeld = new bool[8];
    this.LateUpdateCoroutines = 0;
    this._nextLateUpdateProcessSlot = 0;
    this.FixedUpdateProcesses = new IEnumerator<float>[64 /*0x40*/];
    this.FixedUpdatePaused = new bool[64 /*0x40*/];
    this.FixedUpdateHeld = new bool[64 /*0x40*/];
    this.FixedUpdateCoroutines = 0;
    this._nextFixedUpdateProcessSlot = 0;
    this.SlowUpdateProcesses = new IEnumerator<float>[64 /*0x40*/];
    this.SlowUpdatePaused = new bool[64 /*0x40*/];
    this.SlowUpdateHeld = new bool[64 /*0x40*/];
    this.SlowUpdateCoroutines = 0;
    this._nextSlowUpdateProcessSlot = 0;
    this._processTags.Clear();
    this._taggedProcesses.Clear();
    this._handleToIndex.Clear();
    this._indexToHandle.Clear();
    this._waitingTriggers.Clear();
    this._expansions = (ushort) ((int) this._expansions / 2 + 1);
    return num;
  }

  public static int KillCoroutines(CoroutineHandle handle)
  {
    return !((UnityEngine.Object) Timing.ActiveInstances[(int) handle.Key] != (UnityEngine.Object) null) ? 0 : Timing.GetInstance(handle.Key).KillCoroutinesOnInstance(handle);
  }

  public int KillCoroutinesOnInstance(CoroutineHandle handle)
  {
    bool flag = false;
    if (this._handleToIndex.ContainsKey(handle))
    {
      if (this._waitingTriggers.ContainsKey(handle))
        this.CloseWaitingProcess(handle);
      flag = this.CoindexExtract(this._handleToIndex[handle]) != null;
      this.RemoveTag(handle);
    }
    return !flag ? 0 : 1;
  }

  public static int KillCoroutines(string tag)
  {
    return !((UnityEngine.Object) Timing._instance == (UnityEngine.Object) null) ? Timing._instance.KillCoroutinesOnInstance(tag) : 0;
  }

  public int KillCoroutinesOnInstance(string tag)
  {
    if (tag == null)
      return 0;
    int num = 0;
    while (this._taggedProcesses.ContainsKey(tag))
    {
      HashSet<CoroutineHandle>.Enumerator enumerator = this._taggedProcesses[tag].GetEnumerator();
      enumerator.MoveNext();
      if (this.Nullify(this._handleToIndex[enumerator.Current]))
      {
        if (this._waitingTriggers.ContainsKey(enumerator.Current))
          this.CloseWaitingProcess(enumerator.Current);
        ++num;
      }
      this.RemoveTag(enumerator.Current);
      if (this._handleToIndex.ContainsKey(enumerator.Current))
      {
        this._indexToHandle.Remove(this._handleToIndex[enumerator.Current]);
        this._handleToIndex.Remove(enumerator.Current);
      }
    }
    return num;
  }

  public static int PauseCoroutines()
  {
    return !((UnityEngine.Object) Timing._instance == (UnityEngine.Object) null) ? Timing._instance.PauseCoroutinesOnInstance() : 0;
  }

  public int PauseCoroutinesOnInstance()
  {
    int num = 0;
    for (int index = 0; index < this._nextUpdateProcessSlot; ++index)
    {
      if (!this.UpdatePaused[index] && this.UpdateProcesses[index] != null)
      {
        ++num;
        this.UpdatePaused[index] = true;
        if ((double) this.UpdateProcesses[index].Current > (double) this.GetSegmentTime(Segment.Update))
          this.UpdateProcesses[index] = this._InjectDelay(this.UpdateProcesses[index], this.UpdateProcesses[index].Current - this.GetSegmentTime(Segment.Update));
      }
    }
    for (int index = 0; index < this._nextLateUpdateProcessSlot; ++index)
    {
      if (!this.LateUpdatePaused[index] && this.LateUpdateProcesses[index] != null)
      {
        ++num;
        this.LateUpdatePaused[index] = true;
        if ((double) this.LateUpdateProcesses[index].Current > (double) this.GetSegmentTime(Segment.LateUpdate))
          this.LateUpdateProcesses[index] = this._InjectDelay(this.LateUpdateProcesses[index], this.LateUpdateProcesses[index].Current - this.GetSegmentTime(Segment.LateUpdate));
      }
    }
    for (int index = 0; index < this._nextFixedUpdateProcessSlot; ++index)
    {
      if (!this.FixedUpdatePaused[index] && this.FixedUpdateProcesses[index] != null)
      {
        ++num;
        this.FixedUpdatePaused[index] = true;
        if ((double) this.FixedUpdateProcesses[index].Current > (double) this.GetSegmentTime(Segment.FixedUpdate))
          this.FixedUpdateProcesses[index] = this._InjectDelay(this.FixedUpdateProcesses[index], this.FixedUpdateProcesses[index].Current - this.GetSegmentTime(Segment.FixedUpdate));
      }
    }
    for (int index = 0; index < this._nextSlowUpdateProcessSlot; ++index)
    {
      if (!this.SlowUpdatePaused[index] && this.SlowUpdateProcesses[index] != null)
      {
        ++num;
        this.SlowUpdatePaused[index] = true;
        if ((double) this.SlowUpdateProcesses[index].Current > (double) this.GetSegmentTime(Segment.SlowUpdate))
          this.SlowUpdateProcesses[index] = this._InjectDelay(this.SlowUpdateProcesses[index], this.SlowUpdateProcesses[index].Current - this.GetSegmentTime(Segment.SlowUpdate));
      }
    }
    return num;
  }

  public static int PauseCoroutines(CoroutineHandle handle)
  {
    return !((UnityEngine.Object) Timing.ActiveInstances[(int) handle.Key] != (UnityEngine.Object) null) ? 0 : Timing.GetInstance(handle.Key).PauseCoroutinesOnInstance(handle);
  }

  public int PauseCoroutinesOnInstance(CoroutineHandle handle)
  {
    return !this._handleToIndex.ContainsKey(handle) || this.CoindexIsNull(this._handleToIndex[handle]) || this.SetPause(this._handleToIndex[handle], true) ? 0 : 1;
  }

  public static int PauseCoroutines(string tag)
  {
    return !((UnityEngine.Object) Timing._instance == (UnityEngine.Object) null) ? Timing._instance.PauseCoroutinesOnInstance(tag) : 0;
  }

  public int PauseCoroutinesOnInstance(string tag)
  {
    if (tag == null || !this._taggedProcesses.ContainsKey(tag))
      return 0;
    int num = 0;
    HashSet<CoroutineHandle>.Enumerator enumerator = this._taggedProcesses[tag].GetEnumerator();
    while (enumerator.MoveNext())
    {
      if (!this.CoindexIsNull(this._handleToIndex[enumerator.Current]) && !this.SetPause(this._handleToIndex[enumerator.Current], true))
        ++num;
    }
    return num;
  }

  public static int ResumeCoroutines()
  {
    return !((UnityEngine.Object) Timing._instance == (UnityEngine.Object) null) ? Timing._instance.ResumeCoroutinesOnInstance() : 0;
  }

  public int ResumeCoroutinesOnInstance()
  {
    int num = 0;
    Timing.ProcessIndex processIndex;
    processIndex.i = 0;
    processIndex.seg = Segment.Update;
    for (; processIndex.i < this._nextUpdateProcessSlot; ++processIndex.i)
    {
      if (this.UpdatePaused[processIndex.i] && this.UpdateProcesses[processIndex.i] != null)
      {
        this.UpdatePaused[processIndex.i] = false;
        ++num;
      }
    }
    processIndex.i = 0;
    processIndex.seg = Segment.LateUpdate;
    for (; processIndex.i < this._nextLateUpdateProcessSlot; ++processIndex.i)
    {
      if (this.LateUpdatePaused[processIndex.i] && this.LateUpdateProcesses[processIndex.i] != null)
      {
        this.LateUpdatePaused[processIndex.i] = false;
        ++num;
      }
    }
    processIndex.i = 0;
    processIndex.seg = Segment.FixedUpdate;
    for (; processIndex.i < this._nextFixedUpdateProcessSlot; ++processIndex.i)
    {
      if (this.FixedUpdatePaused[processIndex.i] && this.FixedUpdateProcesses[processIndex.i] != null)
      {
        this.FixedUpdatePaused[processIndex.i] = false;
        ++num;
      }
    }
    processIndex.i = 0;
    processIndex.seg = Segment.SlowUpdate;
    for (; processIndex.i < this._nextSlowUpdateProcessSlot; ++processIndex.i)
    {
      if (this.SlowUpdatePaused[processIndex.i] && this.SlowUpdateProcesses[processIndex.i] != null)
      {
        this.SlowUpdatePaused[processIndex.i] = false;
        ++num;
      }
    }
    return num;
  }

  public static int ResumeCoroutines(CoroutineHandle handle)
  {
    return !((UnityEngine.Object) Timing.ActiveInstances[(int) handle.Key] != (UnityEngine.Object) null) ? 0 : Timing.GetInstance(handle.Key).ResumeCoroutinesOnInstance(handle);
  }

  public int ResumeCoroutinesOnInstance(CoroutineHandle handle)
  {
    return !this._handleToIndex.ContainsKey(handle) || this.CoindexIsNull(this._handleToIndex[handle]) || !this.SetPause(this._handleToIndex[handle], false) ? 0 : 1;
  }

  public static int ResumeCoroutines(string tag)
  {
    return !((UnityEngine.Object) Timing._instance == (UnityEngine.Object) null) ? Timing._instance.ResumeCoroutinesOnInstance(tag) : 0;
  }

  public int ResumeCoroutinesOnInstance(string tag)
  {
    if (tag == null || !this._taggedProcesses.ContainsKey(tag))
      return 0;
    int num = 0;
    HashSet<CoroutineHandle>.Enumerator enumerator = this._taggedProcesses[tag].GetEnumerator();
    while (enumerator.MoveNext())
    {
      if (!this.CoindexIsNull(this._handleToIndex[enumerator.Current]) && this.SetPause(this._handleToIndex[enumerator.Current], false))
        ++num;
    }
    return num;
  }

  private bool UpdateTimeValues(Segment segment)
  {
    switch (segment)
    {
      case Segment.Update:
        if (this._currentUpdateFrame != Time.frameCount)
        {
          this.deltaTime = Time.deltaTime;
          this._lastUpdateTime += this.deltaTime;
          this.localTime = this._lastUpdateTime;
          this._currentUpdateFrame = Time.frameCount;
          return true;
        }
        this.deltaTime = Time.deltaTime;
        this.localTime = this._lastUpdateTime;
        return false;
      case Segment.FixedUpdate:
        this.deltaTime = Time.fixedDeltaTime;
        this.localTime = Time.fixedTime;
        if ((double) this._lastFixedUpdateTime + 9.9999997473787516E-05 >= (double) Time.fixedTime)
          return false;
        this._lastFixedUpdateTime = Time.fixedTime;
        return true;
      case Segment.LateUpdate:
        if (this._currentLateUpdateFrame != Time.frameCount)
        {
          this.deltaTime = Time.deltaTime;
          this._lastLateUpdateTime += this.deltaTime;
          this.localTime = this._lastLateUpdateTime;
          this._currentLateUpdateFrame = Time.frameCount;
          return true;
        }
        this.deltaTime = Time.deltaTime;
        this.localTime = this._lastLateUpdateTime;
        return false;
      case Segment.SlowUpdate:
        if (this._currentSlowUpdateFrame != Time.frameCount)
        {
          this.deltaTime = this._lastSlowUpdateDeltaTime = Time.realtimeSinceStartup - this._lastSlowUpdateTime;
          this.localTime = this._lastSlowUpdateTime = Time.realtimeSinceStartup;
          this._currentSlowUpdateFrame = Time.frameCount;
          return true;
        }
        this.deltaTime = this._lastSlowUpdateDeltaTime;
        this.localTime = this._lastSlowUpdateTime;
        return false;
      default:
        return true;
    }
  }

  private float GetSegmentTime(Segment segment)
  {
    switch (segment)
    {
      case Segment.Update:
        return this._currentUpdateFrame == Time.frameCount ? this._lastUpdateTime : this._lastUpdateTime + Time.deltaTime;
      case Segment.FixedUpdate:
        return Time.fixedTime;
      case Segment.LateUpdate:
        return this._currentUpdateFrame == Time.frameCount ? this._lastLateUpdateTime : this._lastLateUpdateTime + Time.deltaTime;
      case Segment.SlowUpdate:
        return Time.realtimeSinceStartup;
      default:
        return 0.0f;
    }
  }

  public static Timing GetInstance(byte ID)
  {
    return ID >= (byte) 16 /*0x10*/ ? (Timing) null : Timing.ActiveInstances[(int) ID];
  }

  private void AddTag(string tag, CoroutineHandle coindex)
  {
    this._processTags.Add(coindex, tag);
    if (this._taggedProcesses.ContainsKey(tag))
      this._taggedProcesses[tag].Add(coindex);
    else
      this._taggedProcesses.Add(tag, new HashSet<CoroutineHandle>()
      {
        coindex
      });
  }

  private void RemoveTag(CoroutineHandle coindex)
  {
    if (!this._processTags.ContainsKey(coindex))
      return;
    if (this._taggedProcesses[this._processTags[coindex]].Count > 1)
      this._taggedProcesses[this._processTags[coindex]].Remove(coindex);
    else
      this._taggedProcesses.Remove(this._processTags[coindex]);
    this._processTags.Remove(coindex);
  }

  private bool Nullify(Timing.ProcessIndex coindex)
  {
    switch (coindex.seg)
    {
      case Segment.Update:
        int num1 = this.UpdateProcesses[coindex.i] != null ? 1 : 0;
        this.UpdateProcesses[coindex.i] = (IEnumerator<float>) null;
        return num1 != 0;
      case Segment.FixedUpdate:
        int num2 = this.FixedUpdateProcesses[coindex.i] != null ? 1 : 0;
        this.FixedUpdateProcesses[coindex.i] = (IEnumerator<float>) null;
        return num2 != 0;
      case Segment.LateUpdate:
        int num3 = this.LateUpdateProcesses[coindex.i] != null ? 1 : 0;
        this.LateUpdateProcesses[coindex.i] = (IEnumerator<float>) null;
        return num3 != 0;
      case Segment.SlowUpdate:
        int num4 = this.SlowUpdateProcesses[coindex.i] != null ? 1 : 0;
        this.SlowUpdateProcesses[coindex.i] = (IEnumerator<float>) null;
        return num4 != 0;
      default:
        return false;
    }
  }

  private IEnumerator<float> CoindexExtract(Timing.ProcessIndex coindex)
  {
    switch (coindex.seg)
    {
      case Segment.Update:
        IEnumerator<float> updateProcess = this.UpdateProcesses[coindex.i];
        this.UpdateProcesses[coindex.i] = (IEnumerator<float>) null;
        return updateProcess;
      case Segment.FixedUpdate:
        IEnumerator<float> fixedUpdateProcess = this.FixedUpdateProcesses[coindex.i];
        this.FixedUpdateProcesses[coindex.i] = (IEnumerator<float>) null;
        return fixedUpdateProcess;
      case Segment.LateUpdate:
        IEnumerator<float> lateUpdateProcess = this.LateUpdateProcesses[coindex.i];
        this.LateUpdateProcesses[coindex.i] = (IEnumerator<float>) null;
        return lateUpdateProcess;
      case Segment.SlowUpdate:
        IEnumerator<float> slowUpdateProcess = this.SlowUpdateProcesses[coindex.i];
        this.SlowUpdateProcesses[coindex.i] = (IEnumerator<float>) null;
        return slowUpdateProcess;
      default:
        return (IEnumerator<float>) null;
    }
  }

  private IEnumerator<float> CoindexPeek(Timing.ProcessIndex coindex)
  {
    switch (coindex.seg)
    {
      case Segment.Update:
        return this.UpdateProcesses[coindex.i];
      case Segment.FixedUpdate:
        return this.FixedUpdateProcesses[coindex.i];
      case Segment.LateUpdate:
        return this.LateUpdateProcesses[coindex.i];
      case Segment.SlowUpdate:
        return this.SlowUpdateProcesses[coindex.i];
      default:
        return (IEnumerator<float>) null;
    }
  }

  private bool CoindexIsNull(Timing.ProcessIndex coindex)
  {
    switch (coindex.seg)
    {
      case Segment.Update:
        return this.UpdateProcesses[coindex.i] == null;
      case Segment.FixedUpdate:
        return this.FixedUpdateProcesses[coindex.i] == null;
      case Segment.LateUpdate:
        return this.LateUpdateProcesses[coindex.i] == null;
      case Segment.SlowUpdate:
        return this.SlowUpdateProcesses[coindex.i] == null;
      default:
        return true;
    }
  }

  private bool SetPause(Timing.ProcessIndex coindex, bool newPausedState)
  {
    if (this.CoindexPeek(coindex) == null)
      return false;
    switch (coindex.seg)
    {
      case Segment.Update:
        int num1 = this.UpdatePaused[coindex.i] ? 1 : 0;
        this.UpdatePaused[coindex.i] = newPausedState;
        if (!newPausedState)
          return num1 != 0;
        if ((double) this.UpdateProcesses[coindex.i].Current <= (double) this.GetSegmentTime(coindex.seg))
          return num1 != 0;
        this.UpdateProcesses[coindex.i] = this._InjectDelay(this.UpdateProcesses[coindex.i], this.UpdateProcesses[coindex.i].Current - this.GetSegmentTime(coindex.seg));
        return num1 != 0;
      case Segment.FixedUpdate:
        int num2 = this.FixedUpdatePaused[coindex.i] ? 1 : 0;
        this.FixedUpdatePaused[coindex.i] = newPausedState;
        if (!newPausedState)
          return num2 != 0;
        if ((double) this.FixedUpdateProcesses[coindex.i].Current <= (double) this.GetSegmentTime(coindex.seg))
          return num2 != 0;
        this.FixedUpdateProcesses[coindex.i] = this._InjectDelay(this.FixedUpdateProcesses[coindex.i], this.FixedUpdateProcesses[coindex.i].Current - this.GetSegmentTime(coindex.seg));
        return num2 != 0;
      case Segment.LateUpdate:
        int num3 = this.LateUpdatePaused[coindex.i] ? 1 : 0;
        this.LateUpdatePaused[coindex.i] = newPausedState;
        if (!newPausedState)
          return num3 != 0;
        if ((double) this.LateUpdateProcesses[coindex.i].Current <= (double) this.GetSegmentTime(coindex.seg))
          return num3 != 0;
        this.LateUpdateProcesses[coindex.i] = this._InjectDelay(this.LateUpdateProcesses[coindex.i], this.LateUpdateProcesses[coindex.i].Current - this.GetSegmentTime(coindex.seg));
        return num3 != 0;
      case Segment.SlowUpdate:
        int num4 = this.SlowUpdatePaused[coindex.i] ? 1 : 0;
        this.SlowUpdatePaused[coindex.i] = newPausedState;
        if (!newPausedState)
          return num4 != 0;
        if ((double) this.SlowUpdateProcesses[coindex.i].Current <= (double) this.GetSegmentTime(coindex.seg))
          return num4 != 0;
        this.SlowUpdateProcesses[coindex.i] = this._InjectDelay(this.SlowUpdateProcesses[coindex.i], this.SlowUpdateProcesses[coindex.i].Current - this.GetSegmentTime(coindex.seg));
        return num4 != 0;
      default:
        return false;
    }
  }

  private bool SetHeld(Timing.ProcessIndex coindex, bool newHeldState)
  {
    if (this.CoindexPeek(coindex) == null)
      return false;
    switch (coindex.seg)
    {
      case Segment.Update:
        int num1 = this.UpdateHeld[coindex.i] ? 1 : 0;
        this.UpdateHeld[coindex.i] = newHeldState;
        if (!newHeldState)
          return num1 != 0;
        if ((double) this.UpdateProcesses[coindex.i].Current <= (double) this.GetSegmentTime(coindex.seg))
          return num1 != 0;
        this.UpdateProcesses[coindex.i] = this._InjectDelay(this.UpdateProcesses[coindex.i], this.UpdateProcesses[coindex.i].Current - this.GetSegmentTime(coindex.seg));
        return num1 != 0;
      case Segment.FixedUpdate:
        int num2 = this.FixedUpdateHeld[coindex.i] ? 1 : 0;
        this.FixedUpdateHeld[coindex.i] = newHeldState;
        if (!newHeldState)
          return num2 != 0;
        if ((double) this.FixedUpdateProcesses[coindex.i].Current <= (double) this.GetSegmentTime(coindex.seg))
          return num2 != 0;
        this.FixedUpdateProcesses[coindex.i] = this._InjectDelay(this.FixedUpdateProcesses[coindex.i], this.FixedUpdateProcesses[coindex.i].Current - this.GetSegmentTime(coindex.seg));
        return num2 != 0;
      case Segment.LateUpdate:
        int num3 = this.LateUpdateHeld[coindex.i] ? 1 : 0;
        this.LateUpdateHeld[coindex.i] = newHeldState;
        if (!newHeldState)
          return num3 != 0;
        if ((double) this.LateUpdateProcesses[coindex.i].Current <= (double) this.GetSegmentTime(coindex.seg))
          return num3 != 0;
        this.LateUpdateProcesses[coindex.i] = this._InjectDelay(this.LateUpdateProcesses[coindex.i], this.LateUpdateProcesses[coindex.i].Current - this.GetSegmentTime(coindex.seg));
        return num3 != 0;
      case Segment.SlowUpdate:
        int num4 = this.SlowUpdateHeld[coindex.i] ? 1 : 0;
        this.SlowUpdateHeld[coindex.i] = newHeldState;
        if (!newHeldState)
          return num4 != 0;
        if ((double) this.SlowUpdateProcesses[coindex.i].Current <= (double) this.GetSegmentTime(coindex.seg))
          return num4 != 0;
        this.SlowUpdateProcesses[coindex.i] = this._InjectDelay(this.SlowUpdateProcesses[coindex.i], this.SlowUpdateProcesses[coindex.i].Current - this.GetSegmentTime(coindex.seg));
        return num4 != 0;
      default:
        return false;
    }
  }

  private IEnumerator<float> _InjectDelay(IEnumerator<float> proc, float delayTime)
  {
    yield return this.WaitForSecondsOnInstance(delayTime);
    Timing._tmpRef = (object) proc;
    Timing.ReplacementFunction = new Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>(Timing.ReturnTmpRefForRepFunc);
    yield return float.NaN;
  }

  private bool CoindexIsPaused(Timing.ProcessIndex coindex)
  {
    switch (coindex.seg)
    {
      case Segment.Update:
        return this.UpdatePaused[coindex.i];
      case Segment.FixedUpdate:
        return this.FixedUpdatePaused[coindex.i];
      case Segment.LateUpdate:
        return this.LateUpdatePaused[coindex.i];
      case Segment.SlowUpdate:
        return this.SlowUpdatePaused[coindex.i];
      default:
        return false;
    }
  }

  private bool CoindexIsHeld(Timing.ProcessIndex coindex)
  {
    switch (coindex.seg)
    {
      case Segment.Update:
        return this.UpdateHeld[coindex.i];
      case Segment.FixedUpdate:
        return this.FixedUpdateHeld[coindex.i];
      case Segment.LateUpdate:
        return this.LateUpdateHeld[coindex.i];
      case Segment.SlowUpdate:
        return this.SlowUpdateHeld[coindex.i];
      default:
        return false;
    }
  }

  private void CoindexReplace(Timing.ProcessIndex coindex, IEnumerator<float> replacement)
  {
    switch (coindex.seg)
    {
      case Segment.Update:
        this.UpdateProcesses[coindex.i] = replacement;
        break;
      case Segment.FixedUpdate:
        this.FixedUpdateProcesses[coindex.i] = replacement;
        break;
      case Segment.LateUpdate:
        this.LateUpdateProcesses[coindex.i] = replacement;
        break;
      case Segment.SlowUpdate:
        this.SlowUpdateProcesses[coindex.i] = replacement;
        break;
    }
  }

  public static float WaitForSeconds(float waitTime)
  {
    if (float.IsNaN(waitTime))
      waitTime = 0.0f;
    return Timing.LocalTime + waitTime;
  }

  public float WaitForSecondsOnInstance(float waitTime)
  {
    if (float.IsNaN(waitTime))
      waitTime = 0.0f;
    return this.localTime + waitTime;
  }

  public static float WaitUntilDone(CoroutineHandle otherCoroutine)
  {
    return Timing.WaitUntilDone(otherCoroutine, true);
  }

  public static float WaitUntilDone(CoroutineHandle otherCoroutine, bool warnOnIssue)
  {
    Timing instance = Timing.GetInstance(otherCoroutine.Key);
    if (!((UnityEngine.Object) instance != (UnityEngine.Object) null) || !instance._handleToIndex.ContainsKey(otherCoroutine))
      return float.NegativeInfinity;
    if (instance.CoindexIsNull(instance._handleToIndex[otherCoroutine]))
      return 0.0f;
    if (!instance._waitingTriggers.ContainsKey(otherCoroutine))
    {
      instance.CoindexReplace(instance._handleToIndex[otherCoroutine], instance._StartWhenDone(otherCoroutine, instance.CoindexPeek(instance._handleToIndex[otherCoroutine])));
      instance._waitingTriggers.Add(otherCoroutine, new HashSet<CoroutineHandle>());
    }
    if (instance.currentCoroutine == otherCoroutine || !instance.currentCoroutine.IsValid)
      return float.NegativeInfinity;
    instance._waitingTriggers[otherCoroutine].Add(instance.currentCoroutine);
    if (!instance._allWaiting.Contains(instance.currentCoroutine))
      instance._allWaiting.Add(instance.currentCoroutine);
    instance.SetHeld(instance._handleToIndex[instance.currentCoroutine], true);
    instance.SwapToLast(otherCoroutine, instance.currentCoroutine);
    return float.NaN;
  }

  private IEnumerator<float> _StartWhenDone(CoroutineHandle handle, IEnumerator<float> proc)
  {
    if (this._waitingTriggers.ContainsKey(handle))
    {
      try
      {
        if ((double) proc.Current > (double) this.localTime)
          yield return proc.Current;
        while (proc.MoveNext())
          yield return proc.Current;
      }
      finally
      {
        this.CloseWaitingProcess(handle);
      }
    }
  }

  private void SwapToLast(CoroutineHandle firstHandle, CoroutineHandle lastHandle)
  {
    if ((int) firstHandle.Key != (int) lastHandle.Key)
      return;
    Timing.ProcessIndex processIndex1 = this._handleToIndex[firstHandle];
    Timing.ProcessIndex processIndex2 = this._handleToIndex[lastHandle];
    if (processIndex1.seg != processIndex2.seg || processIndex1.i < processIndex2.i)
      return;
    IEnumerator<float> replacement = this.CoindexPeek(processIndex1);
    this.CoindexReplace(processIndex1, this.CoindexPeek(processIndex2));
    this.CoindexReplace(processIndex2, replacement);
    this._indexToHandle[processIndex1] = lastHandle;
    this._indexToHandle[processIndex2] = firstHandle;
    this._handleToIndex[firstHandle] = processIndex2;
    this._handleToIndex[lastHandle] = processIndex1;
    bool newPausedState = this.SetPause(processIndex1, this.CoindexIsPaused(processIndex2));
    this.SetPause(processIndex2, newPausedState);
    bool newHeldState = this.SetHeld(processIndex1, this.CoindexIsHeld(processIndex2));
    this.SetHeld(processIndex2, newHeldState);
    if (this._waitingTriggers.ContainsKey(lastHandle))
    {
      HashSet<CoroutineHandle>.Enumerator enumerator = this._waitingTriggers[lastHandle].GetEnumerator();
      while (enumerator.MoveNext())
        this.SwapToLast(lastHandle, enumerator.Current);
    }
    if (!this._allWaiting.Contains(firstHandle))
      return;
    Dictionary<CoroutineHandle, HashSet<CoroutineHandle>>.Enumerator enumerator1 = this._waitingTriggers.GetEnumerator();
    while (enumerator1.MoveNext())
    {
      KeyValuePair<CoroutineHandle, HashSet<CoroutineHandle>> current = enumerator1.Current;
      HashSet<CoroutineHandle>.Enumerator enumerator2 = current.Value.GetEnumerator();
      while (enumerator2.MoveNext())
      {
        if (enumerator2.Current == firstHandle)
        {
          current = enumerator1.Current;
          this.SwapToLast(current.Key, firstHandle);
        }
      }
    }
  }

  private void CloseWaitingProcess(CoroutineHandle handle)
  {
    if (!this._waitingTriggers.ContainsKey(handle))
      return;
    HashSet<CoroutineHandle>.Enumerator enumerator = this._waitingTriggers[handle].GetEnumerator();
    this._waitingTriggers.Remove(handle);
    while (enumerator.MoveNext())
    {
      if (this._handleToIndex.ContainsKey(enumerator.Current) && !this.HandleIsInWaitingList(enumerator.Current))
      {
        this.SetHeld(this._handleToIndex[enumerator.Current], false);
        this._allWaiting.Remove(enumerator.Current);
      }
    }
  }

  private bool HandleIsInWaitingList(CoroutineHandle handle)
  {
    Dictionary<CoroutineHandle, HashSet<CoroutineHandle>>.Enumerator enumerator = this._waitingTriggers.GetEnumerator();
    while (enumerator.MoveNext())
    {
      if (enumerator.Current.Value.Contains(handle))
        return true;
    }
    return false;
  }

  private static IEnumerator<float> ReturnTmpRefForRepFunc(
    IEnumerator<float> coptr,
    CoroutineHandle handle)
  {
    return Timing._tmpRef as IEnumerator<float>;
  }

  public static float WaitUntilDone(AsyncOperation operation)
  {
    if (operation == null || operation.isDone)
      return float.NaN;
    CoroutineHandle currentCoroutine = Timing.CurrentCoroutine;
    Timing instance = Timing.GetInstance(Timing.CurrentCoroutine.Key);
    if ((UnityEngine.Object) instance == (UnityEngine.Object) null)
      return float.NaN;
    Timing._tmpRef = (object) Timing._StartWhenDone(operation, instance.CoindexPeek(instance._handleToIndex[currentCoroutine]));
    Timing.ReplacementFunction = new Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>(Timing.ReturnTmpRefForRepFunc);
    return float.NaN;
  }

  private static IEnumerator<float> _StartWhenDone(
    AsyncOperation operation,
    IEnumerator<float> pausedProc)
  {
    while (!operation.isDone)
      yield return float.NegativeInfinity;
    Timing._tmpRef = (object) pausedProc;
    Timing.ReplacementFunction = new Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>(Timing.ReturnTmpRefForRepFunc);
    yield return float.NaN;
  }

  public static float WaitUntilDone(CustomYieldInstruction operation)
  {
    if (operation == null || !operation.keepWaiting)
      return float.NaN;
    CoroutineHandle currentCoroutine = Timing.CurrentCoroutine;
    Timing instance = Timing.GetInstance(Timing.CurrentCoroutine.Key);
    if ((UnityEngine.Object) instance == (UnityEngine.Object) null)
      return float.NaN;
    Timing._tmpRef = (object) Timing._StartWhenDone(operation, instance.CoindexPeek(instance._handleToIndex[currentCoroutine]));
    Timing.ReplacementFunction = new Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>(Timing.ReturnTmpRefForRepFunc);
    return float.NaN;
  }

  private static IEnumerator<float> _StartWhenDone(
    CustomYieldInstruction operation,
    IEnumerator<float> pausedProc)
  {
    while (operation.keepWaiting)
      yield return float.NegativeInfinity;
    Timing._tmpRef = (object) pausedProc;
    Timing.ReplacementFunction = new Func<IEnumerator<float>, CoroutineHandle, IEnumerator<float>>(Timing.ReturnTmpRefForRepFunc);
    yield return float.NaN;
  }

  public bool LockCoroutine(CoroutineHandle coroutine, CoroutineHandle key)
  {
    if ((int) coroutine.Key != (int) this._instanceID || key == new CoroutineHandle() || key.Key != (byte) 0)
      return false;
    if (!this._waitingTriggers.ContainsKey(key))
      this._waitingTriggers.Add(key, new HashSet<CoroutineHandle>()
      {
        coroutine
      });
    else
      this._waitingTriggers[key].Add(coroutine);
    this._allWaiting.Add(coroutine);
    this.SetHeld(this._handleToIndex[coroutine], true);
    return true;
  }

  public bool UnlockCoroutine(CoroutineHandle coroutine, CoroutineHandle key)
  {
    if ((int) coroutine.Key != (int) this._instanceID || key == new CoroutineHandle() || !this._handleToIndex.ContainsKey(coroutine) || !this._waitingTriggers.ContainsKey(key))
      return false;
    if (this._waitingTriggers[key].Count == 1)
      this._waitingTriggers.Remove(key);
    else
      this._waitingTriggers[key].Remove(coroutine);
    if (!this.HandleIsInWaitingList(coroutine))
    {
      this.SetHeld(this._handleToIndex[coroutine], false);
      this._allWaiting.Remove(coroutine);
    }
    return true;
  }

  public static CoroutineHandle CallDelayed(float delay, Action action)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._DelayedCall(delay, action, (GameObject) null)) : new CoroutineHandle();
  }

  public CoroutineHandle CallDelayedOnInstance(float delay, Action action)
  {
    return action != null ? this.RunCoroutineOnInstance(this._DelayedCall(delay, action, (GameObject) null)) : new CoroutineHandle();
  }

  public static CoroutineHandle CallDelayed(float delay, Action action, GameObject cancelWith)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._DelayedCall(delay, action, cancelWith)) : new CoroutineHandle();
  }

  public CoroutineHandle CallDelayedOnInstance(float delay, Action action, GameObject cancelWith)
  {
    return action != null ? this.RunCoroutineOnInstance(this._DelayedCall(delay, action, cancelWith)) : new CoroutineHandle();
  }

  public static CoroutineHandle CallDelayed(float delay, Segment segment, Action action)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._DelayedCall(delay, action, (GameObject) null), segment) : new CoroutineHandle();
  }

  public CoroutineHandle CallDelayedOnInstance(float delay, Segment segment, Action action)
  {
    return action != null ? this.RunCoroutineOnInstance(this._DelayedCall(delay, action, (GameObject) null), segment) : new CoroutineHandle();
  }

  public static CoroutineHandle CallDelayed(
    float delay,
    Segment segment,
    Action action,
    GameObject gameObject)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._DelayedCall(delay, action, gameObject), segment) : new CoroutineHandle();
  }

  public CoroutineHandle CallDelayedOnInstance(
    float delay,
    Segment segment,
    Action action,
    GameObject gameObject)
  {
    return action != null ? this.RunCoroutineOnInstance(this._DelayedCall(delay, action, gameObject), segment) : new CoroutineHandle();
  }

  private IEnumerator<float> _DelayedCall(float delay, Action action, GameObject cancelWith)
  {
    yield return this.WaitForSecondsOnInstance(delay);
    if (cancelWith == null || (UnityEngine.Object) cancelWith != (UnityEngine.Object) null)
      action();
  }

  public static CoroutineHandle CallPeriodically(
    float timeframe,
    float period,
    Action action,
    Action onDone = null)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuously(timeframe, period, action, onDone), Segment.Update) : new CoroutineHandle();
  }

  public CoroutineHandle CallPeriodicallyOnInstance(
    float timeframe,
    float period,
    Action action,
    Action onDone = null)
  {
    return action != null ? this.RunCoroutineOnInstance(this._CallContinuously(timeframe, period, action, onDone), Segment.Update) : new CoroutineHandle();
  }

  public static CoroutineHandle CallPeriodically(
    float timeframe,
    float period,
    Action action,
    Segment segment,
    Action onDone = null)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuously(timeframe, period, action, onDone), segment) : new CoroutineHandle();
  }

  public CoroutineHandle CallPeriodicallyOnInstance(
    float timeframe,
    float period,
    Action action,
    Segment segment,
    Action onDone = null)
  {
    return action != null ? this.RunCoroutineOnInstance(this._CallContinuously(timeframe, period, action, onDone), segment) : new CoroutineHandle();
  }

  public static CoroutineHandle CallPeriodicallyUpdate(
    float period,
    Action action,
    bool awake,
    Action onDone = null)
  {
    return awake ? (action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuouslyAwake(float.MaxValue, period, action, onDone), Segment.Update) : new CoroutineHandle()) : (action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuously(float.MaxValue, period, action, onDone), Segment.Update) : new CoroutineHandle());
  }

  public static CoroutineHandle CallPeriodicallyUpdate(
    float timeFrame,
    float period,
    bool awake,
    Action action,
    Action onDone = null)
  {
    return awake ? (action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuouslyAwake(timeFrame, period, action, onDone), Segment.Update) : new CoroutineHandle()) : (action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuously(timeFrame, period, action, onDone), Segment.Update) : new CoroutineHandle());
  }

  public static CoroutineHandle CallPeriodicallyFixedUpdate(
    float period,
    Action action,
    bool awake,
    Action onDone = null)
  {
    return awake ? (action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuouslyAwake(float.MaxValue, period, action, onDone), Segment.FixedUpdate) : new CoroutineHandle()) : (action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuously(float.MaxValue, period, action, onDone), Segment.FixedUpdate) : new CoroutineHandle());
  }

  public static CoroutineHandle CallPeriodicallyAwake(
    float timeframe,
    float period,
    Action action,
    Action onDone = null,
    Segment segmen = Segment.Update)
  {
    if (action == null)
      return new CoroutineHandle();
    CoroutineHandle handle = new CoroutineHandle(Timing.Instance._instanceID);
    return Timing.Instance.RunCoroutineInternal(Timing.Instance._CallContinuouslyAwake(timeframe, period, action, onDone), segmen, (string) null, handle, false);
  }

  public static void CallPeriodicallyAwakeWithPrewarm(
    float timeframe,
    float period,
    Action<CoroutineHandle> handleCallBack,
    Action action,
    Action onDone = null,
    Segment segmen = Segment.Update)
  {
    if (handleCallBack == null)
    {
      Debug.LogError((object) "handleCallBack can not be null");
    }
    else
    {
      if (action == null)
        handleCallBack(new CoroutineHandle());
      CoroutineHandle handle = new CoroutineHandle(Timing.Instance._instanceID);
      if (handleCallBack != null)
        handleCallBack(handle);
      Timing.Instance.RunCoroutineInternal(Timing.Instance._CallContinuouslyAwake(timeframe, period, action, onDone), segmen, (string) null, handle, true);
    }
  }

  public static CoroutineHandle CallContinuously(float timeframe, Action action, Action onDone = null)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuously(timeframe, 0.0f, action, onDone), Segment.Update) : new CoroutineHandle();
  }

  public CoroutineHandle CallContinuouslyOnInstance(float timeframe, Action action, Action onDone = null)
  {
    return action != null ? this.RunCoroutineOnInstance(this._CallContinuously(timeframe, 0.0f, action, onDone), Segment.Update) : new CoroutineHandle();
  }

  public static CoroutineHandle CallContinuously(
    float timeframe,
    Action action,
    Segment timing,
    Action onDone = null)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuously(timeframe, 0.0f, action, onDone), timing) : new CoroutineHandle();
  }

  public CoroutineHandle CallContinuouslyOnInstance(
    float timeframe,
    Action action,
    Segment timing,
    Action onDone = null)
  {
    return action != null ? this.RunCoroutineOnInstance(this._CallContinuously(timeframe, 0.0f, action, onDone), timing) : new CoroutineHandle();
  }

  public static CoroutineHandle CallPeriodically(
    float timeframe,
    float period,
    Action action,
    GameObject cancelWith,
    Segment segment,
    Action onDone = null)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuously(timeframe, period, action, onDone, cancelWith), Segment.Update) : new CoroutineHandle();
  }

  public CoroutineHandle CallPeriodicallyOnInstance(
    float timeframe,
    float period,
    Action action,
    GameObject cancelWith,
    Segment segment,
    Action onDone = null)
  {
    return action != null ? this.RunCoroutineOnInstance(this._CallContinuously(timeframe, period, action, onDone, cancelWith), segment) : new CoroutineHandle();
  }

  private IEnumerator<float> _CallContinuously(
    float timeframe,
    float period,
    Action action,
    Action onDone,
    GameObject cancelWith = null)
  {
    double startTime = (double) this.localTime;
    while ((double) this.localTime <= startTime + (double) timeframe)
    {
      yield return this.WaitForSecondsOnInstance(period);
      if (cancelWith == null || (UnityEngine.Object) cancelWith != (UnityEngine.Object) null)
        action();
    }
    if (onDone != null)
      onDone();
  }

  private IEnumerator<float> _CallContinuouslyAwake(
    float timeframe,
    float period,
    Action action,
    Action onDone,
    GameObject cancelWith = null)
  {
    double startTime = (double) this.localTime;
    while ((double) this.localTime <= startTime + (double) timeframe)
    {
      if (cancelWith == null || (UnityEngine.Object) cancelWith != (UnityEngine.Object) null)
        action();
      yield return this.WaitForSecondsOnInstance(period);
    }
    if (onDone != null)
      onDone();
  }

  public static CoroutineHandle CallPeriodically<T>(
    T reference,
    float timeframe,
    float period,
    Action<T> action,
    Action<T> onDone = null)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuously<T>(reference, timeframe, period, action, onDone), Segment.Update) : new CoroutineHandle();
  }

  public CoroutineHandle CallPeriodicallyOnInstance<T>(
    T reference,
    float timeframe,
    float period,
    Action<T> action,
    Action<T> onDone = null)
  {
    return action != null ? this.RunCoroutineOnInstance(this._CallContinuously<T>(reference, timeframe, period, action, onDone), Segment.Update) : new CoroutineHandle();
  }

  public static CoroutineHandle CallPeriodically<T>(
    T reference,
    float timeframe,
    float period,
    Action<T> action,
    Segment timing,
    Action<T> onDone = null)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuously<T>(reference, timeframe, period, action, onDone), timing) : new CoroutineHandle();
  }

  public CoroutineHandle CallPeriodicallyOnInstance<T>(
    T reference,
    float timeframe,
    float period,
    Action<T> action,
    Segment timing,
    Action<T> onDone = null)
  {
    return action != null ? this.RunCoroutineOnInstance(this._CallContinuously<T>(reference, timeframe, period, action, onDone), timing) : new CoroutineHandle();
  }

  public static CoroutineHandle CallContinuously<T>(
    T reference,
    float timeframe,
    Action<T> action,
    Action<T> onDone = null)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuously<T>(reference, timeframe, 0.0f, action, onDone), Segment.Update) : new CoroutineHandle();
  }

  public CoroutineHandle CallContinuouslyOnInstance<T>(
    T reference,
    float timeframe,
    Action<T> action,
    Action<T> onDone = null)
  {
    return action != null ? this.RunCoroutineOnInstance(this._CallContinuously<T>(reference, timeframe, 0.0f, action, onDone), Segment.Update) : new CoroutineHandle();
  }

  public static CoroutineHandle CallContinuously<T>(
    T reference,
    float timeframe,
    Action<T> action,
    Segment timing,
    Action<T> onDone = null)
  {
    return action != null ? Timing.RunCoroutine(Timing.Instance._CallContinuously<T>(reference, timeframe, 0.0f, action, onDone), timing) : new CoroutineHandle();
  }

  public CoroutineHandle CallContinuouslyOnInstance<T>(
    T reference,
    float timeframe,
    Action<T> action,
    Segment timing,
    Action<T> onDone = null)
  {
    return action != null ? this.RunCoroutineOnInstance(this._CallContinuously<T>(reference, timeframe, 0.0f, action, onDone), timing) : new CoroutineHandle();
  }

  private IEnumerator<float> _CallContinuously<T>(
    T reference,
    float timeframe,
    float period,
    Action<T> action,
    Action<T> onDone = null)
  {
    double startTime = (double) this.localTime;
    while ((double) this.localTime <= startTime + (double) timeframe)
    {
      yield return this.WaitForSecondsOnInstance(period);
      action(reference);
    }
    if (onDone != null)
      onDone(reference);
  }

  [Obsolete("Unity coroutine function, use RunCoroutine instead.", true)]
  public new Coroutine StartCoroutine(IEnumerator routine) => (Coroutine) null;

  [Obsolete("Unity coroutine function, use RunCoroutine instead.", true)]
  public new Coroutine StartCoroutine(string methodName, object value) => (Coroutine) null;

  [Obsolete("Unity coroutine function, use RunCoroutine instead.", true)]
  public new Coroutine StartCoroutine(string methodName) => (Coroutine) null;

  [Obsolete("Unity coroutine function, use RunCoroutine instead.", true)]
  public new Coroutine StartCoroutine_Auto(IEnumerator routine) => (Coroutine) null;

  [Obsolete("Unity coroutine function, use KillCoroutines instead.", true)]
  public new void StopCoroutine(string methodName)
  {
  }

  [Obsolete("Unity coroutine function, use KillCoroutines instead.", true)]
  public new void StopCoroutine(IEnumerator routine)
  {
  }

  [Obsolete("Unity coroutine function, use KillCoroutines instead.", true)]
  public new void StopCoroutine(Coroutine routine)
  {
  }

  [Obsolete("Unity coroutine function, use KillCoroutines instead.", true)]
  public new void StopAllCoroutines()
  {
  }

  [Obsolete("Use your own GameObject for this.", true)]
  public new static void Destroy(UnityEngine.Object obj)
  {
  }

  [Obsolete("Use your own GameObject for this.", true)]
  public new static void Destroy(UnityEngine.Object obj, float f)
  {
  }

  [Obsolete("Use your own GameObject for this.", true)]
  public new static void DestroyObject(UnityEngine.Object obj)
  {
  }

  [Obsolete("Use your own GameObject for this.", true)]
  public new static void DestroyObject(UnityEngine.Object obj, float f)
  {
  }

  [Obsolete("Use your own GameObject for this.", true)]
  public new static void DestroyImmediate(UnityEngine.Object obj)
  {
  }

  [Obsolete("Use your own GameObject for this.", true)]
  public new static void DestroyImmediate(UnityEngine.Object obj, bool b)
  {
  }

  [Obsolete("Use your own GameObject for this.", true)]
  public static void Instantiate(UnityEngine.Object obj)
  {
  }

  [Obsolete("Use your own GameObject for this.", true)]
  public static void Instantiate(UnityEngine.Object original, Vector3 position, Quaternion rotation)
  {
  }

  [Obsolete("Use your own GameObject for this.", true)]
  public static void Instantiate<T>(T original) where T : UnityEngine.Object
  {
  }

  [Obsolete("Just.. no.", true)]
  public new static T FindObjectOfType<T>() where T : UnityEngine.Object => default (T);

  [Obsolete("Just.. no.", true)]
  public new static UnityEngine.Object FindObjectOfType(System.Type t) => (UnityEngine.Object) null;

  [Obsolete("Just.. no.", true)]
  public new static T[] FindObjectsOfType<T>() where T : UnityEngine.Object => (T[]) null;

  [Obsolete("Just.. no.", true)]
  public new static UnityEngine.Object[] FindObjectsOfType(System.Type t) => (UnityEngine.Object[]) null;

  [Obsolete("Just.. no.", true)]
  public new static void print(object message)
  {
  }

  private struct ProcessIndex : IEquatable<Timing.ProcessIndex>
  {
    public Segment seg;
    public int i;

    public bool Equals(Timing.ProcessIndex other) => this.seg == other.seg && this.i == other.i;

    public override bool Equals(object other)
    {
      return other is Timing.ProcessIndex other1 && this.Equals(other1);
    }

    public static bool operator ==(Timing.ProcessIndex a, Timing.ProcessIndex b)
    {
      return a.seg == b.seg && a.i == b.i;
    }

    public static bool operator !=(Timing.ProcessIndex a, Timing.ProcessIndex b)
    {
      return a.seg != b.seg || a.i != b.i;
    }

    public override int GetHashCode() => (int) (this.seg - 2) * 715827882 + this.i;
  }
}

// Decompiled with JetBrains decompiler
// Type: Spine.EventQueue
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Spine;

internal class EventQueue
{
  private readonly List<EventQueue.EventQueueEntry> eventQueueEntries = new List<EventQueue.EventQueueEntry>();
  internal bool drainDisabled;
  private readonly AnimationState state;
  private readonly Pool<TrackEntry> trackEntryPool;

  internal event Action AnimationsChanged;

  internal EventQueue(
    AnimationState state,
    Action HandleAnimationsChanged,
    Pool<TrackEntry> trackEntryPool)
  {
    this.state = state;
    this.AnimationsChanged += HandleAnimationsChanged;
    this.trackEntryPool = trackEntryPool;
  }

  internal void Start(TrackEntry entry)
  {
    this.eventQueueEntries.Add(new EventQueue.EventQueueEntry(EventQueue.EventType.Start, entry));
    if (this.AnimationsChanged == null)
      return;
    this.AnimationsChanged();
  }

  internal void Interrupt(TrackEntry entry)
  {
    this.eventQueueEntries.Add(new EventQueue.EventQueueEntry(EventQueue.EventType.Interrupt, entry));
  }

  internal void End(TrackEntry entry)
  {
    this.eventQueueEntries.Add(new EventQueue.EventQueueEntry(EventQueue.EventType.End, entry));
    if (this.AnimationsChanged == null)
      return;
    this.AnimationsChanged();
  }

  internal void Dispose(TrackEntry entry)
  {
    this.eventQueueEntries.Add(new EventQueue.EventQueueEntry(EventQueue.EventType.Dispose, entry));
  }

  internal void Complete(TrackEntry entry)
  {
    this.eventQueueEntries.Add(new EventQueue.EventQueueEntry(EventQueue.EventType.Complete, entry));
  }

  internal void Event(TrackEntry entry, Spine.Event e)
  {
    this.eventQueueEntries.Add(new EventQueue.EventQueueEntry(EventQueue.EventType.Event, entry, e));
  }

  internal void Drain()
  {
    if (this.drainDisabled)
      return;
    this.drainDisabled = true;
    List<EventQueue.EventQueueEntry> eventQueueEntries = this.eventQueueEntries;
    AnimationState state = this.state;
    for (int index = 0; index < eventQueueEntries.Count; ++index)
    {
      EventQueue.EventQueueEntry eventQueueEntry = eventQueueEntries[index];
      TrackEntry entry = eventQueueEntry.entry;
      switch (eventQueueEntry.type)
      {
        case EventQueue.EventType.Start:
          entry.OnStart();
          state.OnStart(entry);
          break;
        case EventQueue.EventType.Interrupt:
          entry.OnInterrupt();
          state.OnInterrupt(entry);
          break;
        case EventQueue.EventType.End:
          entry.OnEnd();
          state.OnEnd(entry);
          goto case EventQueue.EventType.Dispose;
        case EventQueue.EventType.Dispose:
          entry.OnDispose();
          state.OnDispose(entry);
          this.trackEntryPool.Free(entry);
          break;
        case EventQueue.EventType.Complete:
          entry.OnComplete();
          state.OnComplete(entry);
          break;
        case EventQueue.EventType.Event:
          entry.OnEvent(eventQueueEntry.e);
          state.OnEvent(entry, eventQueueEntry.e);
          break;
      }
    }
    this.eventQueueEntries.Clear();
    this.drainDisabled = false;
  }

  internal void Clear() => this.eventQueueEntries.Clear();

  private struct EventQueueEntry(EventQueue.EventType eventType, TrackEntry trackEntry, Spine.Event e = null)
  {
    public EventQueue.EventType type = eventType;
    public TrackEntry entry = trackEntry;
    public Spine.Event e = e;
  }

  private enum EventType
  {
    Start,
    Interrupt,
    End,
    Dispose,
    Complete,
    Event,
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.SceneInteractiveStatusChangePush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SceneInteractiveStatusChangePush : 
  IMessage<SceneInteractiveStatusChangePush>,
  IMessage,
  IEquatable<SceneInteractiveStatusChangePush>,
  IDeepCloneable<SceneInteractiveStatusChangePush>
{
  private static readonly MessageParser<SceneInteractiveStatusChangePush> _parser = new MessageParser<SceneInteractiveStatusChangePush>((Func<SceneInteractiveStatusChangePush>) (() => new SceneInteractiveStatusChangePush()));
  private UnknownFieldSet _unknownFields;
  public const int StatusFieldNumber = 1;
  private RoomInteractiveStatus status_;

  [DebuggerNonUserCode]
  public static MessageParser<SceneInteractiveStatusChangePush> Parser
  {
    get => SceneInteractiveStatusChangePush._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[106];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SceneInteractiveStatusChangePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public SceneInteractiveStatusChangePush()
  {
  }

  [DebuggerNonUserCode]
  public SceneInteractiveStatusChangePush(SceneInteractiveStatusChangePush other)
    : this()
  {
    this.status_ = other.status_ != null ? other.status_.Clone() : (RoomInteractiveStatus) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SceneInteractiveStatusChangePush Clone() => new SceneInteractiveStatusChangePush(this);

  [DebuggerNonUserCode]
  public RoomInteractiveStatus Status
  {
    get => this.status_;
    set => this.status_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as SceneInteractiveStatusChangePush);
  }

  [DebuggerNonUserCode]
  public bool Equals(SceneInteractiveStatusChangePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Status, (object) other.Status) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.status_ != null)
      hashCode ^= this.Status.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.status_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Status);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.status_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Status);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SceneInteractiveStatusChangePush other)
  {
    if (other == null)
      return;
    if (other.status_ != null)
    {
      if (this.status_ == null)
        this.Status = new RoomInteractiveStatus();
      this.Status.MergeFrom(other.Status);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.status_ == null)
          this.Status = new RoomInteractiveStatus();
        input.ReadMessage((IMessage) this.Status);
      }
    }
  }
}

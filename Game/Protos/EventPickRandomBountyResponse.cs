// Decompiled with JetBrains decompiler
// Type: Protos.EventPickRandomBountyResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class EventPickRandomBountyResponse : 
  IMessage<EventPickRandomBountyResponse>,
  IMessage,
  IEquatable<EventPickRandomBountyResponse>,
  IDeepCloneable<EventPickRandomBountyResponse>
{
  private static readonly MessageParser<EventPickRandomBountyResponse> _parser = new MessageParser<EventPickRandomBountyResponse>((Func<EventPickRandomBountyResponse>) (() => new EventPickRandomBountyResponse()));
  private UnknownFieldSet _unknownFields;
  public const int BountyInfoFieldNumber = 1;
  private BountyInEvent bountyInfo_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<EventPickRandomBountyResponse> Parser
  {
    get => EventPickRandomBountyResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[74];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => EventPickRandomBountyResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public EventPickRandomBountyResponse()
  {
  }

  [DebuggerNonUserCode]
  public EventPickRandomBountyResponse(EventPickRandomBountyResponse other)
    : this()
  {
    this.bountyInfo_ = other.bountyInfo_ != null ? other.bountyInfo_.Clone() : (BountyInEvent) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public EventPickRandomBountyResponse Clone() => new EventPickRandomBountyResponse(this);

  [DebuggerNonUserCode]
  public BountyInEvent BountyInfo
  {
    get => this.bountyInfo_;
    set => this.bountyInfo_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as EventPickRandomBountyResponse);

  [DebuggerNonUserCode]
  public bool Equals(EventPickRandomBountyResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.BountyInfo, (object) other.BountyInfo) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.bountyInfo_ != null)
      hashCode ^= this.BountyInfo.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.bountyInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.BountyInfo);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.bountyInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.BountyInfo);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(EventPickRandomBountyResponse other)
  {
    if (other == null)
      return;
    if (other.bountyInfo_ != null)
    {
      if (this.bountyInfo_ == null)
        this.BountyInfo = new BountyInEvent();
      this.BountyInfo.MergeFrom(other.BountyInfo);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 10:
          if (this.bountyInfo_ == null)
            this.BountyInfo = new BountyInEvent();
          input.ReadMessage((IMessage) this.BountyInfo);
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

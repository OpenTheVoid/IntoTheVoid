// Decompiled with JetBrains decompiler
// Type: Protos.ActivityPickRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ActivityPickRewardRequest : 
  IMessage<ActivityPickRewardRequest>,
  IMessage,
  IEquatable<ActivityPickRewardRequest>,
  IDeepCloneable<ActivityPickRewardRequest>
{
  private static readonly MessageParser<ActivityPickRewardRequest> _parser = new MessageParser<ActivityPickRewardRequest>((Func<ActivityPickRewardRequest>) (() => new ActivityPickRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ActivityIDFieldNumber = 1;
  private int activityID_;

  [DebuggerNonUserCode]
  public static MessageParser<ActivityPickRewardRequest> Parser
  {
    get => ActivityPickRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ActivityShootReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ActivityPickRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ActivityPickRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public ActivityPickRewardRequest(ActivityPickRewardRequest other)
    : this()
  {
    this.activityID_ = other.activityID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ActivityPickRewardRequest Clone() => new ActivityPickRewardRequest(this);

  [DebuggerNonUserCode]
  public int ActivityID
  {
    get => this.activityID_;
    set => this.activityID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ActivityPickRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(ActivityPickRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ActivityID == other.ActivityID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ActivityID != 0)
      hashCode ^= this.ActivityID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ActivityID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ActivityID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ActivityID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ActivityID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ActivityPickRewardRequest other)
  {
    if (other == null)
      return;
    if (other.ActivityID != 0)
      this.ActivityID = other.ActivityID;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.ActivityID = input.ReadInt32();
    }
  }
}

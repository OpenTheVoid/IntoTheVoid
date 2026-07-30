// Decompiled with JetBrains decompiler
// Type: Protos.V2BattlePassTaskRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class V2BattlePassTaskRewardRequest : 
  IMessage<V2BattlePassTaskRewardRequest>,
  IMessage,
  IEquatable<V2BattlePassTaskRewardRequest>,
  IDeepCloneable<V2BattlePassTaskRewardRequest>
{
  private static readonly MessageParser<V2BattlePassTaskRewardRequest> _parser = new MessageParser<V2BattlePassTaskRewardRequest>((Func<V2BattlePassTaskRewardRequest>) (() => new V2BattlePassTaskRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TaskIDFieldNumber = 1;
  private int taskID_;

  [DebuggerNonUserCode]
  public static MessageParser<V2BattlePassTaskRewardRequest> Parser
  {
    get => V2BattlePassTaskRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[24];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => V2BattlePassTaskRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public V2BattlePassTaskRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public V2BattlePassTaskRewardRequest(V2BattlePassTaskRewardRequest other)
    : this()
  {
    this.taskID_ = other.taskID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public V2BattlePassTaskRewardRequest Clone() => new V2BattlePassTaskRewardRequest(this);

  [DebuggerNonUserCode]
  public int TaskID
  {
    get => this.taskID_;
    set => this.taskID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as V2BattlePassTaskRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(V2BattlePassTaskRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TaskID == other.TaskID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.TaskID != 0)
      hashCode ^= this.TaskID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.TaskID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.TaskID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.TaskID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TaskID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(V2BattlePassTaskRewardRequest other)
  {
    if (other == null)
      return;
    if (other.TaskID != 0)
      this.TaskID = other.TaskID;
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
        this.TaskID = input.ReadInt32();
    }
  }
}

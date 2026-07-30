// Decompiled with JetBrains decompiler
// Type: Protos.ScienceTreeNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ScienceTreeNode : 
  IMessage<ScienceTreeNode>,
  IMessage,
  IEquatable<ScienceTreeNode>,
  IDeepCloneable<ScienceTreeNode>
{
  private static readonly MessageParser<ScienceTreeNode> _parser = new MessageParser<ScienceTreeNode>((Func<ScienceTreeNode>) (() => new ScienceTreeNode()));
  private UnknownFieldSet _unknownFields;
  public const int NodeIDFieldNumber = 1;
  private int nodeID_;
  public const int ConditionFieldNumber = 2;
  private static readonly FieldCodec<NodeCondition> _repeated_condition_codec = FieldCodec.ForMessage<NodeCondition>(18U, NodeCondition.Parser);
  private readonly RepeatedField<NodeCondition> condition_ = new RepeatedField<NodeCondition>();

  [DebuggerNonUserCode]
  public static MessageParser<ScienceTreeNode> Parser => ScienceTreeNode._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ScienceReflection.Descriptor.MessageTypes[17];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ScienceTreeNode.Descriptor;
  }

  [DebuggerNonUserCode]
  public ScienceTreeNode()
  {
  }

  [DebuggerNonUserCode]
  public ScienceTreeNode(ScienceTreeNode other)
    : this()
  {
    this.nodeID_ = other.nodeID_;
    this.condition_ = other.condition_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ScienceTreeNode Clone() => new ScienceTreeNode(this);

  [DebuggerNonUserCode]
  public int NodeID
  {
    get => this.nodeID_;
    set => this.nodeID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<NodeCondition> Condition => this.condition_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ScienceTreeNode);

  [DebuggerNonUserCode]
  public bool Equals(ScienceTreeNode other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NodeID == other.NodeID && this.condition_.Equals(other.condition_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.NodeID != 0)
      num ^= this.NodeID.GetHashCode();
    int hashCode = num ^ this.condition_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NodeID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NodeID);
    }
    this.condition_.WriteTo(output, ScienceTreeNode._repeated_condition_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.NodeID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.NodeID);
    int size = num + this.condition_.CalculateSize(ScienceTreeNode._repeated_condition_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ScienceTreeNode other)
  {
    if (other == null)
      return;
    if (other.NodeID != 0)
      this.NodeID = other.NodeID;
    this.condition_.Add((IEnumerable<NodeCondition>) other.condition_);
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
        case 8:
          this.NodeID = input.ReadInt32();
          continue;
        case 18:
          this.condition_.AddEntriesFrom(input, ScienceTreeNode._repeated_condition_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

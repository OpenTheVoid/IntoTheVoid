// Decompiled with JetBrains decompiler
// Type: Protos.CS_BtActionChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_BtActionChange : 
  IMessage<CS_BtActionChange>,
  IMessage,
  IEquatable<CS_BtActionChange>,
  IDeepCloneable<CS_BtActionChange>
{
  private static readonly MessageParser<CS_BtActionChange> _parser = new MessageParser<CS_BtActionChange>((Func<CS_BtActionChange>) (() => new CS_BtActionChange()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int NodeIdFieldNumber = 2;
  private int nodeId_;
  public const int IsEndFieldNumber = 3;
  private bool isEnd_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_BtActionChange> Parser => CS_BtActionChange._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[14];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_BtActionChange.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_BtActionChange()
  {
  }

  [DebuggerNonUserCode]
  public CS_BtActionChange(CS_BtActionChange other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.nodeId_ = other.nodeId_;
    this.isEnd_ = other.isEnd_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_BtActionChange Clone() => new CS_BtActionChange(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public int NodeId
  {
    get => this.nodeId_;
    set => this.nodeId_ = value;
  }

  [DebuggerNonUserCode]
  public bool IsEnd
  {
    get => this.isEnd_;
    set => this.isEnd_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_BtActionChange);

  [DebuggerNonUserCode]
  public bool Equals(CS_BtActionChange other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.NodeId == other.NodeId && this.IsEnd == other.IsEnd && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.NetworkedId != 0)
    {
      int num2 = hashCode1;
      num1 = this.NetworkedId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.NodeId != 0)
    {
      int num3 = hashCode1;
      num1 = this.NodeId;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.IsEnd)
      hashCode1 ^= this.IsEnd.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    if (this.NodeId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.NodeId);
    }
    if (this.IsEnd)
    {
      output.WriteRawTag((byte) 24);
      output.WriteBool(this.IsEnd);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NetworkedId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if (this.NodeId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NodeId);
    if (this.IsEnd)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_BtActionChange other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if (other.NodeId != 0)
      this.NodeId = other.NodeId;
    if (other.IsEnd)
      this.IsEnd = other.IsEnd;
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
          this.NetworkedId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.NodeId = input.ReadInt32();
          continue;
        case 24:
          this.IsEnd = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

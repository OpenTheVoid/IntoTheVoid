// Decompiled with JetBrains decompiler
// Type: Protos.OperateGuildRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class OperateGuildRequest : 
  IMessage<OperateGuildRequest>,
  IMessage,
  IEquatable<OperateGuildRequest>,
  IDeepCloneable<OperateGuildRequest>
{
  private static readonly MessageParser<OperateGuildRequest> _parser = new MessageParser<OperateGuildRequest>((Func<OperateGuildRequest>) (() => new OperateGuildRequest()));
  private UnknownFieldSet _unknownFields;
  public const int OpTypeFieldNumber = 1;
  private GuildOperateType opType_;
  public const int TargetUIDFieldNumber = 2;
  private string targetUID_ = "";
  public const int Param1FieldNumber = 3;
  private int param1_;
  public const int Param2FieldNumber = 4;
  private string param2_ = "";
  public const int Param3FieldNumber = 5;
  private int param3_;

  [DebuggerNonUserCode]
  public static MessageParser<OperateGuildRequest> Parser => OperateGuildRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[24];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => OperateGuildRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public OperateGuildRequest()
  {
  }

  [DebuggerNonUserCode]
  public OperateGuildRequest(OperateGuildRequest other)
    : this()
  {
    this.opType_ = other.opType_;
    this.targetUID_ = other.targetUID_;
    this.param1_ = other.param1_;
    this.param2_ = other.param2_;
    this.param3_ = other.param3_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public OperateGuildRequest Clone() => new OperateGuildRequest(this);

  [DebuggerNonUserCode]
  public GuildOperateType OpType
  {
    get => this.opType_;
    set => this.opType_ = value;
  }

  [DebuggerNonUserCode]
  public string TargetUID
  {
    get => this.targetUID_;
    set => this.targetUID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Param1
  {
    get => this.param1_;
    set => this.param1_ = value;
  }

  [DebuggerNonUserCode]
  public string Param2
  {
    get => this.param2_;
    set => this.param2_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Param3
  {
    get => this.param3_;
    set => this.param3_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as OperateGuildRequest);

  [DebuggerNonUserCode]
  public bool Equals(OperateGuildRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.OpType == other.OpType && !(this.TargetUID != other.TargetUID) && this.Param1 == other.Param1 && !(this.Param2 != other.Param2) && this.Param3 == other.Param3 && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    if (this.OpType != GuildOperateType.InvalidOp)
      hashCode1 ^= this.OpType.GetHashCode();
    if (this.TargetUID.Length != 0)
      hashCode1 ^= this.TargetUID.GetHashCode();
    int num1;
    if (this.Param1 != 0)
    {
      int num2 = hashCode1;
      num1 = this.Param1;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Param2.Length != 0)
      hashCode1 ^= this.Param2.GetHashCode();
    if (this.Param3 != 0)
    {
      int num3 = hashCode1;
      num1 = this.Param3;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.OpType != GuildOperateType.InvalidOp)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.OpType);
    }
    if (this.TargetUID.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.TargetUID);
    }
    if (this.Param1 != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Param1);
    }
    if (this.Param2.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteString(this.Param2);
    }
    if (this.Param3 != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.Param3);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.OpType != GuildOperateType.InvalidOp)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.OpType);
    if (this.TargetUID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.TargetUID);
    if (this.Param1 != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Param1);
    if (this.Param2.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Param2);
    if (this.Param3 != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Param3);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(OperateGuildRequest other)
  {
    if (other == null)
      return;
    if (other.OpType != GuildOperateType.InvalidOp)
      this.OpType = other.OpType;
    if (other.TargetUID.Length != 0)
      this.TargetUID = other.TargetUID;
    if (other.Param1 != 0)
      this.Param1 = other.Param1;
    if (other.Param2.Length != 0)
      this.Param2 = other.Param2;
    if (other.Param3 != 0)
      this.Param3 = other.Param3;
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
          this.OpType = (GuildOperateType) input.ReadEnum();
          continue;
        case 18:
          this.TargetUID = input.ReadString();
          continue;
        case 24:
          this.Param1 = input.ReadInt32();
          continue;
        case 34:
          this.Param2 = input.ReadString();
          continue;
        case 40:
          this.Param3 = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

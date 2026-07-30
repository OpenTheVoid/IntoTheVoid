// Decompiled with JetBrains decompiler
// Type: Protos.OperateTeamResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class OperateTeamResponse : 
  IMessage<OperateTeamResponse>,
  IMessage,
  IEquatable<OperateTeamResponse>,
  IDeepCloneable<OperateTeamResponse>
{
  private static readonly MessageParser<OperateTeamResponse> _parser = new MessageParser<OperateTeamResponse>((Func<OperateTeamResponse>) (() => new OperateTeamResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TypeFieldNumber = 1;
  private TeamOperateType type_;
  public const int TargetFieldNumber = 2;
  private string target_ = "";
  public const int Param1FieldNumber = 3;
  private int param1_;

  [DebuggerNonUserCode]
  public static MessageParser<OperateTeamResponse> Parser => OperateTeamResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[15];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => OperateTeamResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public OperateTeamResponse()
  {
  }

  [DebuggerNonUserCode]
  public OperateTeamResponse(OperateTeamResponse other)
    : this()
  {
    this.type_ = other.type_;
    this.target_ = other.target_;
    this.param1_ = other.param1_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public OperateTeamResponse Clone() => new OperateTeamResponse(this);

  [DebuggerNonUserCode]
  public TeamOperateType Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public string Target
  {
    get => this.target_;
    set => this.target_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Param1
  {
    get => this.param1_;
    set => this.param1_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as OperateTeamResponse);

  [DebuggerNonUserCode]
  public bool Equals(OperateTeamResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Type == other.Type && !(this.Target != other.Target) && this.Param1 == other.Param1 && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Type != TeamOperateType.KickTeam)
      hashCode ^= this.Type.GetHashCode();
    if (this.Target.Length != 0)
      hashCode ^= this.Target.GetHashCode();
    if (this.Param1 != 0)
      hashCode ^= this.Param1.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Type != TeamOperateType.KickTeam)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.Type);
    }
    if (this.Target.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Target);
    }
    if (this.Param1 != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Param1);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Type != TeamOperateType.KickTeam)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Type);
    if (this.Target.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Target);
    if (this.Param1 != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Param1);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(OperateTeamResponse other)
  {
    if (other == null)
      return;
    if (other.Type != TeamOperateType.KickTeam)
      this.Type = other.Type;
    if (other.Target.Length != 0)
      this.Target = other.Target;
    if (other.Param1 != 0)
      this.Param1 = other.Param1;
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
          this.Type = (TeamOperateType) input.ReadEnum();
          continue;
        case 18:
          this.Target = input.ReadString();
          continue;
        case 24:
          this.Param1 = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: Protos.PetIncubationResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PetIncubationResponse : 
  IMessage<PetIncubationResponse>,
  IMessage,
  IEquatable<PetIncubationResponse>,
  IDeepCloneable<PetIncubationResponse>
{
  private static readonly MessageParser<PetIncubationResponse> _parser = new MessageParser<PetIncubationResponse>((Func<PetIncubationResponse>) (() => new PetIncubationResponse()));
  private UnknownFieldSet _unknownFields;
  public const int IdFieldNumber = 1;
  private int id_;
  public const int IncubationTimestampFieldNumber = 2;
  private long incubationTimestamp_;
  public const int ActionTypeFieldNumber = 3;
  private int actionType_;
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;
  public const int IncubationStartTimestampFieldNumber = 5;
  private long incubationStartTimestamp_;

  [DebuggerNonUserCode]
  public static MessageParser<PetIncubationResponse> Parser => PetIncubationResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PetReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetIncubationResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetIncubationResponse()
  {
  }

  [DebuggerNonUserCode]
  public PetIncubationResponse(PetIncubationResponse other)
    : this()
  {
    this.id_ = other.id_;
    this.incubationTimestamp_ = other.incubationTimestamp_;
    this.actionType_ = other.actionType_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.incubationStartTimestamp_ = other.incubationStartTimestamp_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetIncubationResponse Clone() => new PetIncubationResponse(this);

  [DebuggerNonUserCode]
  public int Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public long IncubationTimestamp
  {
    get => this.incubationTimestamp_;
    set => this.incubationTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public int ActionType
  {
    get => this.actionType_;
    set => this.actionType_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public long IncubationStartTimestamp
  {
    get => this.incubationStartTimestamp_;
    set => this.incubationStartTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PetIncubationResponse);

  [DebuggerNonUserCode]
  public bool Equals(PetIncubationResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Id == other.Id && this.IncubationTimestamp == other.IncubationTimestamp && this.ActionType == other.ActionType && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.IncubationStartTimestamp == other.IncubationStartTimestamp && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.Id != 0)
    {
      int num2 = hashCode1;
      num1 = this.Id;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    long num3;
    if (this.IncubationTimestamp != 0L)
    {
      int num4 = hashCode1;
      num3 = this.IncubationTimestamp;
      int hashCode3 = num3.GetHashCode();
      hashCode1 = num4 ^ hashCode3;
    }
    if (this.ActionType != 0)
    {
      int num5 = hashCode1;
      num1 = this.ActionType;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode4;
    }
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this.IncubationStartTimestamp != 0L)
    {
      int num6 = hashCode1;
      num3 = this.IncubationStartTimestamp;
      int hashCode5 = num3.GetHashCode();
      hashCode1 = num6 ^ hashCode5;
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
    if (this.Id != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.Id);
    }
    if (this.IncubationTimestamp != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.IncubationTimestamp);
    }
    if (this.ActionType != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.ActionType);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.IncubationStartTimestamp != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.IncubationStartTimestamp);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Id != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Id);
    if (this.IncubationTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.IncubationTimestamp);
    if (this.ActionType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ActionType);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.IncubationStartTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.IncubationStartTimestamp);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetIncubationResponse other)
  {
    if (other == null)
      return;
    if (other.Id != 0)
      this.Id = other.Id;
    if (other.IncubationTimestamp != 0L)
      this.IncubationTimestamp = other.IncubationTimestamp;
    if (other.ActionType != 0)
      this.ActionType = other.ActionType;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.IncubationStartTimestamp != 0L)
      this.IncubationStartTimestamp = other.IncubationStartTimestamp;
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
          this.Id = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.IncubationTimestamp = input.ReadInt64();
          continue;
        case 24:
          this.ActionType = input.ReadInt32();
          continue;
        case 34:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 40:
          this.IncubationStartTimestamp = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

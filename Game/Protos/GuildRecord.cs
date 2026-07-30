// Decompiled with JetBrains decompiler
// Type: Protos.GuildRecord
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GuildRecord : 
  IMessage<GuildRecord>,
  IMessage,
  IEquatable<GuildRecord>,
  IDeepCloneable<GuildRecord>
{
  private static readonly MessageParser<GuildRecord> _parser = new MessageParser<GuildRecord>((Func<GuildRecord>) (() => new GuildRecord()));
  private UnknownFieldSet _unknownFields;
  public const int RecordTypeFieldNumber = 1;
  private int recordType_;
  public const int TimeFieldNumber = 2;
  private long time_;
  public const int NameFieldNumber = 3;
  private string name_ = "";
  public const int Param1FieldNumber = 4;
  private int param1_;
  public const int Param2FieldNumber = 5;
  private string param2_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<GuildRecord> Parser => GuildRecord._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildRecord.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildRecord()
  {
  }

  [DebuggerNonUserCode]
  public GuildRecord(GuildRecord other)
    : this()
  {
    this.recordType_ = other.recordType_;
    this.time_ = other.time_;
    this.name_ = other.name_;
    this.param1_ = other.param1_;
    this.param2_ = other.param2_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildRecord Clone() => new GuildRecord(this);

  [DebuggerNonUserCode]
  public int RecordType
  {
    get => this.recordType_;
    set => this.recordType_ = value;
  }

  [DebuggerNonUserCode]
  public long Time
  {
    get => this.time_;
    set => this.time_ = value;
  }

  [DebuggerNonUserCode]
  public string Name
  {
    get => this.name_;
    set => this.name_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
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
  public override bool Equals(object other) => this.Equals(other as GuildRecord);

  [DebuggerNonUserCode]
  public bool Equals(GuildRecord other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.RecordType == other.RecordType && this.Time == other.Time && !(this.Name != other.Name) && this.Param1 == other.Param1 && !(this.Param2 != other.Param2) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int recordType;
    if (this.RecordType != 0)
    {
      int num = hashCode1;
      recordType = this.RecordType;
      int hashCode2 = recordType.GetHashCode();
      hashCode1 = num ^ hashCode2;
    }
    if (this.Time != 0L)
      hashCode1 ^= this.Time.GetHashCode();
    if (this.Name.Length != 0)
      hashCode1 ^= this.Name.GetHashCode();
    if (this.Param1 != 0)
    {
      int num = hashCode1;
      recordType = this.Param1;
      int hashCode3 = recordType.GetHashCode();
      hashCode1 = num ^ hashCode3;
    }
    if (this.Param2.Length != 0)
      hashCode1 ^= this.Param2.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RecordType != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.RecordType);
    }
    if (this.Time != 0L)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt64(this.Time);
    }
    if (this.Name.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.Name);
    }
    if (this.Param1 != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Param1);
    }
    if (this.Param2.Length != 0)
    {
      output.WriteRawTag((byte) 42);
      output.WriteString(this.Param2);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.RecordType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.RecordType);
    if (this.Time != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Time);
    if (this.Name.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Name);
    if (this.Param1 != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Param1);
    if (this.Param2.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Param2);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildRecord other)
  {
    if (other == null)
      return;
    if (other.RecordType != 0)
      this.RecordType = other.RecordType;
    if (other.Time != 0L)
      this.Time = other.Time;
    if (other.Name.Length != 0)
      this.Name = other.Name;
    if (other.Param1 != 0)
      this.Param1 = other.Param1;
    if (other.Param2.Length != 0)
      this.Param2 = other.Param2;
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
          this.RecordType = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Time = input.ReadInt64();
          continue;
        case 26:
          this.Name = input.ReadString();
          continue;
        case 32 /*0x20*/:
          this.Param1 = input.ReadInt32();
          continue;
        case 42:
          this.Param2 = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

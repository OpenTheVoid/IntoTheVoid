// Decompiled with JetBrains decompiler
// Type: Protos.RemoteServerInfoResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RemoteServerInfoResponse : 
  IMessage<RemoteServerInfoResponse>,
  IMessage,
  IEquatable<RemoteServerInfoResponse>,
  IDeepCloneable<RemoteServerInfoResponse>
{
  private static readonly MessageParser<RemoteServerInfoResponse> _parser = new MessageParser<RemoteServerInfoResponse>((Func<RemoteServerInfoResponse>) (() => new RemoteServerInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int IDFieldNumber = 1;
  private string iD_ = "";
  public const int IPFieldNumber = 2;
  private string iP_ = "";
  public const int HostnameFieldNumber = 3;
  private string hostname_ = "";
  public const int OnlinePlayerNumberFieldNumber = 4;
  private int onlinePlayerNumber_;
  public const int GameVersionFieldNumber = 5;
  private string gameVersion_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<RemoteServerInfoResponse> Parser => RemoteServerInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GlobalReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RemoteServerInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RemoteServerInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public RemoteServerInfoResponse(RemoteServerInfoResponse other)
    : this()
  {
    this.iD_ = other.iD_;
    this.iP_ = other.iP_;
    this.hostname_ = other.hostname_;
    this.onlinePlayerNumber_ = other.onlinePlayerNumber_;
    this.gameVersion_ = other.gameVersion_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RemoteServerInfoResponse Clone() => new RemoteServerInfoResponse(this);

  [DebuggerNonUserCode]
  public string ID
  {
    get => this.iD_;
    set => this.iD_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string IP
  {
    get => this.iP_;
    set => this.iP_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Hostname
  {
    get => this.hostname_;
    set => this.hostname_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int OnlinePlayerNumber
  {
    get => this.onlinePlayerNumber_;
    set => this.onlinePlayerNumber_ = value;
  }

  [DebuggerNonUserCode]
  public string GameVersion
  {
    get => this.gameVersion_;
    set => this.gameVersion_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RemoteServerInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(RemoteServerInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.ID != other.ID) && !(this.IP != other.IP) && !(this.Hostname != other.Hostname) && this.OnlinePlayerNumber == other.OnlinePlayerNumber && !(this.GameVersion != other.GameVersion) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ID.Length != 0)
      hashCode ^= this.ID.GetHashCode();
    if (this.IP.Length != 0)
      hashCode ^= this.IP.GetHashCode();
    if (this.Hostname.Length != 0)
      hashCode ^= this.Hostname.GetHashCode();
    if (this.OnlinePlayerNumber != 0)
      hashCode ^= this.OnlinePlayerNumber.GetHashCode();
    if (this.GameVersion.Length != 0)
      hashCode ^= this.GameVersion.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.ID);
    }
    if (this.IP.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.IP);
    }
    if (this.Hostname.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.Hostname);
    }
    if (this.OnlinePlayerNumber != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.OnlinePlayerNumber);
    }
    if (this.GameVersion.Length != 0)
    {
      output.WriteRawTag((byte) 42);
      output.WriteString(this.GameVersion);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ID);
    if (this.IP.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.IP);
    if (this.Hostname.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Hostname);
    if (this.OnlinePlayerNumber != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.OnlinePlayerNumber);
    if (this.GameVersion.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.GameVersion);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RemoteServerInfoResponse other)
  {
    if (other == null)
      return;
    if (other.ID.Length != 0)
      this.ID = other.ID;
    if (other.IP.Length != 0)
      this.IP = other.IP;
    if (other.Hostname.Length != 0)
      this.Hostname = other.Hostname;
    if (other.OnlinePlayerNumber != 0)
      this.OnlinePlayerNumber = other.OnlinePlayerNumber;
    if (other.GameVersion.Length != 0)
      this.GameVersion = other.GameVersion;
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
          this.ID = input.ReadString();
          continue;
        case 18:
          this.IP = input.ReadString();
          continue;
        case 26:
          this.Hostname = input.ReadString();
          continue;
        case 32 /*0x20*/:
          this.OnlinePlayerNumber = input.ReadInt32();
          continue;
        case 42:
          this.GameVersion = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}

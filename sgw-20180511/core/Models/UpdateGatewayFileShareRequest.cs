// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class UpdateGatewayFileShareRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable Windows access-based enumeration (ABE) over the SMB protocol. This parameter takes effect only when the `WindowsAcl` parameter is set to `true`. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false (default): No.</para>
        /// </description></item>
        /// <item><description><para>true: Yes.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is available for file gateways that run version 1.0.45 or later.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AccessBasedEnumeration")]
        [Validation(Required=false)]
        public bool? AccessBasedEnumeration { get; set; }

        /// <summary>
        /// <para>The maximum upload speed of the file share, in MB/s. Valid values: 0 to 1280. A value of 0 indicates no limit.</para>
        /// <remarks>
        /// <para>If you also set FrontendLimit, the value of BackendLimit cannot be less than the value of FrontendLimit.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("BackendLimit")]
        [Validation(Required=false)]
        public int? BackendLimit { get; set; }

        /// <summary>
        /// <para>Specifies whether the file share is browsable over the SMB protocol. A browsable file share can be discovered in Network Neighborhood. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true (default): Yes.</para>
        /// </description></item>
        /// <item><description><para>false: No.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is invalid for the NFS protocol.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Browsable")]
        [Validation(Required=false)]
        public bool? Browsable { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable direct OSS reads for the file share. If enabled, data is read directly from OSS without passing through the gateway cache. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false (default): No.</para>
        /// </description></item>
        /// <item><description><para>true: Yes.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This feature is not recommended for most use cases.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("BypassCacheRead")]
        [Validation(Required=false)]
        public bool? BypassCacheRead { get; set; }

        /// <summary>
        /// <para>The cache mode of the file share. Call the DescribeGatewayFileShares operation to obtain the cache mode. This parameter cannot be modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Cache</para>
        /// </summary>
        [NameInMap("CacheMode")]
        [Validation(Required=false)]
        public string CacheMode { get; set; }

        /// <summary>
        /// <para>Deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b1e08822-1e9c-4f8e-9dd1-a740cb200***</para>
        /// </summary>
        [NameInMap("ClientSideCmk")]
        [Validation(Required=false)]
        public string ClientSideCmk { get; set; }

        /// <summary>
        /// <para>Deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ClientSideEncryption")]
        [Validation(Required=false)]
        public bool? ClientSideEncryption { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable Direct I/O (DirectIO) for data transfer on the file share. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false (default): No.</para>
        /// </description></item>
        /// <item><description><para>true: Yes.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DirectIO")]
        [Validation(Required=false)]
        public bool? DirectIO { get; set; }

        /// <summary>
        /// <para>The maximum download speed of the file share, in MB/s. Valid values: 0 to 12800. A value of 0 indicates no limit. This parameter can be set only if the file share is in replication mode and file data download is enabled. This parameter is available for file gateways that run version 1.3.0 or later.</para>
        /// <remarks>
        /// <para>This parameter is valid only when remote sync is enabled for the file share or the file share is added to an express synchronization group.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("DownloadLimit")]
        [Validation(Required=false)]
        public int? DownloadLimit { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable upload optimization for the file share. This feature is suitable for scenarios where data is only backed up to the cloud. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false (default): No.</para>
        /// </description></item>
        /// <item><description><para>true: Yes.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is available for file gateways that run version 1.0.39 or later.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("FastReclaim")]
        [Validation(Required=false)]
        public bool? FastReclaim { get; set; }

        /// <summary>
        /// <para>The maximum write speed of the file share, in MB/s. Valid values: 0 to 1280. A value of 0 indicates no limit.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("FrontendLimit")]
        [Validation(Required=false)]
        public int? FrontendLimit { get; set; }

        /// <summary>
        /// <para>The ID of the gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-000c6hshwukkbryp****</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>Specifies whether to ignore file deletions. If this feature is enabled, deleting a file on the gateway does not delete the corresponding file in OSS. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false (default): No.</para>
        /// </description></item>
        /// <item><description><para>true: Yes.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is available for file gateways that run version 1.0.40 or later.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IgnoreDelete")]
        [Validation(Required=false)]
        public bool? IgnoreDelete { get; set; }

        /// <summary>
        /// <para>This parameter is deprecated. Do not set this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("InPlace")]
        [Validation(Required=false)]
        public bool? InPlace { get; set; }

        /// <summary>
        /// <para>The ID of the file share. Call the DescribeGatewayFileShares operation to obtain the ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NFStest</para>
        /// </summary>
        [NameInMap("IndexId")]
        [Validation(Required=false)]
        public string IndexId { get; set; }

        /// <summary>
        /// <para>Deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("KmsRotatePeriod")]
        [Validation(Required=false)]
        public long? KmsRotatePeriod { get; set; }

        /// <summary>
        /// <para>The synchronization latency, in seconds. This is the delay for synchronizing the gateway&quot;s local cache with OSS. Valid values: 5 to 120. The default value is 5.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is available for file gateways that run version 1.0.40 or later.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("LagPeriod")]
        [Validation(Required=false)]
        public long? LagPeriod { get; set; }

        /// <summary>
        /// <para>The name of the file share. Call the DescribeGatewayFileShares operation to obtain the name. This parameter cannot be modified.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>name</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable NFSv4 optimization to improve mount and upload efficiency over the NFS protocol. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false (default): No.</para>
        /// </description></item>
        /// <item><description><para>true: Yes.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>After you enable this feature, you cannot mount the file share using NFSv3. This parameter is available for file gateways that run version 1.2.0 or later.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("NfsV4Optimization")]
        [Validation(Required=false)]
        public bool? NfsV4Optimization { get; set; }

        /// <summary>
        /// <para>The remote sync interval, in seconds. This parameter is required if you enable remote sync. Valid values: 15 to 36000.</para>
        /// <remarks>
        /// <para>If the file share is in replication mode and remote sync is enabled to download file data, the valid values are 3600 to 36000.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>36000</para>
        /// </summary>
        [NameInMap("PollingInterval")]
        [Validation(Required=false)]
        public int? PollingInterval { get; set; }

        /// <summary>
        /// <para>The list of clients that have read-only permissions on the file share over the NFS protocol. The clients can be IP addresses or IP address ranges. Separate multiple clients with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>172.16.146.100</para>
        /// </summary>
        [NameInMap("ReadOnlyClientList")]
        [Validation(Required=false)]
        public string ReadOnlyClientList { get; set; }

        /// <summary>
        /// <para>The list of users who have read-only permissions on the file share over the SMB protocol. Separate multiple users with commas (,).</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is invalid for the NFS protocol.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>user1,user2</para>
        /// </summary>
        [NameInMap("ReadOnlyUserList")]
        [Validation(Required=false)]
        public string ReadOnlyUserList { get; set; }

        /// <summary>
        /// <para>The list of clients that have read and write permissions on the file share over the NFS protocol. The clients can be IP addresses or IP address ranges. Separate multiple clients with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>172.16.146.100</para>
        /// </summary>
        [NameInMap("ReadWriteClientList")]
        [Validation(Required=false)]
        public string ReadWriteClientList { get; set; }

        /// <summary>
        /// <para>The list of users who have read and write permissions on the file share over the SMB protocol. Separate multiple users with commas (,).</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is invalid for the NFS protocol.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>user1,user2</para>
        /// </summary>
        [NameInMap("ReadWriteUserList")]
        [Validation(Required=false)]
        public string ReadWriteUserList { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable remote sync for the file share. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false (default): No.</para>
        /// </description></item>
        /// <item><description><para>true: Yes.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RemoteSync")]
        [Validation(Required=false)]
        public bool? RemoteSync { get; set; }

        /// <summary>
        /// <para>Specifies whether to download file data in replication mode. This parameter is available for file gateways that run version 1.2.0 or later. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false (default): No.</para>
        /// </description></item>
        /// <item><description><para>true: Yes.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is valid only when remote sync is enabled for the file share or the file share is added to an express synchronization group.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RemoteSyncDownload")]
        [Validation(Required=false)]
        public bool? RemoteSyncDownload { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>Deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AES256</para>
        /// </summary>
        [NameInMap("ServerSideAlgorithm")]
        [Validation(Required=false)]
        public string ServerSideAlgorithm { get; set; }

        /// <summary>
        /// <para>Deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b1e08822-1e9c-4f8e-9dd1-a740cb200***</para>
        /// </summary>
        [NameInMap("ServerSideCmk")]
        [Validation(Required=false)]
        public string ServerSideCmk { get; set; }

        /// <summary>
        /// <para>Deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ServerSideEncryption")]
        [Validation(Required=false)]
        public bool? ServerSideEncryption { get; set; }

        /// <summary>
        /// <para>The user mapping for the file share over the NFS protocol. The default value is none. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>none</para>
        /// </description></item>
        /// <item><description><para>root_squash</para>
        /// </description></item>
        /// <item><description><para>all_squash</para>
        /// </description></item>
        /// <item><description><para>all_anonymous</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>none</para>
        /// </summary>
        [NameInMap("Squash")]
        [Validation(Required=false)]
        public string Squash { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable transfer acceleration for the file share. The corresponding OSS bucket must also have transfer acceleration enabled.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is available for file gateways that run version 1.3.0 or later.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("TransferAcceleration")]
        [Validation(Required=false)]
        public bool? TransferAcceleration { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable access control through a Windows access control list (ACL) over the SMB protocol. This feature requires an Active Directory (AD) domain. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false (default): No.</para>
        /// </description></item>
        /// <item><description><para>true: Yes.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is available for file gateways that run version 1.0.45 or later.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("WindowsAcl")]
        [Validation(Required=false)]
        public bool? WindowsAcl { get; set; }

    }

}

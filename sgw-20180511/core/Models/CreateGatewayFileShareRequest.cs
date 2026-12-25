// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class CreateGatewayFileShareRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether Windows access-based enumeration (ABE) is enabled for the file share over the SMB protocol. This feature takes effect only when the WindowsAcl parameter is set to true. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>false (default): no</description></item>
        /// <item><description>true: yes</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is supported by gateways of version 1.0.45 or later.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AccessBasedEnumeration")]
        [Validation(Required=false)]
        public bool? AccessBasedEnumeration { get; set; }

        /// <summary>
        /// <para>The maximum upload speed of the file share. Unit: MB/s. Valid values: 0 to 1280. Default value: 0, which indicates no limit.</para>
        /// <remarks>
        /// <para>If the maximum write speed is limited, the maximum upload speed cannot be less than the maximum write speed.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1234</para>
        /// </summary>
        [NameInMap("BackendLimit")]
        [Validation(Required=false)]
        public int? BackendLimit { get; set; }

        /// <summary>
        /// <para>The virtual mount IP address bound to the share. This parameter is used only for high-availability gateways.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.0.10</para>
        /// </summary>
        [NameInMap("BindIPAddr")]
        [Validation(Required=false)]
        public string BindIPAddr { get; set; }

        /// <summary>
        /// <para>Specifies whether the file share is browsable over the SMB protocol, which means whether it can be discovered in Network Neighborhood. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true (default): yes</para>
        /// </description></item>
        /// <item><description><para>false: no</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is invalid for the NFS protocol.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Browsable")]
        [Validation(Required=false)]
        public bool? Browsable { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
        /// </summary>
        [NameInMap("BucketInfos")]
        [Validation(Required=false)]
        public List<CreateGatewayFileShareRequestBucketInfos> BucketInfos { get; set; }
        public class CreateGatewayFileShareRequestBucketInfos : TeaModel {
            /// <summary>
            /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss-cn-hangzhou.aliyuncs.com</para>
            /// </summary>
            [NameInMap("Endpoint")]
            [Validation(Required=false)]
            public string Endpoint { get; set; }

            /// <summary>
            /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-aliyun</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test1</para>
            /// </summary>
            [NameInMap("PathPrefix")]
            [Validation(Required=false)]
            public string PathPrefix { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to enable multi-bucket aggregation. A value of false indicates that multi-bucket aggregation is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("BucketStub")]
        [Validation(Required=false)]
        public bool? BucketStub { get; set; }

        /// <summary>
        /// <para>Specifies whether to read data directly from OSS. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: yes</para>
        /// </description></item>
        /// <item><description><para>false (default): no</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("BypassCacheRead")]
        [Validation(Required=false)]
        public bool? BypassCacheRead { get; set; }

        /// <summary>
        /// <para>The cache mode of the file share. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Cache: cache mode</para>
        /// </description></item>
        /// <item><description><para>Sync: replication mode</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Cache</para>
        /// </summary>
        [NameInMap("CacheMode")]
        [Validation(Required=false)]
        public string CacheMode { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>xxxxx</para>
        /// </summary>
        [NameInMap("ClientSideCmk")]
        [Validation(Required=false)]
        public string ClientSideCmk { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ClientSideEncryption")]
        [Validation(Required=false)]
        public bool? ClientSideEncryption { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DirectIO")]
        [Validation(Required=false)]
        public bool? DirectIO { get; set; }

        /// <summary>
        /// <para>The maximum download speed of the file share. Unit: MB/s. Valid values: 0 to 1280. A value of 0 indicates no limit.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter can be configured only in replication mode when file data download is enabled. - This parameter takes effect only when reverse synchronization is enabled for the file share or the file share is added to an express synchronization group. - This parameter is supported by gateways of version 1.3.0 or later.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("DownloadLimit")]
        [Validation(Required=false)]
        public int? DownloadLimit { get; set; }

        /// <summary>
        /// <para>Specifies whether upload optimization is enabled for the file share. This feature is suitable for scenarios where data is used for pure backup to the cloud. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>false (default): no</description></item>
        /// <item><description>true: yes</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is supported by gateways of version 1.0.39 or later.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("FastReclaim")]
        [Validation(Required=false)]
        public bool? FastReclaim { get; set; }

        /// <summary>
        /// <para>The maximum write speed of the file share. Unit: MB/s. Valid values: 0 to 1280. Default value: 0, which indicates no limit.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234</para>
        /// </summary>
        [NameInMap("FrontendLimit")]
        [Validation(Required=false)]
        public int? FrontendLimit { get; set; }

        /// <summary>
        /// <para>The gateway ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-000eg44nmxbsfwbvq***</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>Specifies whether delete operations are ignored for the file share. If this feature is enabled, deleting a file on the gateway does not delete the corresponding file in OSS. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>false (default): no</description></item>
        /// <item><description>true: yes</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is supported by gateways of version 1.0.40 or later.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IgnoreDelete")]
        [Validation(Required=false)]
        public bool? IgnoreDelete { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated. Do not set this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("InPlace")]
        [Validation(Required=false)]
        public bool? InPlace { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("KmsRotatePeriod")]
        [Validation(Required=false)]
        public long? KmsRotatePeriod { get; set; }

        /// <summary>
        /// <para>The synchronization latency, which is the delay for synchronizing data from the local cache of the gateway to OSS. Unit: seconds. Valid values: 5 to 120. Default value: 5.</para>
        /// <remarks>
        /// <para>This parameter is supported by gateways of version 1.0.40 or later.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("LagPeriod")]
        [Validation(Required=false)]
        public long? LagPeriod { get; set; }

        /// <summary>
        /// <para>The internal device name of the cache disk used by the file share. You can call the DescribeGatewayCaches operation to obtain the device name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/dev/vdb</para>
        /// </summary>
        [NameInMap("LocalFilePath")]
        [Validation(Required=false)]
        public string LocalFilePath { get; set; }

        /// <summary>
        /// <para>The name of the file share. The name must be 1 to 255 characters in length and can contain uppercase and lowercase letters, digits, periods (.), underscores (_), and hyphens (-).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alex***</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>Specifies whether NFS v4 optimization is enabled for the file share over the NFS protocol to improve the efficiency of mounting and uploading. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false (default): no</para>
        /// </description></item>
        /// <item><description><para>true: yes</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>After this feature is enabled, mounting over NFS v3 is not supported. This parameter is supported by gateways of version 1.2.0 or later.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("NfsV4Optimization")]
        [Validation(Required=false)]
        public bool? NfsV4Optimization { get; set; }

        /// <summary>
        /// <para>The name of the OSS bucket that corresponds to the file share.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>File shares do not support OSS buckets of the Cold Archive storage class or OSS buckets that have the back-to-origin feature enabled.</description></item>
        /// <item><description>If the multi-bucket aggregation feature is enabled, separate multiple bucket names with commas (,).</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testbucket</para>
        /// </summary>
        [NameInMap("OssBucketName")]
        [Validation(Required=false)]
        public string OssBucketName { get; set; }

        /// <summary>
        /// <para>The region where the OSS bucket that corresponds to the file share is located.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If the gateway version is 2.0.0 or later and this parameter is correctly specified, the gateway uses the OSS v4 signature algorithm to access data in the OSS bucket.</description></item>
        /// <item><description>If the gateway version is earlier than 2.0.0 or this parameter is not correctly specified, the gateway uses the OSS v1 signature algorithm to access data in the OSS bucket.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("OssBucketRegionId")]
        [Validation(Required=false)]
        public string OssBucketRegionId { get; set; }

        /// <summary>
        /// <para>Specifies whether SSL access to the OSS bucket is enabled for the file share. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true (default): yes</para>
        /// </description></item>
        /// <item><description><para>false: no</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("OssBucketSsl")]
        [Validation(Required=false)]
        public bool? OssBucketSsl { get; set; }

        /// <summary>
        /// <para>The endpoint of the region where the OSS bucket that corresponds to the file share is located.</para>
        /// <remarks>
        /// <para>You can use an internal network or public endpoint. If the OSS bucket and the gateway are in the same region, use an internal network endpoint, such as oss-cn-hangzhou-internal.aliyuncs.com.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss-cn-hangzhou-internal.aliyuncs.com</para>
        /// </summary>
        [NameInMap("OssEndpoint")]
        [Validation(Required=false)]
        public string OssEndpoint { get; set; }

        /// <summary>
        /// <para>The collection of directory paths that use replication mode. Only the specified directories use replication mode.</para>
        /// <remarks>
        /// <para>To configure this parameter, contact Alibaba Cloud to apply for whitelist access.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>test1</para>
        /// </summary>
        [NameInMap("PartialSyncPaths")]
        [Validation(Required=false)]
        public string PartialSyncPaths { get; set; }

        /// <summary>
        /// <para>The subdirectory path in the OSS bucket that corresponds to the file share. If this parameter is left empty, the root directory of the bucket is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test1</para>
        /// </summary>
        [NameInMap("PathPrefix")]
        [Validation(Required=false)]
        public string PathPrefix { get; set; }

        /// <summary>
        /// <para>The reverse synchronization interval for the file share. Valid values: 15 to 36000.</para>
        /// <remarks>
        /// <para>If replication mode and reverse synchronization with file data download are enabled, the valid values are 3600 to 36000.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>4500</para>
        /// </summary>
        [NameInMap("PollingInterval")]
        [Validation(Required=false)]
        public int? PollingInterval { get; set; }

        /// <summary>
        /// <para>The list of clients that have read-only permissions on the file share over the NFS protocol. You can specify IP addresses or IP address ranges. Separate multiple clients with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>12.12.12.12</para>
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
        /// <para>userA，userB</para>
        /// </summary>
        [NameInMap("ReadOnlyUserList")]
        [Validation(Required=false)]
        public string ReadOnlyUserList { get; set; }

        /// <summary>
        /// <para>The list of clients that have read and write permissions on the file share over the NFS protocol. You can specify IP addresses or IP address ranges. Separate multiple clients with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>12.12.12.12</para>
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
        /// <para>user1，user2</para>
        /// </summary>
        [NameInMap("ReadWriteUserList")]
        [Validation(Required=false)]
        public string ReadWriteUserList { get; set; }

        /// <summary>
        /// <para>Specifies whether reverse synchronization is enabled for the file share. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>false (default): no</para>
        /// </description></item>
        /// <item><description><para>true: yes</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RemoteSync")]
        [Validation(Required=false)]
        public bool? RemoteSync { get; set; }

        /// <summary>
        /// <para>Specifies whether to download file data in replication mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>false (default): no</description></item>
        /// <item><description>true: yes</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when reverse synchronization is enabled for the share or the share is added to an express synchronization group.</para>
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
        /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AES256</para>
        /// </summary>
        [NameInMap("ServerSideAlgorithm")]
        [Validation(Required=false)]
        public string ServerSideAlgorithm { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>xxxxx</para>
        /// </summary>
        [NameInMap("ServerSideCmk")]
        [Validation(Required=false)]
        public string ServerSideCmk { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ServerSideEncryption")]
        [Validation(Required=false)]
        public bool? ServerSideEncryption { get; set; }

        /// <summary>
        /// <para>The file share protocol. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>NFS</para>
        /// </description></item>
        /// <item><description><para>SMB</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NFS</para>
        /// </summary>
        [NameInMap("ShareProtocol")]
        [Validation(Required=false)]
        public string ShareProtocol { get; set; }

        /// <summary>
        /// <para>The user mapping for the file share over the NFS protocol. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>none (default)</para>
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
        /// <para><b>[Deprecated]</b> This parameter is deprecated. Do not set this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SupportArchive")]
        [Validation(Required=false)]
        public bool? SupportArchive { get; set; }

        /// <summary>
        /// <para>Specifies whether the transfer acceleration feature is enabled for the file share. This feature requires that transfer acceleration is enabled for the corresponding OSS bucket.</para>
        /// <remarks>
        /// <para>This parameter is supported by gateways of version 1.3.0 or later.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("TransferAcceleration")]
        [Validation(Required=false)]
        public bool? TransferAcceleration { get; set; }

        /// <summary>
        /// <para>Specifies whether permission control by using Windows access control lists (ACLs) is enabled for the file share over the SMB protocol. This feature requires an Active Directory (AD) domain. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>false (default): no</description></item>
        /// <item><description>true: yes</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is supported by gateways of version 1.0.45 or later.</para>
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

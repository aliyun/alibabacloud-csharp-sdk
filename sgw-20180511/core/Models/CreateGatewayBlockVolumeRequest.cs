// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class CreateGatewayBlockVolumeRequest : TeaModel {
        /// <summary>
        /// <para>The cache mode of the block volume. Default value: Cache. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Cache: cache mode.</para>
        /// </description></item>
        /// <item><description><para>WriteThrough: write-through mode.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is required.</description></item>
        /// <item><description>In cache mode, read and write operations preferentially access the local cache of the gateway. In write-through mode, read and write operations directly access the OSS bucket in the cloud. In most cases, the cache mode provides better read and write performance.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Cache</para>
        /// </summary>
        [NameInMap("CacheMode")]
        [Validation(Required=false)]
        public string CacheMode { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable Challenge-Handshake Authentication Protocol (CHAP) authentication for iSCSI access to the block volume. Currently, only CHAP inbound authentication is supported.</para>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ChapEnabled")]
        [Validation(Required=false)]
        public bool? ChapEnabled { get; set; }

        /// <summary>
        /// <para>The password for inbound authentication when CHAP authentication is enabled for iSCSI access to the block volume. The password must be 12 to 16 characters in length, and can contain letters, digits, and the following special characters: !, @, #, $, %, ^, &amp;, and *.</para>
        /// <remarks>
        /// <para>This parameter does not take effect if CHAP authentication is disabled.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>chapInPassword</para>
        /// </summary>
        [NameInMap("ChapInPassword")]
        [Validation(Required=false)]
        public string ChapInPassword { get; set; }

        /// <summary>
        /// <para>The username for inbound authentication when CHAP authentication is enabled for iSCSI access to the block volume. The username must be 1 to 32 characters in length, and can contain letters and digits.</para>
        /// <remarks>
        /// <para>This parameter does not take effect if CHAP authentication is disabled.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>chapInUser</para>
        /// </summary>
        [NameInMap("ChapInUser")]
        [Validation(Required=false)]
        public string ChapInUser { get; set; }

        /// <summary>
        /// <para>The storage allocation unit of the block volume. This is the minimum allocation unit of the block volume. For optimal storage efficiency, we recommend that you set this parameter to the same value as the storage allocation unit of your application. Unit: bytes. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>8192</para>
        /// </description></item>
        /// <item><description><para>16384</para>
        /// </description></item>
        /// <item><description><para>32768</para>
        /// </description></item>
        /// <item><description><para>65536</para>
        /// </description></item>
        /// <item><description><para>131072</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: 32768.</para>
        /// <remarks>
        /// <para>This parameter does not take effect if recovery is enabled.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>32768</para>
        /// </summary>
        [NameInMap("ChunkSize")]
        [Validation(Required=false)]
        public int? ChunkSize { get; set; }

        /// <summary>
        /// <para>The ID of the gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-000dt67z4ijngqvh1***</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The internal device name of the cache disk used by the block volume. You can obtain the name by calling the DescribeGatewayCaches operation.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If CacheMode is set to Cache, LocalFilePath is required.</description></item>
        /// <item><description>If CacheMode is set to WriteThrough, this parameter does not take effect.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>/dev/vdb</para>
        /// </summary>
        [NameInMap("LocalFilePath")]
        [Validation(Required=false)]
        public string LocalFilePath { get; set; }

        /// <summary>
        /// <para>The name of the block volume. The name must be 1 to 32 characters in length, and can contain lowercase letters and digits. It must start with a lowercase letter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>name</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The name of the OSS bucket that corresponds to the block volume.</para>
        /// <remarks>
        /// <para>Block volumes do not support OSS buckets with the back-to-origin feature.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bucketName</para>
        /// </summary>
        [NameInMap("OssBucketName")]
        [Validation(Required=false)]
        public string OssBucketName { get; set; }

        /// <summary>
        /// <para>The ID of the region where the OSS bucket that corresponds to the block volume is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("OssBucketRegionId")]
        [Validation(Required=false)]
        public string OssBucketRegionId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable SSL access to the OSS bucket for the block volume.</para>
        /// <para>Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("OssBucketSsl")]
        [Validation(Required=false)]
        public bool? OssBucketSsl { get; set; }

        /// <summary>
        /// <para>The endpoint of the region where the OSS bucket that corresponds to the block volume is located.</para>
        /// <remarks>
        /// <para>Endpoints are classified into internal endpoints and public endpoints. If the OSS bucket and the gateway are in the same region, we recommend that you use an internal endpoint, such as oss-cn-shanghai-internal.aliyuncs.com.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss-cn-shanghai-internal.aliyuncs.com</para>
        /// </summary>
        [NameInMap("OssEndpoint")]
        [Validation(Required=false)]
        public string OssEndpoint { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable recovery for the block volume. If recovery is enabled and the OSS bucket was previously used as cloud storage for a block volume, the gateway attempts to use the metadata set in the bucket to recover the block volume.</para>
        /// <para>Default value: false. A new block volume is created by using the OSS bucket.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Recovery")]
        [Validation(Required=false)]
        public bool? Recovery { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>The capacity of the block volume. Unit: GB. Valid values:</para>
        /// <para>1 to 262144.</para>
        /// <para>Default value: 100.</para>
        /// <remarks>
        /// <para>This parameter does not take effect if recovery is enabled.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Size")]
        [Validation(Required=false)]
        public long? Size { get; set; }

        /// <summary>
        /// <para>The protocol of the block volume. Valid value: iSCSI.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>iSCSI</para>
        /// </summary>
        [NameInMap("VolumeProtocol")]
        [Validation(Required=false)]
        public string VolumeProtocol { get; set; }

    }

}

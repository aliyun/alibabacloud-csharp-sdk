// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class ResizeDiskRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must make sure that the value is unique among different requests. The <b>ClientToken</b> parameter can contain only ASCII characters and cannot exceed 64 characters in length. For more information, see <a href="https://help.aliyun.com/document_detail/25693.html">How to ensure idempotence</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-426655440000</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The disk ID. You can call the <a href="https://help.aliyun.com/document_detail/25514.html">DescribeDisks</a> operation to query the disk ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d-bp67acfmxazb4p****</para>
        /// </summary>
        [NameInMap("DiskId")]
        [Validation(Required=false)]
        public string DiskId { get; set; }

        /// <summary>
        /// <para>The target capacity of the disk. Unit: GiB. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>System disk:</para>
        /// <list type="bullet">
        /// <item><description>Basic disk: 20 to 500.</description></item>
        /// <item><description>Enterprise SSD (ESSD):<list type="bullet">
        /// <item><description>PL0: 1 to 2048.</description></item>
        /// <item><description>PL1: 20 to 2048.</description></item>
        /// <item><description>PL2: 461 to 2048.</description></item>
        /// <item><description>PL3: 1261 to 2048.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>ESSD AutoPL disk: 1 to 2048.</description></item>
        /// <item><description>Other disk types: 20 to 2048.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>Data disk:</para>
        /// <list type="bullet">
        /// <item><description><para>Ultra disk (<c>cloud_efficiency</c>): 20 to 32768.</para>
        /// </description></item>
        /// <item><description><para>Standard SSD (<c>cloud_ssd</c>): 20 to 32768.</para>
        /// </description></item>
        /// <item><description><para>Enterprise SSD (ESSD) (<c>cloud_essd</c>): The valid values depend on the <c>PerformanceLevel</c> parameter. You can call the <a href="https://help.aliyun.com/document_detail/25514.html">DescribeDisks</a> operation to query disk information and check the valid values based on the <c>PerformanceLevel</c> parameter in the response.</para>
        /// <list type="bullet">
        /// <item><description>PL0: 1 to 65536.</description></item>
        /// <item><description>PL1: 20 to 65536.</description></item>
        /// <item><description>PL2: 461 to 65536.</description></item>
        /// <item><description>PL3: 1261 to 65536.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>Basic disk (<c>cloud</c>): 5 to 2000.</para>
        /// </description></item>
        /// <item><description><para>ESSD AutoPL disk (<c>cloud_auto</c>): 1 to 65536.
        /// &lt;props=&quot;china&quot;&gt;</para>
        /// </description></item>
        /// <item><description><para>ESSD Entry disk (<c>cloud_essd_entry</c>): 10 to 32768.</para>
        /// </description></item>
        /// <item><description><para>Standard elastic ephemeral disk (<c>elastic_ephemeral_disk_standard</c>): 64 to 8192.</para>
        /// </description></item>
        /// <item><description><para>Premium elastic ephemeral disk (<c>elastic_ephemeral_disk_premium</c>): 64 to 8192.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>The specified new disk capacity must be greater than the original disk capacity. Otherwise, an error is returned when you call the operation.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1900</para>
        /// </summary>
        [NameInMap("NewSize")]
        [Validation(Required=false)]
        public int? NewSize { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The method used to expand the disk. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>offline: offline expansion. This is the default value. After the disk is expanded, you must <a href="https://help.aliyun.com/document_detail/25440.html">restart the instance</a> in the console or call the <a href="https://help.aliyun.com/document_detail/25502.html">RebootInstance</a> operation for the changes to take effect.</para>
        /// </description></item>
        /// <item><description><para>online: online expansion. You can expand the disk without restarting the instance. Supported disk types include ultra disks, standard SSDs, enterprise SSDs, elastic ephemeral disks, and ESSD AutoPL disks.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>offline</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}

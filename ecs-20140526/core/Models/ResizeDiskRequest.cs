// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class ResizeDiskRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must make sure that the value is unique among different requests. The <b>ClientToken</b> value can contain only ASCII characters and cannot exceed 64 characters in length. For more information, see <a href="https://help.aliyun.com/document_detail/25693.html">How to ensure idempotence</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-426655440000</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The cloud disk ID. You can call the <a href="https://help.aliyun.com/document_detail/25514.html">DescribeDisks</a> operation to query the cloud disk ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d-bp67acfmxazb4p****</para>
        /// </summary>
        [NameInMap("DiskId")]
        [Validation(Required=false)]
        public string DiskId { get; set; }

        /// <summary>
        /// <para>The target capacity of the disk after the scale-out. Unit: GiB. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>System disk:</para>
        /// <list type="bullet">
        /// <item><description>Basic disk: 20 to 500.</description></item>
        /// <item><description>Enterprise SSD:<list type="bullet">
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
        /// <item><description><para>Ultra disk (cloud_efficiency): 20 to 32768.</para>
        /// </description></item>
        /// <item><description><para>Standard SSD (cloud_ssd): 20 to 32768.</para>
        /// </description></item>
        /// <item><description><para>Enterprise SSD (cloud_essd): The valid values vary based on the <c>PerformanceLevel</c> parameter. You can invoke the <a href="https://help.aliyun.com/document_detail/25514.html">DescribeDisks</a> operation to query disk information and check the value of the <c>PerformanceLevel</c> parameter in the response.</para>
        /// <list type="bullet">
        /// <item><description>PL0: 1 to 65536.</description></item>
        /// <item><description>PL1: 20 to 65536.</description></item>
        /// <item><description>PL2: 461 to 65536.</description></item>
        /// <item><description>PL3: 1261 to 65536.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>Basic disk (cloud): 5 to 2000.</para>
        /// </description></item>
        /// <item><description><para>ESSD AutoPL disk (cloud_auto): 1 to 65536.
        /// &lt;props=&quot;china&quot;&gt;</para>
        /// </description></item>
        /// <item><description><para>ESSD Entry disk (cloud_essd_entry): 10 to 32768.</para>
        /// </description></item>
        /// <item><description><para>Elastic ephemeral disk - Standard Edition (elastic_ephemeral_disk_standard): 64 to 8192.</para>
        /// </description></item>
        /// <item><description><para>Elastic ephemeral disk - Premium Edition (elastic_ephemeral_disk_premium): 64 to 8192.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>The specified new disk capacity must be greater than the original disk capacity. Otherwise, an error is returned when you invoke the API.</para>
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
        /// <para>The method used to scale out the disk. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>offline: offline scale-out. This is the default value. After the scale-out, you must <a href="https://help.aliyun.com/document_detail/25440.html">restart the instance</a> in the console or invoke the <a href="https://help.aliyun.com/document_detail/25502.html">RebootInstance</a> API for the changes to take effect.</para>
        /// </description></item>
        /// <item><description><para>online: online scale-out. The disk is scaled out without the need to restart the instance. This value supports ultra disks, standard SSDs, enterprise SSDs, and elastic ephemeral disks.</para>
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

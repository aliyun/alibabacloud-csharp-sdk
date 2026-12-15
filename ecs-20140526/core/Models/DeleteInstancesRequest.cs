// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class DeleteInstancesRequest : TeaModel {
        /// <summary>
        /// <para>Ensures the idempotence of the request. You can generate a value for this parameter on the client to ensure that the value is unique across different requests. The <b>ClientToken</b> value can contain only ASCII characters and cannot exceed 64 characters in length. For more information, see <a href="https://help.aliyun.com/document_detail/25693.html">How to ensure idempotence</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-426655440000</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a dry run for this request.</para>
        /// <list type="bullet">
        /// <item><description>true: Sends a check request and does not query resource status. The check items include whether the AccessKey pair is valid, the authorization of the Resource Access Management (RAM) user, and whether the required parameters are specified. If the check fails, the corresponding error is returned. If the check succeeds, the error code DRYRUN.SUCCESS is returned.</description></item>
        /// <item><description>false: Sends a normal request. If the check succeeds, a 2XX HTTP status code is returned and the resource status is directly queried.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>Specifies whether to forcibly release an Elastic Compute Service (ECS) instance that is in the <b>Running</b> (<c>Running</c>) state.</para>
        /// <list type="bullet">
        /// <item><description>true: Forcibly releases ECS instance that is in the <b>Running</b> (<c>Running</c>) state.</description></item>
        /// <item><description>false: Releases ECS instance normally. In this case, ECS instance must be in the <b>Stopped</b> (<c>Stopped</c>) state.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// <remarks>
        /// <para>Warning: A forced release is equivalent to a power outage. Temporary data in the memory and storage of ECS instance is erased and cannot be recovered.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Force")]
        [Validation(Required=false)]
        public bool? Force { get; set; }

        /// <summary>
        /// <para>Specifies whether to forcibly shut down an instance that is in the <b>Running</b> (<c>Running</c>) state before releasing it. This parameter takes effect only when <c>Force</c> is set to <c>true</c>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Forcibly shuts down and releases the instance. This is equivalent to a typical power outage, and the instance directly enters the resource release process.<remarks>
        /// <para>Warning: A forced release is equivalent to a power outage. Temporary data in the memory and storage of the instance is erased and cannot be recovered.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description>false: The system preferentially performs a standard shutdown process before releasing the instance. This mode causes the instance release process to last for a few minutes. You can configure business draining operations during the operating system shutdown to reduce noise in the business system.</description></item>
        /// </list>
        /// <para>Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ForceStop")]
        [Validation(Required=false)]
        public bool? ForceStop { get; set; }

        /// <summary>
        /// <para>The instance ID array. Array length: 1 to 100.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;i-bp1g6zv0ce8oghu7****&quot;]</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public List<string> InstanceId { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The region ID of the instance. You can call <a href="https://help.aliyun.com/document_detail/25609.html">DescribeRegions</a> to query the most recent region list.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>Specifies whether to release expired subscription instances.</para>
        /// <list type="bullet">
        /// <item><description>true: Releases the instances.</description></item>
        /// <item><description>false: Does not release the instances.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("TerminateSubscription")]
        [Validation(Required=false)]
        public bool? TerminateSubscription { get; set; }

    }

}

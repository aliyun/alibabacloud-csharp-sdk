// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class StopInstancesRequest : TeaModel {
        /// <summary>
        /// <para>The batch operation mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>AllTogether: All operations must succeed for the entire batch operation to be considered successful. If any operation fails, the entire batch operation fails. All executed operations are rolled back to their original states.</para>
        /// </description></item>
        /// <item><description><para>SuccessFirst: Each operation in the batch is executed independently. If an operation fails, other operations continue to execute and can succeed. In this mode, successful operations are committed, and failed operations are marked as failed without affecting the results of other operations.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: AllTogether.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AllTogether</para>
        /// </summary>
        [NameInMap("BatchOptimization")]
        [Validation(Required=false)]
        public string BatchOptimization { get; set; }

        /// <summary>
        /// <para>Specifies whether to send a dry run request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: sends a dry run request without stopping the instance. The system checks whether required parameters are specified, the request format, and the instance status. If the check fails, an error is returned. If the check succeeds, <c>DRYRUN.SUCCESS</c> is returned.</para>
        /// <remarks>
        /// <para>If the <c>BatchOptimization</c> parameter is set to <c>SuccessFirst</c>, the dry run result for <c>DryRun=true</c> only returns <c>DRYRUN.SUCCESS</c>.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description><para>false: sends a normal request and stops the instance directly after the check succeeds.</para>
        /// </description></item>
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
        /// <para>Specifies whether to force stop the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: force stops the instance.<remarks>
        /// <para>Warning: Force stopping an instance is equivalent to a power outage and may cause data loss in the instance operating system that has not been written to the disk. Proceed with caution.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description>false: normally stops the instance.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ForceStop")]
        [Validation(Required=false)]
        public bool? ForceStop { get; set; }

        /// <summary>
        /// <para>The instance IDs. Array length: 1 to 100.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;i-bp67acfmxazb4p****&quot;]</para>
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
        /// <para>The stop mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>StopCharging: economical mode. After economical mode is enabled:</para>
        /// <list type="bullet">
        /// <item><description>Billing for compute resources (vCPUs, memory, and GPUs), image licenses, and the pay-by-bandwidth billing method for the static public IP address is suspended.</description></item>
        /// <item><description>Billing for the system disk, data disks, and the pay-by-bandwidth billing method for the elastic IP address (EIP) continues.</description></item>
        /// <item><description>Because compute resources are reclaimed, the instance may fail to start due to insufficient resource inventory. Try again later or change the instance type.</description></item>
        /// <item><description>If an EIP was associated with the instance before it was stopped, the IP address remains unchanged after the instance is restarted. Otherwise, the static public IP address may change, but the private IP address remains unchanged.</description></item>
        /// </list>
        /// <para>For more information, see <a href="https://help.aliyun.com/document_detail/63353.html">Economical mode</a>.</para>
        /// <remarks>
        /// <para>Notice:</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <para>If the instance does not support economical mode, the API does not return an error and prioritizes stopping the instance. Instance types that do not support economical mode include instances with local disks and subscription instances.</para>
        /// <list type="bullet">
        /// <item><description>KeepCharging: normal stop mode. After the instance is stopped, its resources are retained and continue to be billed. The ECS instance type inventory and public IP address are reserved for you. If you stop the instance to replace the operating system, reinitialize the disk, change the instance type, or modify the private IP address, we recommend that you select this mode to prevent startup failures.</description></item>
        /// </list>
        /// <para>Default value: If you <a href="~~63353#default~~">enable economical mode for instances in a VPC</a> and the instance meets the requirements, the default value is <c>StopCharging</c>. Otherwise, the default value is <c>KeepCharging</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>KeepCharging</para>
        /// </summary>
        [NameInMap("StoppedMode")]
        [Validation(Required=false)]
        public string StoppedMode { get; set; }

    }

}

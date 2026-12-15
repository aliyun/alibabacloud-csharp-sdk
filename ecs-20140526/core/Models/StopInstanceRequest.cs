// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class StopInstanceRequest : TeaModel {
        /// <summary>
        /// <para>This parameter is deprecated and retained only for compatibility. Ignore this parameter when you call this operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ConfirmStop")]
        [Validation(Required=false)]
        public bool? ConfirmStop { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a dry run. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: performs a dry run without stopping the instance. The system checks whether required parameters are specified, the request format is valid, service limits are met, and ECS inventory is sufficient. If the check fails, the system returns an error. If the check succeeds, the system returns the <c>DryRunOperation</c> error code.</description></item>
        /// <item><description>false: sends a normal request and stops the instance directly after the check succeeds.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>Specifies whether to forcibly stop the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: forcibly stops the instance. This is equivalent to a typical power-off operation. All cached data that is not written to storage devices is lost.</description></item>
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
        /// <remarks>
        /// <para>This parameter is in invitational preview and is not supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Hibernate")]
        [Validation(Required=false)]
        public bool? Hibernate { get; set; }

        /// <summary>
        /// <para>The specified instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp67acfmxazb4ph****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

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
        /// <para>The stop mode configured for the pay-as-you-go ECS instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>StopCharging: economical mode. After you enable the economical mode:</para>
        /// <list type="bullet">
        /// <item><description>Billing for compute resources (vCPUs, memory, and GPUs), image licenses, and the pay-by-bandwidth mode of static Internet IP addresses is paused.</description></item>
        /// <item><description>Billing for system disks, data disks, and the pay-by-bandwidth mode of EIPs continues.</description></item>
        /// <item><description>Because compute resources are released, the instance may fail to start due to insufficient inventory. Try again later or change the instance type.</description></item>
        /// <item><description>If an EIP was associated with the instance before it was stopped, the IP address remains unchanged after the instance is restarted. Otherwise, the static Internet IP address may change, but the private IP address remains unchanged.</description></item>
        /// </list>
        /// <para>For more information, see <a href="https://help.aliyun.com/document_detail/63353.html">Economical mode</a>.</para>
        /// <remarks>
        /// <para>Notice:</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <para>If the instance does not support the economical mode, the API does not return an error and stops the instance first. Instance types that do not support the economical mode include instances with local disks and subscription instances.</para>
        /// <list type="bullet">
        /// <item><description>KeepCharging: standard stop mode. Billing continues after the instance is stopped.</description></item>
        /// </list>
        /// <para>Default value: If you enable the default economical mode for instances in a VPC in the ECS console (for more information, see <a href="~~63353#default~~">Enable the default economical mode</a>) and the instance meets the requirements, the default value is <c>StopCharging</c>. Otherwise, the default value is <c>KeepCharging</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>KeepCharging</para>
        /// </summary>
        [NameInMap("StoppedMode")]
        [Validation(Required=false)]
        public string StoppedMode { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class ForcedFailoverRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the elastic network interface (ENI) that is attached to the instance for failover.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eip-bp1x7nua6eab8m4vsis9k</para>
        /// </summary>
        [NameInMap("EipAddressId")]
        [Validation(Required=false)]
        public string EipAddressId { get; set; }

        /// <summary>
        /// <para>The number of vCPUs for the failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("RecoveryCpu")]
        [Validation(Required=false)]
        public int? RecoveryCpu { get; set; }

        /// <summary>
        /// <para>The performance level (PL) of the ESSD. The supported PL is determined by the minimum cloud disk size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PL2</para>
        /// </summary>
        [NameInMap("RecoveryEssdPerformanceLevel")]
        [Validation(Required=false)]
        public string RecoveryEssdPerformanceLevel { get; set; }

        /// <summary>
        /// <para>The name of the failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HDR_Recovery-sr-000bzkmmlwghq3soqry2</para>
        /// </summary>
        [NameInMap("RecoveryInstanceName")]
        [Validation(Required=false)]
        public string RecoveryInstanceName { get; set; }

        /// <summary>
        /// <para>The instance type of the failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.r5.3xlarge</para>
        /// </summary>
        [NameInMap("RecoveryInstanceType")]
        [Validation(Required=false)]
        public string RecoveryInstanceType { get; set; }

        /// <summary>
        /// <para>The IP address that is manually specified for the failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.2.2</para>
        /// </summary>
        [NameInMap("RecoveryIpAddress")]
        [Validation(Required=false)]
        public string RecoveryIpAddress { get; set; }

        /// <summary>
        /// <para>The memory size of the failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4294967296</para>
        /// </summary>
        [NameInMap("RecoveryMemory")]
        [Validation(Required=false)]
        public long? RecoveryMemory { get; set; }

        /// <summary>
        /// <para>The ID of the vSwitch where the failover instance is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1fh05y7ybq9kep6rtwu</para>
        /// </summary>
        [NameInMap("RecoveryNetwork")]
        [Validation(Required=false)]
        public string RecoveryNetwork { get; set; }

        /// <summary>
        /// <para>The recovery point ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rp-000184qxs690bth6jyqn</para>
        /// </summary>
        [NameInMap("RecoveryPointId")]
        [Validation(Required=false)]
        public string RecoveryPointId { get; set; }

        /// <summary>
        /// <para>The time of the recovery point.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1636526948</para>
        /// </summary>
        [NameInMap("RecoveryPointTime")]
        [Validation(Required=false)]
        public long? RecoveryPointTime { get; set; }

        /// <summary>
        /// <para>The content of the script to execute after the failover instance starts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>echo &quot;127.0.0.1 kubernetes.docker.internal&quot; &gt;&gt; /etc/hosts</para>
        /// </summary>
        [NameInMap("RecoveryPostScriptContent")]
        [Validation(Required=false)]
        public string RecoveryPostScriptContent { get; set; }

        /// <summary>
        /// <para>The type of the script to execute after the failover instance starts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SHELL</para>
        /// </summary>
        [NameInMap("RecoveryPostScriptType")]
        [Validation(Required=false)]
        public string RecoveryPostScriptType { get; set; }

        /// <summary>
        /// <para>Indicates whether the failover instance retains the IP address of the source server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryReserveIp")]
        [Validation(Required=false)]
        public bool? RecoveryReserveIp { get; set; }

        /// <summary>
        /// <para>Indicates whether the failover instance uses Dynamic Host Configuration Protocol (DHCP) to assign an IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryUseDhcp")]
        [Validation(Required=false)]
        public bool? RecoveryUseDhcp { get; set; }

        /// <summary>
        /// <para>Indicates whether the cloud disks of the failover instance are Enhanced SSDs (ESSDs).</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryUseEssd")]
        [Validation(Required=false)]
        public bool? RecoveryUseEssd { get; set; }

        /// <summary>
        /// <para>Indicates whether the cloud disks of the failover instance are solid-state drives (SSDs).</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryUseSsd")]
        [Validation(Required=false)]
        public bool? RecoveryUseSsd { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>The ID of the protected server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sr-000ih1rl47q6hksc910d</para>
        /// </summary>
        [NameInMap("ServerId")]
        [Validation(Required=false)]
        public string ServerId { get; set; }

    }

}

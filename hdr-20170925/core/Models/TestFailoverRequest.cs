// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class TestFailoverRequest : TeaModel {
        /// <summary>
        /// <para>Elastic IP Address ID bound to the drill instance</para>
        /// 
        /// <b>Example:</b>
        /// <para>eip-bp1nf283u9p060q4gim7m</para>
        /// </summary>
        [NameInMap("EipAddressId")]
        [Validation(Required=false)]
        public string EipAddressId { get; set; }

        /// <summary>
        /// <para>Number of CPU cores for the drill instance</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("RecoveryCpu")]
        [Validation(Required=false)]
        public int? RecoveryCpu { get; set; }

        /// <summary>
        /// <para>PL level of the ESSD disk. Supported PL levels are determined by the minimum cloud disk size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PL3</para>
        /// </summary>
        [NameInMap("RecoveryEssdPerformanceLevel")]
        [Validation(Required=false)]
        public string RecoveryEssdPerformanceLevel { get; set; }

        /// <summary>
        /// <para>Instance name for the drill</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-failover-instance</para>
        /// </summary>
        [NameInMap("RecoveryInstanceName")]
        [Validation(Required=false)]
        public string RecoveryInstanceName { get; set; }

        /// <summary>
        /// <para>Instance type for the drill. If not specified, the system automatically finds an available instance type based on the specified number of CPU cores and memory size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.c5.large</para>
        /// </summary>
        [NameInMap("RecoveryInstanceType")]
        [Validation(Required=false)]
        public string RecoveryInstanceType { get; set; }

        /// <summary>
        /// <para>IP address of the drill instance</para>
        /// 
        /// <b>Example:</b>
        /// <para>10.10.10.10</para>
        /// </summary>
        [NameInMap("RecoveryIpAddress")]
        [Validation(Required=false)]
        public string RecoveryIpAddress { get; set; }

        /// <summary>
        /// <para>Memory size of the drill instance, in MB</para>
        /// 
        /// <b>Example:</b>
        /// <para>4294967296</para>
        /// </summary>
        [NameInMap("RecoveryMemory")]
        [Validation(Required=false)]
        public long? RecoveryMemory { get; set; }

        /// <summary>
        /// <para>VSwitch ID where the drill instance resides</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1g0s2u3b2kbn46kiy53</para>
        /// </summary>
        [NameInMap("RecoveryNetwork")]
        [Validation(Required=false)]
        public string RecoveryNetwork { get; set; }

        /// <summary>
        /// <para>Recovery point ID used by the drill instance</para>
        /// 
        /// <b>Example:</b>
        /// <para>rp-0001cgurtbrvrkj2p2pp</para>
        /// </summary>
        [NameInMap("RecoveryPointId")]
        [Validation(Required=false)]
        public string RecoveryPointId { get; set; }

        /// <summary>
        /// <para>Recovery point time. If the recovery point ID is not specified, query available recovery points based on the recovery point time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1646046000</para>
        /// </summary>
        [NameInMap("RecoveryPointTime")]
        [Validation(Required=false)]
        public long? RecoveryPointTime { get; set; }

        /// <summary>
        /// <para>Script to execute after the drill instance starts</para>
        /// 
        /// <b>Example:</b>
        /// <para>echo &quot;127.0.0.1 kubernetes.docker.internal&quot; &gt;&gt; /etc/hosts</para>
        /// </summary>
        [NameInMap("RecoveryPostScriptContent")]
        [Validation(Required=false)]
        public string RecoveryPostScriptContent { get; set; }

        /// <summary>
        /// <para>Script type to execute after the drill instance starts. Options: SHELL</para>
        /// 
        /// <b>Example:</b>
        /// <para>SHELL</para>
        /// </summary>
        [NameInMap("RecoveryPostScriptType")]
        [Validation(Required=false)]
        public string RecoveryPostScriptType { get; set; }

        /// <summary>
        /// <para>Whether the drill instance retains the source machine&quot;s IP address (requires the VSwitch where the drill runs to include the corresponding CIDR block)</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryReserveIp")]
        [Validation(Required=false)]
        public bool? RecoveryReserveIp { get; set; }

        /// <summary>
        /// <para>Whether the drill instance uses DHCP to assign an IP address</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryUseDhcp")]
        [Validation(Required=false)]
        public bool? RecoveryUseDhcp { get; set; }

        /// <summary>
        /// <para>Whether the drill instance uses ESSD cloud disks</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryUseEssd")]
        [Validation(Required=false)]
        public bool? RecoveryUseEssd { get; set; }

        /// <summary>
        /// <para>Whether the drill instance uses SSD cloud disks</para>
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
        /// <para>Protected server ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>sr-000cvyfewfi7eudxml1a</para>
        /// </summary>
        [NameInMap("ServerId")]
        [Validation(Required=false)]
        public string ServerId { get; set; }

    }

}

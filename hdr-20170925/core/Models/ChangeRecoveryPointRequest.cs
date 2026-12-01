// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class ChangeRecoveryPointRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the elastic network interfaces (ENIs) attached to the recovered instance, which acts as a network interface controller (NIC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>eip-2zelae2qye2ztjfj82f9z</para>
        /// </summary>
        [NameInMap("EipAddressId")]
        [Validation(Required=false)]
        public string EipAddressId { get; set; }

        /// <summary>
        /// <para>The number of CPU cores for the recovered instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("RecoveryCpu")]
        [Validation(Required=false)]
        public int? RecoveryCpu { get; set; }

        /// <summary>
        /// <para>The performance level (PL) of the ESSD. The supported PLs are determined based on the minimum cloud disk size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PL1</para>
        /// </summary>
        [NameInMap("RecoveryEssdPerformanceLevel")]
        [Validation(Required=false)]
        public string RecoveryEssdPerformanceLevel { get; set; }

        /// <summary>
        /// <para>The name of the recovered instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HDR_Recovery-sr-000c9550g8gycc8oi4fb-cpr</para>
        /// </summary>
        [NameInMap("RecoveryInstanceName")]
        [Validation(Required=false)]
        public string RecoveryInstanceName { get; set; }

        /// <summary>
        /// <para>The instance type of the recovered instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.r6.3xlarge</para>
        /// </summary>
        [NameInMap("RecoveryInstanceType")]
        [Validation(Required=false)]
        public string RecoveryInstanceType { get; set; }

        /// <summary>
        /// <para>The manually specified IP address for the recovered instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.2.2</para>
        /// </summary>
        [NameInMap("RecoveryIpAddress")]
        [Validation(Required=false)]
        public string RecoveryIpAddress { get; set; }

        /// <summary>
        /// <para>The memory size of the recovered instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4294967296</para>
        /// </summary>
        [NameInMap("RecoveryMemory")]
        [Validation(Required=false)]
        public long? RecoveryMemory { get; set; }

        /// <summary>
        /// <para>The ID of the vSwitch to which the recovered instance belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-uf61v3bg6r790ir22jqv4</para>
        /// </summary>
        [NameInMap("RecoveryNetwork")]
        [Validation(Required=false)]
        public string RecoveryNetwork { get; set; }

        /// <summary>
        /// <para>The ID of the recovery point.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rp-0001625ljmig7ahibe0y</para>
        /// </summary>
        [NameInMap("RecoveryPointId")]
        [Validation(Required=false)]
        public string RecoveryPointId { get; set; }

        /// <summary>
        /// <para>The time of the recovery point.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1637002799</para>
        /// </summary>
        [NameInMap("RecoveryPointTime")]
        [Validation(Required=false)]
        public long? RecoveryPointTime { get; set; }

        /// <summary>
        /// <para>The content of the script to be executed after the recovered instance starts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>echo &quot;127.0.0.1 kubernetes.docker.internal&quot; &gt;&gt; /etc/hosts</para>
        /// </summary>
        [NameInMap("RecoveryPostScriptContent")]
        [Validation(Required=false)]
        public string RecoveryPostScriptContent { get; set; }

        /// <summary>
        /// <para>The type of the script to be executed after the recovered instance starts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SHELL</para>
        /// </summary>
        [NameInMap("RecoveryPostScriptType")]
        [Validation(Required=false)]
        public string RecoveryPostScriptType { get; set; }

        /// <summary>
        /// <para>Specifies whether the recovered instance retains the IP address of the source server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryReserveIp")]
        [Validation(Required=false)]
        public bool? RecoveryReserveIp { get; set; }

        /// <summary>
        /// <para>Specifies whether the recovered instance uses DHCP to allocate IP addresses.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RecoveryUseDhcp")]
        [Validation(Required=false)]
        public bool? RecoveryUseDhcp { get; set; }

        /// <summary>
        /// <para>Specifies whether the recovered instance uses ESSDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryUseEssd")]
        [Validation(Required=false)]
        public bool? RecoveryUseEssd { get; set; }

        /// <summary>
        /// <para>Specifies whether the recovered instance uses SSDs.</para>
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
        /// <para>sr-000bak4sdet6gv8q0c2j</para>
        /// </summary>
        [NameInMap("ServerId")]
        [Validation(Required=false)]
        public string ServerId { get; set; }

    }

}

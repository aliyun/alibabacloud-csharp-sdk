// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class FailbackRequest : TeaModel {
        /// <summary>
        /// <para>Number of CPU cores for the disaster recovery instance</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("RecoveryCpu")]
        [Validation(Required=false)]
        public int? RecoveryCpu { get; set; }

        /// <summary>
        /// <para>Recovery site infrastructure ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>is-0007rvzart0rz2byr2x0</para>
        /// </summary>
        [NameInMap("RecoveryInfrastructureId")]
        [Validation(Required=false)]
        public string RecoveryInfrastructureId { get; set; }

        /// <summary>
        /// <para>Instance name for disaster recovery</para>
        /// 
        /// <b>Example:</b>
        /// <para>HDR_Recovery-sr-0007rvzart0rz2bv9fzm</para>
        /// </summary>
        [NameInMap("RecoveryInstanceName")]
        [Validation(Required=false)]
        public string RecoveryInstanceName { get; set; }

        /// <summary>
        /// <para>Instance type for disaster recovery. If not specified, the system automatically selects an available instance type based on the number of CPU cores and memory size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.c5.2xlarge</para>
        /// </summary>
        [NameInMap("RecoveryInstanceType")]
        [Validation(Required=false)]
        public string RecoveryInstanceType { get; set; }

        /// <summary>
        /// <para>Manually set the IP address for the failback instance</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.2.2</para>
        /// </summary>
        [NameInMap("RecoveryIpAddress")]
        [Validation(Required=false)]
        public string RecoveryIpAddress { get; set; }

        /// <summary>
        /// <para>Memory size for the disaster recovery instance, in MB</para>
        /// 
        /// <b>Example:</b>
        /// <para>4294967296</para>
        /// </summary>
        [NameInMap("RecoveryMemory")]
        [Validation(Required=false)]
        public long? RecoveryMemory { get; set; }

        /// <summary>
        /// <para>VSwitch ID of the failback instance</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1xmea0mkjtxqoubk7q8</para>
        /// </summary>
        [NameInMap("RecoveryNetwork")]
        [Validation(Required=false)]
        public string RecoveryNetwork { get; set; }

        /// <summary>
        /// <para>Recovery point ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>rp-0001625ljmig7ahibe0y</para>
        /// </summary>
        [NameInMap("RecoveryPointId")]
        [Validation(Required=false)]
        public string RecoveryPointId { get; set; }

        /// <summary>
        /// <para>Script content to run after the failback instance starts</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;echo &quot;127.0.0.1 kubernetes.docker.internal&quot; &gt;&gt; /etc/hosts&quot;</para>
        /// </summary>
        [NameInMap("RecoveryPostScriptContent")]
        [Validation(Required=false)]
        public string RecoveryPostScriptContent { get; set; }

        /// <summary>
        /// <para>Script type to run after the failback instance starts</para>
        /// 
        /// <b>Example:</b>
        /// <para>SHELL</para>
        /// </summary>
        [NameInMap("RecoveryPostScriptType")]
        [Validation(Required=false)]
        public string RecoveryPostScriptType { get; set; }

        /// <summary>
        /// <para>Retain the original IP address for the failback instance</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RecoveryReserveIp")]
        [Validation(Required=false)]
        public bool? RecoveryReserveIp { get; set; }

        /// <summary>
        /// <para>Use DHCP to assign an IP address to the failback instance</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryUseDhcp")]
        [Validation(Required=false)]
        public bool? RecoveryUseDhcp { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>Protected server ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>sr-000bzkmmlwghj95tnx15</para>
        /// </summary>
        [NameInMap("ServerId")]
        [Validation(Required=false)]
        public string ServerId { get; set; }

    }

}

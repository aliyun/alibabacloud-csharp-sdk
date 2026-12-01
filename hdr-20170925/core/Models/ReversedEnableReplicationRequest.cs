// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class ReversedEnableReplicationRequest : TeaModel {
        /// <summary>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("AppConsistentPointPolicy")]
        [Validation(Required=false)]
        public string AppConsistentPointPolicy { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("CrashConsistentPointPolicy")]
        [Validation(Required=false)]
        public string CrashConsistentPointPolicy { get; set; }

        /// <summary>
        /// <para>VSwitch ID of the recovery network for reverse replication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1xmea0mkjtxqoubk7q8</para>
        /// </summary>
        [NameInMap("RecoveryNetwork")]
        [Validation(Required=false)]
        public string RecoveryNetwork { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("ReplicationComputeResource")]
        [Validation(Required=false)]
        public string ReplicationComputeResource { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("ReplicationDatastore")]
        [Validation(Required=false)]
        public string ReplicationDatastore { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("ReplicationDns")]
        [Validation(Required=false)]
        public string ReplicationDns { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("ReplicationGateway")]
        [Validation(Required=false)]
        public string ReplicationGateway { get; set; }

        /// <summary>
        /// <para>Target site infrastructure ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>is-000bzkmmlwgibbduuoff</para>
        /// </summary>
        [NameInMap("ReplicationInfrastructureId")]
        [Validation(Required=false)]
        public string ReplicationInfrastructureId { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("ReplicationIpAddress")]
        [Validation(Required=false)]
        public string ReplicationIpAddress { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("ReplicationLocation")]
        [Validation(Required=false)]
        public string ReplicationLocation { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("ReplicationNetMask")]
        [Validation(Required=false)]
        public string ReplicationNetMask { get; set; }

        /// <summary>
        /// <para>VSwitch ID of the replication network for reverse replication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1ii4x07tey6sisg4blp</para>
        /// </summary>
        [NameInMap("ReplicationNetwork")]
        [Validation(Required=false)]
        public string ReplicationNetwork { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("ReplicationUseDhcp")]
        [Validation(Required=false)]
        public bool? ReplicationUseDhcp { get; set; }

        /// <summary>
        /// <para>Use the source instance for reverse replication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ReplicationUseOriginalInstance")]
        [Validation(Required=false)]
        public bool? ReplicationUseOriginalInstance { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>Protected server ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sr-000cm9ax8sh2381wa7kv</para>
        /// </summary>
        [NameInMap("ServerId")]
        [Validation(Required=false)]
        public string ServerId { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("ShadowInstanceType")]
        [Validation(Required=false)]
        public string ShadowInstanceType { get; set; }

    }

}

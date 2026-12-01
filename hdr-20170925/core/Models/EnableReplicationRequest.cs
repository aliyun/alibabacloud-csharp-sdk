// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class EnableReplicationRequest : TeaModel {
        /// <summary>
        /// <para>The recovery point policy.</para>
        /// </summary>
        [NameInMap("CrashConsistentPointPolicy")]
        [Validation(Required=false)]
        public string CrashConsistentPointPolicy { get; set; }

        /// <summary>
        /// <para>The ID of the vSwitch for the recovery network.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1g0s2u3b2kbn46kiy53</para>
        /// </summary>
        [NameInMap("RecoveryNetwork")]
        [Validation(Required=false)]
        public string RecoveryNetwork { get; set; }

        /// <summary>
        /// <para>The ID of the vSwitch for the replication network.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1g0s2u3b2kbn46kiy53</para>
        /// </summary>
        [NameInMap("ReplicationNetwork")]
        [Validation(Required=false)]
        public string ReplicationNetwork { get; set; }

        /// <summary>
        /// <para>Specifies whether the replica instance uses an ESSD.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ReplicationUseEssd")]
        [Validation(Required=false)]
        public bool? ReplicationUseEssd { get; set; }

        /// <summary>
        /// <para>Specifies whether the replication instance uses standard SSDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ReplicationUseSsd")]
        [Validation(Required=false)]
        public bool? ReplicationUseSsd { get; set; }

        /// <summary>
        /// <para>The ID of the protected server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sr-0005qxusucbo6yomzb9x</para>
        /// </summary>
        [NameInMap("ServerId")]
        [Validation(Required=false)]
        public string ServerId { get; set; }

    }

}

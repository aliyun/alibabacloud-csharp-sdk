// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class SessionClusterRunningInfo : TeaModel {
        /// <summary>
        /// <para>The update time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794225660</para>
        /// </summary>
        [NameInMap("lastUpdateTime")]
        [Validation(Required=false)]
        public long? LastUpdateTime { get; set; }

        /// <summary>
        /// <para>The IDs of the deployment jobs running on the session cluster.</para>
        /// </summary>
        [NameInMap("referenceDeploymentIds")]
        [Validation(Required=false)]
        public List<string> ReferenceDeploymentIds { get; set; }

        /// <summary>
        /// <para>The start time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794225600</para>
        /// </summary>
        [NameInMap("startedAt")]
        [Validation(Required=false)]
        public long? StartedAt { get; set; }

    }

}

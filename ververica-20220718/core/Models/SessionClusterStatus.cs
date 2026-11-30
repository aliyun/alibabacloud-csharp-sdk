// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class SessionClusterStatus : TeaModel {
        /// <summary>
        /// <para>The current status of the session cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RUNNING</para>
        /// </summary>
        [NameInMap("currentSessionClusterStatus")]
        [Validation(Required=false)]
        public string CurrentSessionClusterStatus { get; set; }

        /// <summary>
        /// <para>The session cluster failure information.</para>
        /// </summary>
        [NameInMap("failure")]
        [Validation(Required=false)]
        public SessionClusterFailureInfo Failure { get; set; }

        /// <summary>
        /// <para>The session cluster running information.</para>
        /// </summary>
        [NameInMap("running")]
        [Validation(Required=false)]
        public SessionClusterRunningInfo Running { get; set; }

    }

}

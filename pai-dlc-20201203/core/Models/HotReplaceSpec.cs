// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class HotReplaceSpec : TeaModel {
        /// <summary>
        /// <para>The list of pods to be replaced, such as dlcxxx-master-0 and dlcxxx-worker-1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[
        ///   &quot;dlcxxx-master-0&quot;,
        ///   &quot;dlcxxx-worker-0&quot;
        /// ]</para>
        /// </summary>
        [NameInMap("PodNames")]
        [Validation(Required=false)]
        public List<string> PodNames { get; set; }

        /// <summary>
        /// <para>The timeout period for preparing standby resources. Default value: 600 seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>300</para>
        /// </summary>
        [NameInMap("PreparationTimeoutSeconds")]
        [Validation(Required=false)]
        public int? PreparationTimeoutSeconds { get; set; }

    }

}

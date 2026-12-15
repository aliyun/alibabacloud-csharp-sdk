// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetAgentInstanceConfigRequest : TeaModel {
        /// <summary>
        /// <para>The process-level configuration ownership.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;workspace&quot;: &quot;test-workspace&quot;,
        ///     &quot;service&quot;: &quot;test-service&quot;
        /// }</para>
        /// </summary>
        [NameInMap("attributes")]
        [Validation(Required=false)]
        public Dictionary<string, string> Attributes { get; set; }

    }

}

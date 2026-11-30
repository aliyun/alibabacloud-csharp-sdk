// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class NodeExecutionContextDTO : TeaModel {
        /// <summary>
        /// <para>The context key-value pairs passed during workflow node execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;workflowId&quot;:&quot;00112233-4455-4677-8899-aabbccddeeff&quot;,&quot;workflowInstanceId&quot;:&quot;11223344-5566-4788-99aa-bbccddeeff00&quot;,&quot;scheduleTime&quot;:&quot;20261109120000&quot;,&quot;partitionGranularity&quot;:&quot;{&quot;interval&quot;:&quot;1&quot;,&quot;timeUnit&quot;:&quot;MINUTE&quot;}&quot;}</para>
        /// </summary>
        [NameInMap("context")]
        [Validation(Required=false)]
        public Dictionary<string, string> Context { get; set; }

    }

}

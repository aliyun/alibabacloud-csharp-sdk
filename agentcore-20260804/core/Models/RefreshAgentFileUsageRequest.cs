// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class RefreshAgentFileUsageRequest : TeaModel {
        /// <summary>
        /// <para>The optional service endpoint ID. If you omit this parameter, the workspace of the current agent is selected. If you specify this parameter, the file space of the endpoint is selected. The refresh results are queried in the same space.</para>
        /// 
        /// <b>Example:</b>
        /// <para>se-example</para>
        /// </summary>
        [NameInMap("serviceEndpointId")]
        [Validation(Required=false)]
        public string ServiceEndpointId { get; set; }

    }

}

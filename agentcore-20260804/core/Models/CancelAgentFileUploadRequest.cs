// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CancelAgentFileUploadRequest : TeaModel {
        /// <summary>
        /// <para>The optional service endpoint ID. If omitted, the workspace of the current agent is selected. If provided, the file space of the specified endpoint is selected. When stopping the session, the space used during the creation of the upload session is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>se-example</para>
        /// </summary>
        [NameInMap("serviceEndpointId")]
        [Validation(Required=false)]
        public string ServiceEndpointId { get; set; }

    }

}

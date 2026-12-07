// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateAgentFileUploadShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The request parameters for initiating an agent file upload.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string BodyShrink { get; set; }

        /// <summary>
        /// <para>The optional service endpoint ID. If omitted, the workspace of the current agent is selected. If provided, the file space of the specified endpoint is selected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>se-example</para>
        /// </summary>
        [NameInMap("serviceEndpointId")]
        [Validation(Required=false)]
        public string ServiceEndpointId { get; set; }

    }

}

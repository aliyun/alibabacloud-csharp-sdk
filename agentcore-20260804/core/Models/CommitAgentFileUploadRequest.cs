// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CommitAgentFileUploadRequest : TeaModel {
        /// <summary>
        /// <para>The request parameters for submitting an Agent file upload.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public CommitAgentFileUploadRequestBody Body { get; set; }
        public class CommitAgentFileUploadRequestBody : TeaModel {
            /// <summary>
            /// <para>The staging receipt for the current upload session. Pass this value back as-is when submitting the publication after a direct file upload.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ref-u1</para>
            /// </summary>
            [NameInMap("receipt")]
            [Validation(Required=false)]
            public string Receipt { get; set; }

        }

        /// <summary>
        /// <para>The optional service endpoint ID. If omitted, the workspace of the current agent is selected. If specified, the file space of the endpoint is selected. The space used when the upload session was created is retained during submission.</para>
        /// 
        /// <b>Example:</b>
        /// <para>se-example</para>
        /// </summary>
        [NameInMap("serviceEndpointId")]
        [Validation(Required=false)]
        public string ServiceEndpointId { get; set; }

    }

}

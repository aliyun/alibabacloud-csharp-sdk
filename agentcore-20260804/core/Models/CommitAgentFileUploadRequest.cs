// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CommitAgentFileUploadRequest : TeaModel {
        /// <summary>
        /// <para>The request parameters for submitting an agent file upload.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public CommitAgentFileUploadRequestBody Body { get; set; }
        public class CommitAgentFileUploadRequestBody : TeaModel {
            /// <summary>
            /// <para>The staging credential of the current upload session. Pass it back as is when submitting the publish request after a direct file upload.</para>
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
        /// <para>The optional service endpoint ID. If omitted, the workspace of the current agent is selected. If specified, the file space of the endpoint is selected. The space used during submission is the same as the one used when the upload session was created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>se-example</para>
        /// </summary>
        [NameInMap("serviceEndpointId")]
        [Validation(Required=false)]
        public string ServiceEndpointId { get; set; }

    }

}

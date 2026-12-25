// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetAgentSessionArtifactMetaRequest : TeaModel {
        /// <summary>
        /// <para>The ID provided by the requester. This value is returned as-is.</para>
        /// 
        /// <b>Example:</b>
        /// <para>900335678024</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The JSON-RPC version. Fixed at 2.0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2.0</para>
        /// </summary>
        [NameInMap("Jsonrpc")]
        [Validation(Required=false)]
        public string Jsonrpc { get; set; }

        /// <summary>
        /// <para>The business parameters.</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public GetAgentSessionArtifactMetaRequestParams Params { get; set; }
        public class GetAgentSessionArtifactMetaRequestParams : TeaModel {
            /// <summary>
            /// <para>The artifact path. This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mock/mock_report.md</para>
            /// </summary>
            [NameInMap("ArtifactPath")]
            [Validation(Required=false)]
            public string ArtifactPath { get; set; }

            /// <summary>
            /// <para>Specifies whether to include the content. Default value: true. If both optional parameters are omitted, the original content reading method is retained. Set this parameter to false and omit IncludeDownloadUrl when only metadata is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("IncludeContent")]
            [Validation(Required=false)]
            public bool? IncludeContent { get; set; }

            /// <summary>
            /// <para>Specifies whether to issue a temporary download URL for the current file. Default value: false. Set this parameter to true and set IncludeContent to false when downloading binary files.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IncludeDownloadUrl")]
            [Validation(Required=false)]
            public bool? IncludeDownloadUrl { get; set; }

            /// <summary>
            /// <para>The session ID. This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sess_0f12abc34</para>
            /// </summary>
            [NameInMap("SessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

        }

    }

}

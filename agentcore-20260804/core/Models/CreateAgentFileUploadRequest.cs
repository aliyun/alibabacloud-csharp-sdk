// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateAgentFileUploadRequest : TeaModel {
        /// <summary>
        /// <para>The request parameters for the agent file upload request.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public CreateAgentFileUploadRequestBody Body { get; set; }
        public class CreateAgentFileUploadRequestBody : TeaModel {
            /// <summary>
            /// <para>The parent directory path in the selected file space. The root directory is /, and subdirectories end with /.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/data/</para>
            /// </summary>
            [NameInMap("directory")]
            [Validation(Required=false)]
            public string Directory { get; set; }

            /// <summary>
            /// <para>The list of files to upload. Pass one item for a single file and multiple items for batch upload.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("files")]
            [Validation(Required=false)]
            public List<CreateAgentFileUploadRequestBodyFiles> Files { get; set; }
            public class CreateAgentFileUploadRequestBodyFiles : TeaModel {
                /// <summary>
                /// <para>The unique identifier assigned to the file by the caller in this batch upload, used to match the returned upload session.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>f1</para>
                /// </summary>
                [NameInMap("clientFileId")]
                [Validation(Required=false)]
                public string ClientFileId { get; set; }

                /// <summary>
                /// <para>The name of the file to upload.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>notes.txt</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The size of the file in bytes. The allowed size for a single file is 0 to 5,000,000,000 bytes.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>256</para>
                /// </summary>
                [NameInMap("sizeBytes")]
                [Validation(Required=false)]
                public long? SizeBytes { get; set; }

            }

        }

        /// <summary>
        /// <para>The optional service endpoint ID. If omitted, the workspace of the current agent is selected. If specified, the file space of the endpoint is selected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>se-example</para>
        /// </summary>
        [NameInMap("serviceEndpointId")]
        [Validation(Required=false)]
        public string ServiceEndpointId { get; set; }

    }

}

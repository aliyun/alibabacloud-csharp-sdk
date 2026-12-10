// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateAgentFileDownloadRequest : TeaModel {
        /// <summary>
        /// <para>The request parameters for requesting the download of agent files.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public CreateAgentFileDownloadRequestBody Body { get; set; }
        public class CreateAgentFileDownloadRequestBody : TeaModel {
            /// <summary>
            /// <para>The items selected for this operation. At least one item is required. If a directory is selected, all its descendants are included.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("items")]
            [Validation(Required=false)]
            public List<CreateAgentFileDownloadRequestBodyItems> Items { get; set; }
            public class CreateAgentFileDownloadRequestBodyItems : TeaModel {
                /// <summary>
                /// <para>The type of the item. FILE indicates a file, and DIRECTORY indicates a directory.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FILE</para>
                /// </summary>
                [NameInMap("kind")]
                [Validation(Required=false)]
                public string Kind { get; set; }

                /// <summary>
                /// <para>The path of the item in the selected file space. Directory paths must end with a forward slash (/).</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/data/notes.txt</para>
                /// </summary>
                [NameInMap("path")]
                [Validation(Required=false)]
                public string Path { get; set; }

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

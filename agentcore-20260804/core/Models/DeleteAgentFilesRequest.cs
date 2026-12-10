// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class DeleteAgentFilesRequest : TeaModel {
        /// <summary>
        /// <para>The request parameters for deleting an agent file or directory.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public DeleteAgentFilesRequestBody Body { get; set; }
        public class DeleteAgentFilesRequestBody : TeaModel {
            /// <summary>
            /// <para>The selected items for this operation. At least one item is required. If a directory is selected, all its descendants are included.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("items")]
            [Validation(Required=false)]
            public List<DeleteAgentFilesRequestBodyItems> Items { get; set; }
            public class DeleteAgentFilesRequestBodyItems : TeaModel {
                /// <summary>
                /// <para>The type of the item. Valid values: FILE: indicates a file. DIRECTORY: indicates a directory.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FILE</para>
                /// </summary>
                [NameInMap("kind")]
                [Validation(Required=false)]
                public string Kind { get; set; }

                /// <summary>
                /// <para>The path of the item in the selected file space. A directory path must end with a forward slash (/).</para>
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

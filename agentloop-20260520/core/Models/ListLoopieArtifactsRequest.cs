// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ListLoopieArtifactsRequest : TeaModel {
        /// <summary>
        /// <para>The path of the folder to list. You can specify threads/{threadId}/ or upload/ and their subdirectories. The maximum length of the path is 1,024 bytes.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>threads/thread-abc123/</para>
        /// </summary>
        [NameInMap("artifactPath")]
        [Validation(Required=false)]
        public string ArtifactPath { get; set; }

        /// <summary>
        /// <para>The maximum number of files and folders to return per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Omit this parameter for the first query. For subsequent queries in the same folder, pass the nextToken value from the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>token-example-001</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}

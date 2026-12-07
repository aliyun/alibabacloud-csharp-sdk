// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class ListAgentFileEntriesRequest : TeaModel {
        /// <summary>
        /// <para>The path of the parent directory in the selected file space. The root directory is /, and subdirectories end with /. If omitted, items are listed from the root directory.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/data/</para>
        /// </summary>
        [NameInMap("directory")]
        [Validation(Required=false)]
        public string Directory { get; set; }

        /// <summary>
        /// <para>Filters the current directory by item name. If omitted, all direct children are listed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>notes</para>
        /// </summary>
        [NameInMap("keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The item type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>FILE: File.</description></item>
        /// <item><description>DIRECTORY: Directory.
        /// If omitted, both files and directories are listed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FILE</para>
        /// </summary>
        [NameInMap("kind")]
        [Validation(Required=false)]
        public string Kind { get; set; }

        /// <summary>
        /// <para>The maximum number of items to return in a single request. If omitted or set to 0, the value defaults to 20. If the value exceeds 100, it is capped at 100. Negative values are invalid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Omit this parameter for the first request. For subsequent requests, pass the token exactly as returned. The directory, keyword, and type must remain consistent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>page-token-02</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The optional service endpoint ID. If omitted, the workspace of the current agent is selected. If specified, the file space of the endpoint is selected. The pagination token applies only to the original space.</para>
        /// 
        /// <b>Example:</b>
        /// <para>se-example</para>
        /// </summary>
        [NameInMap("serviceEndpointId")]
        [Validation(Required=false)]
        public string ServiceEndpointId { get; set; }

        /// <summary>
        /// <para>The number of matched items to skip. Default value: 0. If a token is specified, items are skipped starting from the position of the token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("skip")]
        [Validation(Required=false)]
        public int? Skip { get; set; }

    }

}

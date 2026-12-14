// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OpenAgent20260801.Models
{
    public class ListWorkspaceFilesRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of entries to return on a single page. Valid values: a positive integer. Default value: 20. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public string MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor. Do not specify this parameter for the first query. For subsequent queries, pass the nextToken value returned in the response of the previous page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJjdXJzb3IiOiJleGFtcGxlIn0=</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Filters files by the relative path prefix in the workspace. If you do not specify this parameter, files in all paths are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>output/</para>
        /// </summary>
        [NameInMap("prefix")]
        [Validation(Required=false)]
        public string Prefix { get; set; }

        /// <summary>
        /// <para>Filters files by category. Valid values: source (uploaded input files) and artifact (generated artifact files). If you do not specify this parameter, all files are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>artifact</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}

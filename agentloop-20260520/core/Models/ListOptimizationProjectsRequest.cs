// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ListOptimizationProjectsRequest : TeaModel {
        /// <summary>
        /// <para>Valid values: 1 to 100. Default value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token returned from the previous page. Use the same maxResults value for subsequent pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJ2IjoxLCJsayI6ImRpbmd0YWxrLXFhIn0.9-SlYAIYfBTWhYruMsV3m1UPW0JDDb1GDtwT5aTT0Wg</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}

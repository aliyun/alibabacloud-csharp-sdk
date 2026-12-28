// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListEventMetaCacheAllKeysRequest : TeaModel {
        /// <summary>
        /// <para>The keyword used to filter cache keys by name. You can specify a partial key name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>_cms_rule</para>
        /// </summary>
        [NameInMap("keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The maximum number of cache keys to return for each type. Default value: 100. If you specify a value greater than 200, the value is treated as 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. This operation ignores the specified token. You can omit this parameter when you call the operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The workspace identity. If specified, cache keys are filtered exactly by this identity. If omitted, a conditional query is performed based on other conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-cn-hangzhou-278432</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class ListWorkspacesRequest : TeaModel {
        /// <summary>
        /// <para>单页最多返回的记录数。</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>分页令牌。继续查询时沿用上一页返回的值，并保持筛选条件一致。</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJwYWdlIjoyfQ</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}

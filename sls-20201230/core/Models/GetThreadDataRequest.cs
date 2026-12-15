// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetThreadDataRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of conversation turns to return per page. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public long? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor. Pass the nextToken returned in the previous response to retrieve the next page. This parameter is not required for the first query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e81493d42a7d212810e0ac****</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}

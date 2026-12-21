// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListAgentModelsRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of results per page. If this parameter is omitted or set to 0, the default value 50 is used. If the value exceeds 100, the value 100 is used. A negative value returns a parameter error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Omit this parameter in the first request. To retrieve the next page, use the <c>NextToken</c> from the previous response. If a change to the directory invalidates the token, start again from the first page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cXdlbjMuOC1tYXg</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}

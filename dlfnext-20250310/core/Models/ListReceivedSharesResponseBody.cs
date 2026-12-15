// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class ListReceivedSharesResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination token used to retrieve the next page of results. A null value indicates that the current page is the last page of results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("nextPageToken")]
        [Validation(Required=false)]
        public string NextPageToken { get; set; }

        /// <summary>
        /// <para>The list of accepted shares.</para>
        /// </summary>
        [NameInMap("shares")]
        [Validation(Required=false)]
        public List<ReceivedShare> Shares { get; set; }

    }

}

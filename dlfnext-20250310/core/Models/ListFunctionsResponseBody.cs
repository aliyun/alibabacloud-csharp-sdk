// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class ListFunctionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The function definitions.</para>
        /// </summary>
        [NameInMap("functions")]
        [Validation(Required=false)]
        public List<string> Functions { get; set; }

        /// <summary>
        /// <para>The pagination token used to retrieve the next page of data. A null value indicates that the current query returns the last page of results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E8ABEB1C3DB893D16576269017992F57</para>
        /// </summary>
        [NameInMap("nextPageToken")]
        [Validation(Required=false)]
        public string NextPageToken { get; set; }

    }

}

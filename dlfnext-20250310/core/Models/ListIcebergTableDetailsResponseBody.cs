// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class ListIcebergTableDetailsResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination token used to retrieve the next page of data. A null value indicates that the current query has reached the last page of results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("nextPageToken")]
        [Validation(Required=false)]
        public string NextPageToken { get; set; }

        /// <summary>
        /// <para>The list of tables.</para>
        /// </summary>
        [NameInMap("tableDetails")]
        [Validation(Required=false)]
        public List<IcebergTable> TableDetails { get; set; }

    }

}

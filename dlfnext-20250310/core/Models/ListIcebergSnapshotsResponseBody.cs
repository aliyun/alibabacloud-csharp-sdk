// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class ListIcebergSnapshotsResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination token used to retrieve the next page of data. A null value indicates that the current page is the last page of results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E8ABEB1C3DB893D16576269017992F57</para>
        /// </summary>
        [NameInMap("nextPageToken")]
        [Validation(Required=false)]
        public string NextPageToken { get; set; }

        /// <summary>
        /// <para>The list of snapshots.</para>
        /// </summary>
        [NameInMap("snapshots")]
        [Validation(Required=false)]
        public List<IcebergSnapshot> Snapshots { get; set; }

    }

}

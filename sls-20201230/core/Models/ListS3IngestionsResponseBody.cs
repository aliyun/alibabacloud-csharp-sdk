// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ListS3IngestionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of tasks returned on the current page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The detailed task configurations.</para>
        /// </summary>
        [NameInMap("results")]
        [Validation(Required=false)]
        public List<S3Ingestion> Results { get; set; }

        /// <summary>
        /// <para>The total number of tasks that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class StartSqlExecutionBody : TeaModel {
        /// <summary>
        /// <para>The execution description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order data query</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ID of the associated query script. This is a required parameter that provides execution environment configurations, such as Session Cluster and Flink configurations, and serves as the parentResourceId for deduplication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sql-f-abc123xyz</para>
        /// </summary>
        [NameInMap("sqlFileId")]
        [Validation(Required=false)]
        public string SqlFileId { get; set; }

        /// <summary>
        /// <para>The content of the SQL script to execute.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT * FROM orders;</para>
        /// </summary>
        [NameInMap("sqlScript")]
        [Validation(Required=false)]
        public string SqlScript { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class SubmitPreviewResult : TeaModel {
        /// <summary>
        /// <para>The query ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>query-1</para>
        /// </summary>
        [NameInMap("queryId")]
        [Validation(Required=false)]
        public string QueryId { get; set; }

        /// <summary>
        /// <para>session id</para>
        /// 
        /// <b>Example:</b>
        /// <para>session-1</para>
        /// </summary>
        [NameInMap("sessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <para>The list of result table schemas returned by the SQL query preview.</para>
        /// </summary>
        [NameInMap("tableSchemas")]
        [Validation(Required=false)]
        public List<TableSchema> TableSchemas { get; set; }

    }

}

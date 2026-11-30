// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class FetchResult : TeaModel {
        /// <summary>
        /// <para>The message returned when retrieving the query result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>查询结果获取成功。</para>
        /// </summary>
        [NameInMap("resultMessage")]
        [Validation(Required=false)]
        public string ResultMessage { get; set; }

        /// <summary>
        /// <para>The type of the query result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RESULT_TYPE_FINISHED</para>
        /// </summary>
        [NameInMap("resultType")]
        [Validation(Required=false)]
        public string ResultType { get; set; }

        /// <summary>
        /// <para>The list of result tables in the query result.</para>
        /// </summary>
        [NameInMap("tableResults")]
        [Validation(Required=false)]
        public List<TableResult> TableResults { get; set; }

    }

}

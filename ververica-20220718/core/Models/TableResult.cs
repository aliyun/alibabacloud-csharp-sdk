// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class TableResult : TeaModel {
        /// <summary>
        /// <para>The ID of the collect sink operator corresponding to the result table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7b9d2965-0716-46d3-b0c2-673e245943a2</para>
        /// </summary>
        [NameInMap("collectSinkOperatorId")]
        [Validation(Required=false)]
        public string CollectSinkOperatorId { get; set; }

        /// <summary>
        /// <para>The change information for each row in the result table.</para>
        /// </summary>
        [NameInMap("rowUpdates")]
        [Validation(Required=false)]
        public List<RowUpdate> RowUpdates { get; set; }

        /// <summary>
        /// <para>The name of the result table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>orders</para>
        /// </summary>
        [NameInMap("tableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

    }

}

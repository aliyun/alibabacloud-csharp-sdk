// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class StartSqlExecutionResult : TeaModel {
        /// <summary>
        /// <para>Indicates whether the execution is newly created. A value of false indicates that an existing non-terminal execution is reused.</para>
        /// </summary>
        [NameInMap("newlyCreated")]
        [Validation(Required=false)]
        public bool? NewlyCreated { get; set; }

        /// <summary>
        /// <para>The ID of the SQL execution in UUID format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exec-sql-20250405abc</para>
        /// </summary>
        [NameInMap("sqlExecutionId")]
        [Validation(Required=false)]
        public string SqlExecutionId { get; set; }

        /// <summary>
        /// <para>Indicates whether the operation is successful.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}

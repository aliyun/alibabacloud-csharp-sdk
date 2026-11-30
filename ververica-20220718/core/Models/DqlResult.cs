// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class DqlResult : TeaModel {
        /// <summary>
        /// <para>The index of the corresponding SQL statement.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("statementIndex")]
        [Validation(Required=false)]
        public int? StatementIndex { get; set; }

        /// <summary>
        /// <para>The preview submission result.</para>
        /// </summary>
        [NameInMap("submitPreviewResult")]
        [Validation(Required=false)]
        public SubmitPreviewResult SubmitPreviewResult { get; set; }

        /// <summary>
        /// <para>The list of table query results.</para>
        /// </summary>
        [NameInMap("tableResults")]
        [Validation(Required=false)]
        public List<TableResult> TableResults { get; set; }

    }

}

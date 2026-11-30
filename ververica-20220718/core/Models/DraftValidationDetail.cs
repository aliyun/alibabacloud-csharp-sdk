// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class DraftValidationDetail : TeaModel {
        /// <summary>
        /// <para>The list of fault details for the data validation of the job draft metadata.</para>
        /// </summary>
        [NameInMap("draftMetaInfoErrorDetails")]
        [Validation(Required=false)]
        public List<DraftMetaInfoErrorDetail> DraftMetaInfoErrorDetails { get; set; }

        /// <summary>
        /// <para>The error details of the SQL check.</para>
        /// </summary>
        [NameInMap("sqlErrorDetail")]
        [Validation(Required=false)]
        public ValidationErrorDetails SqlErrorDetail { get; set; }

        /// <summary>
        /// <para>The SQL check result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>VALIDATION_RESULT_VALID_INSERT_QUERY</para>
        /// </summary>
        [NameInMap("sqlValidationResult")]
        [Validation(Required=false)]
        public string SqlValidationResult { get; set; }

    }

}

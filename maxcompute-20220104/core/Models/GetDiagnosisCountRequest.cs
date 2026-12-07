// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetDiagnosisCountRequest : TeaModel {
        /// <summary>
        /// <para>The start time of the query, specified as a UNIX timestamp in seconds. The value must be greater than 0 and earlier than the value of to.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735689600</para>
        /// </summary>
        [NameInMap("from")]
        [Validation(Required=false)]
        public long? From { get; set; }

        /// <summary>
        /// <para>The end time of the query, specified as a UNIX timestamp in seconds. The value must be greater than the value of from, and the difference between the two values must not exceed 604,800 seconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735776000</para>
        /// </summary>
        [NameInMap("to")]
        [Validation(Required=false)]
        public long? To { get; set; }

    }

}

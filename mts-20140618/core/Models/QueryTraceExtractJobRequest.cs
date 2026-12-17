// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class QueryTraceExtractJobRequest : TeaModel {
        /// <summary>
        /// <para>The job ID. You can obtain this ID from the response parameters of the API operation that submits a tracing watermark extraction job.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>31fa3c9ca8134fb4b0b0f7878301****</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

    }

}

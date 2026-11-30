// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class QueryTraceExtractJobRequest : TeaModel {
        /// <summary>
        /// <para>The job ID. You can obtain this ID from the response parameters returned after submitting a tracing watermark extraction job.</para>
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

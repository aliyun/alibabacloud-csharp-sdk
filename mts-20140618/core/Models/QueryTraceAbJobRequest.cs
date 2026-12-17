// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class QueryTraceAbJobRequest : TeaModel {
        /// <summary>
        /// <para>The job ID. You can obtain the job ID from the response parameters returned when you submit a video tracing watermark A/B stream job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>31fa3c9ca8134fb4b0b0f7878301****</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The media ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3e6149d5a8c944c09b1a8d2dc3e4****</para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class GetAiGenerationWithSuperResolutionJobRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the task returned by calling SubmitAiGenerationWithSuperResolutionJob. The ID must be 1 to 64 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agsr_548b051341e04d39833554ff55f0fceb</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The ID of the team to which the query scope belongs. Only teams under the current account are supported. If this parameter is omitted, the default team is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456_default</para>
        /// </summary>
        [NameInMap("TeamId")]
        [Validation(Required=false)]
        public string TeamId { get; set; }

        /// <summary>
        /// <para>The prompt language used when a request error occurs. Valid values: zh-CN (Simplified Chinese) and en-US (English). Default value: zh-CN. The ErrorMessage returned when a task fails is in English.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("YikeLang")]
        [Validation(Required=false)]
        public string YikeLang { get; set; }

    }

}

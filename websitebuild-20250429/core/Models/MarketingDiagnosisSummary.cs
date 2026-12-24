// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class MarketingDiagnosisSummary : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>0.42</para>
        /// </summary>
        [NameInMap("BrandMentionRate")]
        [Validation(Required=false)]
        public double? BrandMentionRate { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>示例科技</para>
        /// </summary>
        [NameInMap("BrandName")]
        [Validation(Required=false)]
        public string BrandName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1795658460000</para>
        /// </summary>
        [NameInMap("CompletedAt")]
        [Validation(Required=false)]
        public long? CompletedAt { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>diagnosis_example001</para>
        /// </summary>
        [NameInMap("DiagnosisId")]
        [Validation(Required=false)]
        public string DiagnosisId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para><a href="https://example.com/">https://example.com/</a></para>
        /// </summary>
        [NameInMap("TargetUrl")]
        [Validation(Required=false)]
        public string TargetUrl { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>bwb_example001</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}

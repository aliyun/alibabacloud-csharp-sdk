// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class GenerateFindingRecommendationRequest : TeaModel {
        /// <summary>
        /// <para>The name of the analyzer.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MyAnalyzer</para>
        /// </summary>
        [NameInMap("AnalyzerName")]
        [Validation(Required=false)]
        public string AnalyzerName { get; set; }

        /// <summary>
        /// <para>The ID of the finding.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fd0c7370-3cae-4c80-a01d-6a05dfb707e4</para>
        /// </summary>
        [NameInMap("FindingId")]
        [Validation(Required=false)]
        public string FindingId { get; set; }

    }

}

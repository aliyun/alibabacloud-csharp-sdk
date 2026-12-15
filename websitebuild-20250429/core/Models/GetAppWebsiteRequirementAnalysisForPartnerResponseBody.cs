// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class GetAppWebsiteRequirementAnalysisForPartnerResponseBody : TeaModel {
        /// <summary>
        /// <para>The website requirement analysis result, which includes the analysis status. When the analysis is complete, the requirement analysis content and input revision identifier are returned.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public GetAppWebsiteRequirementAnalysisForPartnerResponseBodyModule Module { get; set; }
        public class GetAppWebsiteRequirementAnalysisForPartnerResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The Markdown content of the website requirement analysis for the original customer website building conversation. This field is returned only when the status is READY.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Build a corporate website to showcase products and contact information</para>
            /// </summary>
            [NameInMap("AnalysisDetail")]
            [Validation(Required=false)]
            public string AnalysisDetail { get; set; }

            /// <summary>
            /// <para>The analysis status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>READY: The analysis is completed.</description></item>
            /// <item><description>EMPTY: No customer history is available.</description></item>
            /// <item><description>PENDING: The analysis is in progress. You can query the same instance later.</description></item>
            /// <item><description>FAILED: The analysis failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("AnalysisStatus")]
            [Validation(Required=false)]
            public string AnalysisStatus { get; set; }

            /// <summary>
            /// <para>The customer input revision identifier. This field is returned only when the status is READY.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rev-1</para>
            /// </summary>
            [NameInMap("InputRevision")]
            [Validation(Required=false)]
            public string InputRevision { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345678-1234-1234-1234-123456789ABC</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

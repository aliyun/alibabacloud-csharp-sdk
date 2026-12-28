// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UnapplyAlertRuleTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The processing result of the cancellation, including the alert rule count and processing details. Synchronous calls return the current processing result, while asynchronous calls return the initial result first.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UnapplyAlertRuleTemplateResponseBodyData Data { get; set; }
        public class UnapplyAlertRuleTemplateResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of rules that failed to be converted. This field is 0 in the cancellation process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("convertFailed")]
            [Validation(Required=false)]
            public string ConvertFailed { get; set; }

            /// <summary>
            /// <para>The list of alert rule templates in the result. An empty list is returned for the cancellation.</para>
            /// </summary>
            [NameInMap("data")]
            [Validation(Required=false)]
            public List<AlertRuleTemplate> Data { get; set; }

            /// <summary>
            /// <para>The failure count. If a deletion fails or an entire batch is rejected, the count is calculated based on the number of involved rules. If an exception is thrown when querying the rules to be deleted, the count is 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("failed")]
            [Validation(Required=false)]
            public string Failed { get; set; }

            /// <summary>
            /// <para>The list of processing details for the cancellation, which records information such as query exceptions, entire batch rejections, or deletion failures.</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<string> Messages { get; set; }

            /// <summary>
            /// <para>The number of skipped rules counted in the result. This field is 0 in the cancellation process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("skipped")]
            [Validation(Required=false)]
            public string Skipped { get; set; }

            /// <summary>
            /// <para>The number of submitted alert rules in the batches that are successfully returned by the downstream batch deletion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("success")]
            [Validation(Required=false)]
            public string Success { get; set; }

            /// <summary>
            /// <para>The number of alert rules included in the current cancellation after querying and filtering.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("total")]
            [Validation(Required=false)]
            public string Total { get; set; }

            /// <summary>
            /// <para>The number of updated rules. This field is 0 in the cancellation process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("updated")]
            [Validation(Required=false)]
            public string Updated { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>5d0e6598-1d1b-47b8-a701-e1d45c080101</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

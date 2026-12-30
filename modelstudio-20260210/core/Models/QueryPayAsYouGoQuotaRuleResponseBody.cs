// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ModelStudio20260210.Models
{
    public class QueryPayAsYouGoQuotaRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<QueryPayAsYouGoQuotaRuleResponseBodyData> Data { get; set; }
        public class QueryPayAsYouGoQuotaRuleResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The budget object type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>workSpaceId</para>
            /// </summary>
            [NameInMap("accSubObjType")]
            [Validation(Required=false)]
            public string AccSubObjType { get; set; }

            /// <summary>
            /// <para>The budget object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ws-123abc</para>
            /// </summary>
            [NameInMap("accSubObjValue")]
            [Validation(Required=false)]
            public string AccSubObjValue { get; set; }

            /// <summary>
            /// <para>The status of the alert rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>active</para>
            /// </summary>
            [NameInMap("alertStatus")]
            [Validation(Required=false)]
            public string AlertStatus { get; set; }

            /// <summary>
            /// <para>The budget alert threshold. The value is a percentage. For example, to trigger an alert when the usage reaches 80%, set this parameter to 80.</para>
            /// 
            /// <b>Example:</b>
            /// <para>80</para>
            /// </summary>
            [NameInMap("alertThresholdAmount")]
            [Validation(Required=false)]
            public double? AlertThresholdAmount { get; set; }

            /// <summary>
            /// <para>The current cumulative amount.</para>
            /// 
            /// <b>Example:</b>
            /// <para>600</para>
            /// </summary>
            [NameInMap("currentAmount")]
            [Validation(Required=false)]
            public double? CurrentAmount { get; set; }

            /// <summary>
            /// <para>Specifies whether to immediately stop the service when the budget limit is reached.</para>
            /// 
            /// <b>Example:</b>
            /// <para>active</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The budget limit threshold. Unit: CNY or USD, depending on the currency of the account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("thresholdAmount")]
            [Validation(Required=false)]
            public double? ThresholdAmount { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>E4C14AE6-E987-5C2F-9230-9960AB48F4F2</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The request is successful.</description></item>
        /// <item><description>false: The request fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}

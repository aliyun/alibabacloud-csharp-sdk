// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class IntelligenceDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial when the RAM user lacks the required permissions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public IntelligenceDetailResponseBodyData Data { get; set; }
        public class IntelligenceDetailResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The Alibaba Cloud logon name of the customer that corresponds to the UID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>admin</para>
            /// </summary>
            [NameInMap("AccountName")]
            [Validation(Required=false)]
            public string AccountName { get; set; }

            /// <summary>
            /// <para>The account association type. Valid values: 1: Cloud association. 2: MaaS association.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("BusinessRelationType")]
            [Validation(Required=false)]
            public int? BusinessRelationType { get; set; }

            /// <summary>
            /// <para>The name of the customer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>XXXX Co., Ltd</para>
            /// </summary>
            [NameInMap("CustomerName")]
            [Validation(Required=false)]
            public string CustomerName { get; set; }

            /// <summary>
            /// <para>The names of the employees following up. Multiple names are separated by commas.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhang San</para>
            /// </summary>
            [NameInMap("EmployeeAccountName")]
            [Validation(Required=false)]
            public string EmployeeAccountName { get; set; }

            /// <summary>
            /// <para>The latest feedback information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Contacted the customer. The customer is interested. An order has been placed</para>
            /// </summary>
            [NameInMap("FeedbackInfo")]
            [Validation(Required=false)]
            public string FeedbackInfo { get; set; }

            /// <summary>
            /// <para>The operator who provided the most recent feedback.</para>
            /// 
            /// <b>Example:</b>
            /// <para>abc</para>
            /// </summary>
            [NameInMap("FeedbackOperator")]
            [Validation(Required=false)]
            public string FeedbackOperator { get; set; }

            /// <summary>
            /// <para>The feedback status.</para>
            /// </summary>
            [NameInMap("FeedbackStatus")]
            [Validation(Required=false)]
            public string FeedbackStatus { get; set; }

            /// <summary>
            /// <para>The time of the first feedback.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-07 10:27:46</para>
            /// </summary>
            [NameInMap("FeedbackTime")]
            [Validation(Required=false)]
            public string FeedbackTime { get; set; }

            /// <summary>
            /// <para>The follow-up duration in working days. This value is calculated only when GroupStatus is 2. Otherwise, the value is null.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("FollowDays")]
            [Validation(Required=false)]
            public int? FollowDays { get; set; }

            /// <summary>
            /// <para>The creation time of the group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-07 10:27:46</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The ID of the group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12331</para>
            /// </summary>
            [NameInMap("GroupId")]
            [Validation(Required=false)]
            public long? GroupId { get; set; }

            /// <summary>
            /// <para>The group status. Valid values: 1: Unprocessed. 2: Following up. 3: Not interested. 4: Interested. 5: Invalidated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("GroupStatus")]
            [Validation(Required=false)]
            public int? GroupStatus { get; set; }

            /// <summary>
            /// <para>The number of intelligence items in the group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("IntelligenceCount")]
            [Validation(Required=false)]
            public int? IntelligenceCount { get; set; }

            /// <summary>
            /// <para>The time of the latest intelligence. This field is used for sorting the list.</para>
            /// </summary>
            [NameInMap("LatestIntelligenceTime")]
            [Validation(Required=false)]
            public string LatestIntelligenceTime { get; set; }

            /// <summary>
            /// <para>The ID of the opportunity associated with the feedback.</para>
            /// 
            /// <b>Example:</b>
            /// <para>202610121123</para>
            /// </summary>
            [NameInMap("OpportunityId")]
            [Validation(Required=false)]
            public string OpportunityId { get; set; }

            /// <summary>
            /// <para>The name of the opportunity associated with the feedback.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Cloud migration opportunity</para>
            /// </summary>
            [NameInMap("OpportunityName")]
            [Validation(Required=false)]
            public string OpportunityName { get; set; }

            /// <summary>
            /// <para>The partner PK.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123453267812</para>
            /// </summary>
            [NameInMap("PartnerPk")]
            [Validation(Required=false)]
            public long? PartnerPk { get; set; }

            /// <summary>
            /// <para>The customer UID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1647668856741998</para>
            /// </summary>
            [NameInMap("Uid")]
            [Validation(Required=false)]
            public long? Uid { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Msg")]
        [Validation(Required=false)]
        public string Msg { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9C14ADFE-DF0A-54D4-8BD5-45D0839246B4</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

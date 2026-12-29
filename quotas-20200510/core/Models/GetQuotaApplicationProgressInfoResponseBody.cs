// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Quotas20200510.Models
{
    public class GetQuotaApplicationProgressInfoResponseBody : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>PARAMETER.ILLEGALL</para>
        /// </summary>
        [NameInMap("DynamicCode")]
        [Validation(Required=false)]
        public string DynamicCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>Parameter[%s] is required.</para>
        /// </summary>
        [NameInMap("DynamicMessage")]
        [Validation(Required=false)]
        public string DynamicMessage { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>RAM.PERMISSION.DENIED</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>You are not authorized to do this action or the API input parameter is invalid.</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        [NameInMap("Module")]
        [Validation(Required=false)]
        public GetQuotaApplicationProgressInfoResponseBodyModule Module { get; set; }
        public class GetQuotaApplicationProgressInfoResponseBodyModule : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>6b0e2312-6d38-4cd4-a03e-8a429d90e7a2</para>
            /// </summary>
            [NameInMap("ApplicationId")]
            [Validation(Required=false)]
            public string ApplicationId { get; set; }

            [NameInMap("EstimatedApprovalDuration")]
            [Validation(Required=false)]
            public GetQuotaApplicationProgressInfoResponseBodyModuleEstimatedApprovalDuration EstimatedApprovalDuration { get; set; }
            public class GetQuotaApplicationProgressInfoResponseBodyModuleEstimatedApprovalDuration : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("Duration")]
                [Validation(Required=false)]
                public int? Duration { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>day</para>
                /// </summary>
                [NameInMap("Unit")]
                [Validation(Required=false)]
                public string Unit { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>84</para>
            /// </summary>
            [NameInMap("Percent")]
            [Validation(Required=false)]
            public int? Percent { get; set; }

            [NameInMap("ReminderInfo")]
            [Validation(Required=false)]
            public GetQuotaApplicationProgressInfoResponseBodyModuleReminderInfo ReminderInfo { get; set; }
            public class GetQuotaApplicationProgressInfoResponseBodyModuleReminderInfo : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("CanRemind")]
                [Validation(Required=false)]
                public bool? CanRemind { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>2026-12-28T04:00:00Z</para>
                /// </summary>
                [NameInMap("NextRemindTime")]
                [Validation(Required=false)]
                public string NextRemindTime { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>A reminder has recently been sent for this application.</para>
                /// </summary>
                [NameInMap("Reason")]
                [Validation(Required=false)]
                public string Reason { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>Process</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>CB38DDF9-B1E0-48C1-9966-19C443C2841E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}

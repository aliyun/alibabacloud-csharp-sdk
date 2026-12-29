// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TravelokaIssueCheckResponseBody : TeaModel {
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TravelokaIssueCheckResponseBodyData Data { get; set; }
        public class TravelokaIssueCheckResponseBodyData : TeaModel {
            [NameInMap("TracerId")]
            [Validation(Required=false)]
            public string TracerId { get; set; }

            [NameInMap("booking")]
            [Validation(Required=false)]
            public TravelokaIssueCheckResponseBodyDataBooking Booking { get; set; }
            public class TravelokaIssueCheckResponseBodyDataBooking : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>ON123456</para>
                /// </summary>
                [NameInMap("issuanceId")]
                [Validation(Required=false)]
                public string IssuanceId { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>PENDING</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>U1</para>
                /// </summary>
                [NameInMap("uniqueId")]
                [Validation(Required=false)]
                public string UniqueId { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>ISSUED</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>CreateOrderFailed</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>创建订单失败</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>260E4F99-983D-1919-834C-5C42E98E5B2B</para>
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

        [NameInMap("TracerId")]
        [Validation(Required=false)]
        public string TracerId { get; set; }

    }

}

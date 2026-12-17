// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class OutboundQueryRecordListResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed information about access denial returned when the RAM user does not have the required permissions in the POP API response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The return code. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The paginated result of outbound call records.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public OutboundQueryRecordListResponseBodyData Data { get; set; }
        public class OutboundQueryRecordListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The detailed information about access denial returned when the RAM user does not have the required permissions in the POP API response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("AccessDeniedDetail")]
            [Validation(Required=false)]
            public string AccessDeniedDetail { get; set; }

            /// <summary>
            /// <para>The return code. A value of 200 indicates success.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The list of outbound call records.</para>
            /// </summary>
            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<OutboundQueryRecordListResponseBodyDataData> Data { get; set; }
            public class OutboundQueryRecordListResponseBodyDataData : TeaModel {
                /// <summary>
                /// <para>The content of the ASR transcript.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The customer expressed a purchase intention recently..</para>
                /// </summary>
                [NameInMap("AsrText")]
                [Validation(Required=false)]
                public string AsrText { get; set; }

                /// <summary>
                /// <para>The display content of the ASR transcript. It is a JSON array string concatenated sentence by sentence according to the speaker, such as [&quot;Partner: xxx&quot;, &quot;Customer: yyy&quot;].</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;Partner: Hello, is this Example Technology Co., Ltd.?&quot;, &quot;Customer: Yes, please go ahead.&quot;]</para>
                /// </summary>
                [NameInMap("AsrTextShow")]
                [Validation(Required=false)]
                public string AsrTextShow { get; set; }

                /// <summary>
                /// <para>The duration of the call, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>340</para>
                /// </summary>
                [NameInMap("CallDuration")]
                [Validation(Required=false)]
                public long? CallDuration { get; set; }

                /// <summary>
                /// <para>The end time of the call. Format: yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-18 10:26:10</para>
                /// </summary>
                [NameInMap("CallEndTime")]
                [Validation(Required=false)]
                public string CallEndTime { get; set; }

                /// <summary>
                /// <para>The start time of the call. Format: yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-18 10:20:30</para>
                /// </summary>
                [NameInMap("CallStartTime")]
                [Validation(Required=false)]
                public string CallStartTime { get; set; }

                /// <summary>
                /// <para>The call status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Waiting for answer.</description></item>
                /// <item><description>2: Connecting.</description></item>
                /// <item><description>3: Call completed.</description></item>
                /// <item><description>4: No answer.</description></item>
                /// <item><description>5: Rejected.</description></item>
                /// <item><description>6: Call failed.</description></item>
                /// <item><description>7: Canceled by agent.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("CallStatus")]
                [Validation(Required=false)]
                public int? CallStatus { get; set; }

                /// <summary>
                /// <para>The Chinese name of the call status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>通话完成</para>
                /// </summary>
                [NameInMap("CallStatusName")]
                [Validation(Required=false)]
                public string CallStatusName { get; set; }

                /// <summary>
                /// <para>The name of the caller.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Li Si</para>
                /// </summary>
                [NameInMap("CallerName")]
                [Validation(Required=false)]
                public string CallerName { get; set; }

                /// <summary>
                /// <para>The name of the contact. The name is masked by retaining the first character and replacing the remaining characters with asterisks (*).</para>
                /// 
                /// <b>Example:</b>
                /// <para>Z*</para>
                /// </summary>
                [NameInMap("ContactName")]
                [Validation(Required=false)]
                public string ContactName { get; set; }

                /// <summary>
                /// <para>The contact phone number. The phone number is masked by retaining only the last four digits.</para>
                /// 
                /// <b>Example:</b>
                /// <para>****8000</para>
                /// </summary>
                [NameInMap("ContactPhone")]
                [Validation(Required=false)]
                public string ContactPhone { get; set; }

                /// <summary>
                /// <para>The unique identifier of the CTI call.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cti-20261118-0001</para>
                /// </summary>
                [NameInMap("CtiId")]
                [Validation(Required=false)]
                public string CtiId { get; set; }

                /// <summary>
                /// <para>The name of the customer account. The name is masked by retaining only the last four characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>**** Co., Ltd</para>
                /// </summary>
                [NameInMap("CustomerAccountName")]
                [Validation(Required=false)]
                public string CustomerAccountName { get; set; }

                /// <summary>
                /// <para>The name of the customer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Example Technology Co., Ltd</para>
                /// </summary>
                [NameInMap("CustomerName")]
                [Validation(Required=false)]
                public string CustomerName { get; set; }

                /// <summary>
                /// <para>The UID of the customer. The UID is masked by retaining only the last four digits.</para>
                /// 
                /// <b>Example:</b>
                /// <para>****7890</para>
                /// </summary>
                [NameInMap("CustomerUid")]
                [Validation(Required=false)]
                public string CustomerUid { get; set; }

                /// <summary>
                /// <para>The time when the record was created. Format: yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-18 10:20:30</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>Indicates whether an ASR transcript is available.</para>
                /// </summary>
                [NameInMap("HasAsrText")]
                [Validation(Required=false)]
                public bool? HasAsrText { get; set; }

                /// <summary>
                /// <para>Indicates whether a recording is available.</para>
                /// </summary>
                [NameInMap("HasRecording")]
                [Validation(Required=false)]
                public bool? HasRecording { get; set; }

                /// <summary>
                /// <para>The name of the lead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Cloud server purchase intention, database upgrade requirement</para>
                /// </summary>
                [NameInMap("LeadName")]
                [Validation(Required=false)]
                public string LeadName { get; set; }

                /// <summary>
                /// <para>The signed URL for recording playback. The URL is valid for 2 hours.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://oss.example.com/record/cti-20261118-0001.wav?sign=xxx">https://oss.example.com/record/cti-20261118-0001.wav?sign=xxx</a></para>
                /// </summary>
                [NameInMap("RecordingUrl")]
                [Validation(Required=false)]
                public string RecordingUrl { get; set; }

                /// <summary>
                /// <para>The summary of the call.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The customer has an intention to purchase cloud servers and agreed to further communicate next week</para>
                /// </summary>
                [NameInMap("Summary")]
                [Validation(Required=false)]
                public string Summary { get; set; }

            }

            /// <summary>
            /// <para>The HTTP status code used in the response of the POP API.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("HttpStatusCode")]
            [Validation(Required=false)]
            public int? HttpStatusCode { get; set; }

            /// <summary>
            /// <para>The message. This is a compatibility field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Msg")]
            [Validation(Required=false)]
            public string Msg { get; set; }

            /// <summary>
            /// <para>The pagination information compatible with the legacy fenxiao-service API.</para>
            /// </summary>
            [NameInMap("PageInfo")]
            [Validation(Required=false)]
            public OutboundQueryRecordListResponseBodyDataPageInfo PageInfo { get; set; }
            public class OutboundQueryRecordListResponseBodyDataPageInfo : TeaModel {
                /// <summary>
                /// <para>The current page number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Page")]
                [Validation(Required=false)]
                public int? Page { get; set; }

                /// <summary>
                /// <para>The number of entries per page.</para>
                /// 
                /// <b>Example:</b>
                /// <para>50</para>
                /// </summary>
                [NameInMap("PageSize")]
                [Validation(Required=false)]
                public int? PageSize { get; set; }

                /// <summary>
                /// <para>The total number of entries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Total")]
                [Validation(Required=false)]
                public int? Total { get; set; }

            }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNo")]
            [Validation(Required=false)]
            public int? PageNo { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The request ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>A1B2C3D4-0006</para>
            /// </summary>
            [NameInMap("RequestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>The total number of records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public int? Total { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code used in the response of the POP API.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The message. This is a compatibility field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("Msg")]
        [Validation(Required=false)]
        public string Msg { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-0006</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

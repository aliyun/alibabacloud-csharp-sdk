// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class OutboundQueryRecordListResponseBody : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        [NameInMap("Data")]
        [Validation(Required=false)]
        public OutboundQueryRecordListResponseBodyData Data { get; set; }
        public class OutboundQueryRecordListResponseBodyData : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("AccessDeniedDetail")]
            [Validation(Required=false)]
            public string AccessDeniedDetail { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<OutboundQueryRecordListResponseBodyDataData> Data { get; set; }
            public class OutboundQueryRecordListResponseBodyDataData : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>客户表示近期有采购意向……</para>
                /// </summary>
                [NameInMap("AsrText")]
                [Validation(Required=false)]
                public string AsrText { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>[&quot;伙伴：您好，请问是示例科技有限公司吗？&quot;,&quot;客户：是的，请讲。&quot;]</para>
                /// </summary>
                [NameInMap("AsrTextShow")]
                [Validation(Required=false)]
                public string AsrTextShow { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>340</para>
                /// </summary>
                [NameInMap("CallDuration")]
                [Validation(Required=false)]
                public long? CallDuration { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>2026-11-18 10:26:10</para>
                /// </summary>
                [NameInMap("CallEndTime")]
                [Validation(Required=false)]
                public string CallEndTime { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>2026-11-18 10:20:30</para>
                /// </summary>
                [NameInMap("CallStartTime")]
                [Validation(Required=false)]
                public string CallStartTime { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("CallStatus")]
                [Validation(Required=false)]
                public int? CallStatus { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>通话完成</para>
                /// </summary>
                [NameInMap("CallStatusName")]
                [Validation(Required=false)]
                public string CallStatusName { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>李四</para>
                /// </summary>
                [NameInMap("CallerName")]
                [Validation(Required=false)]
                public string CallerName { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>张*</para>
                /// </summary>
                [NameInMap("ContactName")]
                [Validation(Required=false)]
                public string ContactName { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>****8000</para>
                /// </summary>
                [NameInMap("ContactPhone")]
                [Validation(Required=false)]
                public string ContactPhone { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>cti-20261118-0001</para>
                /// </summary>
                [NameInMap("CtiId")]
                [Validation(Required=false)]
                public string CtiId { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>****有限公司</para>
                /// </summary>
                [NameInMap("CustomerAccountName")]
                [Validation(Required=false)]
                public string CustomerAccountName { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>示例科技有限公司</para>
                /// </summary>
                [NameInMap("CustomerName")]
                [Validation(Required=false)]
                public string CustomerName { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>****7890</para>
                /// </summary>
                [NameInMap("CustomerUid")]
                [Validation(Required=false)]
                public string CustomerUid { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>2026-11-18 10:20:30</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                [NameInMap("HasAsrText")]
                [Validation(Required=false)]
                public bool? HasAsrText { get; set; }

                [NameInMap("HasRecording")]
                [Validation(Required=false)]
                public bool? HasRecording { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>云服务器采购意向，数据库升级需求</para>
                /// </summary>
                [NameInMap("LeadName")]
                [Validation(Required=false)]
                public string LeadName { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para><a href="https://oss.example.com/record/cti-20261118-0001.wav?sign=xxx">https://oss.example.com/record/cti-20261118-0001.wav?sign=xxx</a></para>
                /// </summary>
                [NameInMap("RecordingUrl")]
                [Validation(Required=false)]
                public string RecordingUrl { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>客户有云服务器采购意向，约定下周进一步沟通。</para>
                /// </summary>
                [NameInMap("Summary")]
                [Validation(Required=false)]
                public string Summary { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("HttpStatusCode")]
            [Validation(Required=false)]
            public int? HttpStatusCode { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Msg")]
            [Validation(Required=false)]
            public string Msg { get; set; }

            [NameInMap("PageInfo")]
            [Validation(Required=false)]
            public OutboundQueryRecordListResponseBodyDataPageInfo PageInfo { get; set; }
            public class OutboundQueryRecordListResponseBodyDataPageInfo : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Page")]
                [Validation(Required=false)]
                public int? Page { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>50</para>
                /// </summary>
                [NameInMap("PageSize")]
                [Validation(Required=false)]
                public int? PageSize { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Total")]
                [Validation(Required=false)]
                public int? Total { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNo")]
            [Validation(Required=false)]
            public int? PageNo { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>A1B2C3D4-0006</para>
            /// </summary>
            [NameInMap("RequestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public int? Total { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("Msg")]
        [Validation(Required=false)]
        public string Msg { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>A1B2C3D4-0006</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

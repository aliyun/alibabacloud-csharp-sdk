// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class VisitDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial. This parameter is returned by the POP API when the RAM user does not have the required permissions.</para>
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
        public VisitDetailResponseBodyData Data { get; set; }
        public class VisitDetailResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The check-in time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-01 10:00:01</para>
            /// </summary>
            [NameInMap("CheckInTime")]
            [Validation(Required=false)]
            public string CheckInTime { get; set; }

            /// <summary>
            /// <para>The RAM UID of the visitor.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1210309446492139</para>
            /// </summary>
            [NameInMap("CreatorId")]
            [Validation(Required=false)]
            public long? CreatorId { get; set; }

            /// <summary>
            /// <para>The name of the visitor.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhang San</para>
            /// </summary>
            [NameInMap("CreatorName")]
            [Validation(Required=false)]
            public string CreatorName { get; set; }

            /// <summary>
            /// <para>The account of the customer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_123</para>
            /// </summary>
            [NameInMap("CustomerAccount")]
            [Validation(Required=false)]
            public string CustomerAccount { get; set; }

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
            /// <para>The UID of the customer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1271202085096245</para>
            /// </summary>
            [NameInMap("CustomerUid")]
            [Validation(Required=false)]
            public long? CustomerUid { get; set; }

            /// <summary>
            /// <para>The list of visit notes. This list is retrieved from the Devata visit basic service and is empty if the query fails.</para>
            /// </summary>
            [NameInMap("NoteList")]
            [Validation(Required=false)]
            public List<VisitDetailResponseBodyDataNoteList> NoteList { get; set; }
            public class VisitDetailResponseBodyDataNoteList : TeaModel {
                /// <summary>
                /// <para>The business progress.</para>
                /// 
                /// <b>Example:</b>
                /// <para>None</para>
                /// </summary>
                [NameInMap("BizProgress")]
                [Validation(Required=false)]
                public string BizProgress { get; set; }

                /// <summary>
                /// <para>The contact.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Zhang San</para>
                /// </summary>
                [NameInMap("Contacts")]
                [Validation(Required=false)]
                public string Contacts { get; set; }

                /// <summary>
                /// <para>The ID of the note.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4211963</para>
                /// </summary>
                [NameInMap("NoteId")]
                [Validation(Required=false)]
                public string NoteId { get; set; }

                /// <summary>
                /// <para>The time when the note was created.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-01 11:00:01</para>
                /// </summary>
                [NameInMap("NoteTime")]
                [Validation(Required=false)]
                public string NoteTime { get; set; }

                /// <summary>
                /// <para>The phone number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>18518886666</para>
                /// </summary>
                [NameInMap("PhoneNumber")]
                [Validation(Required=false)]
                public string PhoneNumber { get; set; }

                /// <summary>
                /// <para>The plan for the next step.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Conduct a POC test</para>
                /// </summary>
                [NameInMap("PushPlan")]
                [Validation(Required=false)]
                public string PushPlan { get; set; }

            }

            /// <summary>
            /// <para>The UID of the primary account of the partner to which the customer belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1112332432</para>
            /// </summary>
            [NameInMap("PartnerUid")]
            [Validation(Required=false)]
            public long? PartnerUid { get; set; }

            /// <summary>
            /// <para>The status of the visit note. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>2: Pending recording.</description></item>
            /// <item><description>3: Recorded.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The address of the visit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>XXXX, Chaoyang District, Beijing</para>
            /// </summary>
            [NameInMap("VisitAddress")]
            [Validation(Required=false)]
            public string VisitAddress { get; set; }

            /// <summary>
            /// <para>The date of the visit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-01</para>
            /// </summary>
            [NameInMap("VisitDate")]
            [Validation(Required=false)]
            public string VisitDate { get; set; }

            /// <summary>
            /// <para>The visit ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234</para>
            /// </summary>
            [NameInMap("VisitId")]
            [Validation(Required=false)]
            public long? VisitId { get; set; }

            /// <summary>
            /// <para>The title of the visit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Routine visit</para>
            /// </summary>
            [NameInMap("VisitTitle")]
            [Validation(Required=false)]
            public string VisitTitle { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code returned by the POP API.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The prompt message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The prompt message. This parameter is the same as Message.</para>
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
        /// <para>56379CD4-4405-56CD-B6F7-3ED9C60E8E1D</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

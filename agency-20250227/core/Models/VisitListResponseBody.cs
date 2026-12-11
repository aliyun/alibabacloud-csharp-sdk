// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class VisitListResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial. This parameter is returned when the RAM user does not have the required permissions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The status code of the response. A value of 200 indicates success.</para>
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
        /// <para>[]</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<VisitListResponseBodyData> Data { get; set; }
        public class VisitListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The check-in time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-01-01 10:00:00</para>
            /// </summary>
            [NameInMap("CheckInTime")]
            [Validation(Required=false)]
            public string CheckInTime { get; set; }

            /// <summary>
            /// <para>The RAM UID of the visitor.</para>
            /// 
            /// <b>Example:</b>
            /// <para>234332212221</para>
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
            /// <para>The customer account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_123</para>
            /// </summary>
            [NameInMap("CustomerAccount")]
            [Validation(Required=false)]
            public string CustomerAccount { get; set; }

            /// <summary>
            /// <para>The customer name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>XXXX Co., Ltd</para>
            /// </summary>
            [NameInMap("CustomerName")]
            [Validation(Required=false)]
            public string CustomerName { get; set; }

            /// <summary>
            /// <para>The customer UID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1271202085096245</para>
            /// </summary>
            [NameInMap("CustomerUid")]
            [Validation(Required=false)]
            public long? CustomerUid { get; set; }

            /// <summary>
            /// <para>The ID of the note associated with this visit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345</para>
            /// </summary>
            [NameInMap("EvolveId")]
            [Validation(Required=false)]
            public long? EvolveId { get; set; }

            /// <summary>
            /// <para>The time when the note is recorded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-01-01 10:00:00</para>
            /// </summary>
            [NameInMap("EvolveTime")]
            [Validation(Required=false)]
            public string EvolveTime { get; set; }

            /// <summary>
            /// <para>The partner UID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1112332432</para>
            /// </summary>
            [NameInMap("PartnerUid")]
            [Validation(Required=false)]
            public long? PartnerUid { get; set; }

            /// <summary>
            /// <para>The status of the visit note.</para>
            /// <list type="bullet">
            /// <item><description>2: No note recorded.</description></item>
            /// <item><description>3: Note recorded.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The visit address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>XXX, Chaoyang District, Beijing</para>
            /// </summary>
            [NameInMap("VisitAddress")]
            [Validation(Required=false)]
            public string VisitAddress { get; set; }

            /// <summary>
            /// <para>The visit date.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-01-01</para>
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
            /// <para>The visit title.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Routine visit</para>
            /// </summary>
            [NameInMap("VisitTitle")]
            [Validation(Required=false)]
            public string VisitTitle { get; set; }

            /// <summary>
            /// <para>The visit scenario.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("VisitType")]
            [Validation(Required=false)]
            public int? VisitType { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code returned by the API.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The result message.</para>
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
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("Msg")]
        [Validation(Required=false)]
        public string Msg { get; set; }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public int? PageNo { get; set; }

        /// <summary>
        /// <para>The page size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>RequestId</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A017C1-5A89-56EB-B652-E7FA2EF6164A</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}

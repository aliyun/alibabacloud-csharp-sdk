// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListFeedbackResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of feedback tickets.</para>
        /// </summary>
        [NameInMap("Feedbacks")]
        [Validation(Required=false)]
        public List<ListFeedbackResponseBodyFeedbacks> Feedbacks { get; set; }
        public class ListFeedbackResponseBodyFeedbacks : TeaModel {
            /// <summary>
            /// <para>The time when the feedback ticket was created. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1773215949000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The ID of the feedback ticket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>818a1fa5-42d8-48d8-8a24-8d67ed9e****</para>
            /// </summary>
            [NameInMap("FeedbackId")]
            [Validation(Required=false)]
            public string FeedbackId { get; set; }

            /// <summary>
            /// <para>Specifies whether the ticket is read. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Unread.</description></item>
            /// <item><description><b>2</b>: Read.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ReadStatus")]
            [Validation(Required=false)]
            public int? ReadStatus { get; set; }

            /// <summary>
            /// <para>The reply message for the feedback ticket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Thank you for your suggestion! The requested field has been published.</para>
            /// </summary>
            [NameInMap("ResultUserMessage")]
            [Validation(Required=false)]
            public string ResultUserMessage { get; set; }

            /// <summary>
            /// <para>The status of the feedback ticket. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Processing.</description></item>
            /// <item><description><b>2</b>: Accepted.</description></item>
            /// <item><description><b>3</b>: Rejected.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The feedback content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The &quot;field&quot; field needs to be made accessible.</para>
            /// </summary>
            [NameInMap("UserContent")]
            [Validation(Required=false)]
            public string UserContent { get; set; }

        }

        /// <summary>
        /// <para>The pagination information of the query results.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListFeedbackResponseBodyPageInfo PageInfo { get; set; }
        public class ListFeedbackResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The page number of the current page displayed in a paged query when using paging.</para>
            /// <remarks>
            /// <para>This parameter is not returned if <b>UseNextToken</b> is set to <b>true</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The number of entries returned per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("MaxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>The NextToken value returned when the NextToken method is used.</para>
            /// <remarks>
            /// <para>This parameter is returned only when the NextToken method is used. If this parameter is empty, no more data is available.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>AAAAAWWsWaKf+JGhJQiSgFAWTx8=</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

            /// <summary>
            /// <para>The total number of entries returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>27</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A0A81C3B-96DB-51D3-A8EE-31AF3209DD58</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

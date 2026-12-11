// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eflo_controller20221215.Models
{
    public class ListFaultReportsResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The NextToken pagination parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DA4F08D</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The report details.</para>
        /// </summary>
        [NameInMap("Reports")]
        [Validation(Required=false)]
        public List<ListFaultReportsResponseBodyReports> Reports { get; set; }
        public class ListFaultReportsResponseBodyReports : TeaModel {
            /// <summary>
            /// <para>The time when the fault report was created. The format is YYYY-MM-DD HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-11-07 17:41:33</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the fault report.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GPU 0 reporting XID 79 (fallen off bus)</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The fault type in the diagnosis result. The value is in Chinese for the China site and in English for the international site.</para>
            /// 
            /// <b>Example:</b>
            /// <para>主板故障</para>
            /// </summary>
            [NameInMap("DiagnosisResult")]
            [Validation(Required=false)]
            public string DiagnosisResult { get; set; }

            /// <summary>
            /// <para>The type of diagnosis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>QUICK</para>
            /// </summary>
            [NameInMap("DiagnosisType")]
            [Validation(Required=false)]
            public string DiagnosisType { get; set; }

            /// <summary>
            /// <para>The time when the processing of the fault report was completed. The format is YYYY-MM-DD HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-11-07 17:41:33</para>
            /// </summary>
            [NameInMap("FinishTime")]
            [Validation(Required=false)]
            public string FinishTime { get; set; }

            /// <summary>
            /// <para>The ID of the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>e01-3A244BE3</para>
            /// </summary>
            [NameInMap("NodeId")]
            [Validation(Required=false)]
            public string NodeId { get; set; }

            /// <summary>
            /// <para>The ID of the fault report.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100184932123</para>
            /// </summary>
            [NameInMap("ReportId")]
            [Validation(Required=false)]
            public string ReportId { get; set; }

            /// <summary>
            /// <para>The status of the fault report.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Processing</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DA4F08D4-DA54-5407-84B9-108C71D75B17</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListConsumeDetailSummaryRequest : TeaModel {
        [NameInMap("CommonFilters")]
        [Validation(Required=false)]
        public List<ListConsumeDetailSummaryRequestCommonFilters> CommonFilters { get; set; }
        public class ListConsumeDetailSummaryRequestCommonFilters : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>ProductCode</para>
            /// </summary>
            [NameInMap("FilterField")]
            [Validation(Required=false)]
            public string FilterField { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>IN</para>
            /// </summary>
            [NameInMap("Operation")]
            [Validation(Required=false)]
            public string Operation { get; set; }

            [NameInMap("Values")]
            [Validation(Required=false)]
            public List<string> Values { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>BILLING_ITEM</para>
        /// </summary>
        [NameInMap("DimensionType")]
        [Validation(Required=false)]
        public string DimensionType { get; set; }

        [NameInMap("EcIdAccountIds")]
        [Validation(Required=false)]
        public List<ListConsumeDetailSummaryRequestEcIdAccountIds> EcIdAccountIds { get; set; }
        public class ListConsumeDetailSummaryRequestEcIdAccountIds : TeaModel {
            [NameInMap("AccountIds")]
            [Validation(Required=false)]
            public List<long?> AccountIds { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>100001</para>
            /// </summary>
            [NameInMap("EcId")]
            [Validation(Required=false)]
            public string EcId { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>26842</para>
        /// </summary>
        [NameInMap("Nbid")]
        [Validation(Required=false)]
        public string Nbid { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>eyJwYWdlIjoyfQ==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public ListConsumeDetailSummaryRequestPeriod Period { get; set; }
        public class ListConsumeDetailSummaryRequestPeriod : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>2025-08-06</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>DAILY</para>
            /// </summary>
            [NameInMap("Granularity")]
            [Validation(Required=false)]
            public string Granularity { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>2025-08-06</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

        }

    }

}

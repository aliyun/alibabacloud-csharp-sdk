// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class DescribeNisInspectionReportCheckItemsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of check items in the inspection report.</para>
        /// </summary>
        [NameInMap("CheckItemList")]
        [Validation(Required=false)]
        public List<DescribeNisInspectionReportCheckItemsResponseBodyCheckItemList> CheckItemList { get; set; }
        public class DescribeNisInspectionReportCheckItemsResponseBodyCheckItemList : TeaModel {
            /// <summary>
            /// <para>The category of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>stability</para>
            /// </summary>
            [NameInMap("CategoryCode")]
            [Validation(Required=false)]
            public string CategoryCode { get; set; }

            /// <summary>
            /// <para>The code of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>item_nat_water_level_check</para>
            /// </summary>
            [NameInMap("CheckItemCode")]
            [Validation(Required=false)]
            public string CheckItemCode { get; set; }

            /// <summary>
            /// <para>The name of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>NAT gateway high-availability deployment check</para>
            /// </summary>
            [NameInMap("CheckItemName")]
            [Validation(Required=false)]
            public string CheckItemName { get; set; }

            /// <summary>
            /// <para>The list of check results grouped by risk level.</para>
            /// </summary>
            [NameInMap("CheckResultList")]
            [Validation(Required=false)]
            public List<DescribeNisInspectionReportCheckItemsResponseBodyCheckItemListCheckResultList> CheckResultList { get; set; }
            public class DescribeNisInspectionReportCheckItemsResponseBodyCheckItemListCheckResultList : TeaModel {
                /// <summary>
                /// <para>The number of risks at the corresponding level in the inspection report.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Count")]
                [Validation(Required=false)]
                public int? Count { get; set; }

                /// <summary>
                /// <para>The risk level. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>HighRisk</b>: High risk.</description></item>
                /// <item><description><b>MediumRisk</b>: Medium risk.</description></item>
                /// <item><description><b>LowRisk</b>: Low risk.</description></item>
                /// <item><description><b>NoRisk</b>: No risk.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>LowRisk</para>
                /// </summary>
                [NameInMap("RiskLevel")]
                [Validation(Required=false)]
                public string RiskLevel { get; set; }

            }

            /// <summary>
            /// <para>The description of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>None</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The description code of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>item_ep_high_availability_check_description</para>
            /// </summary>
            [NameInMap("DescriptionCode")]
            [Validation(Required=false)]
            public string DescriptionCode { get; set; }

            /// <summary>
            /// <para>The list of recommendations for abnormal items.</para>
            /// </summary>
            [NameInMap("RecommendationList")]
            [Validation(Required=false)]
            public List<DescribeNisInspectionReportCheckItemsResponseBodyCheckItemListRecommendationList> RecommendationList { get; set; }
            public class DescribeNisInspectionReportCheckItemsResponseBodyCheckItemListRecommendationList : TeaModel {
                /// <summary>
                /// <para>The description of the abnormal item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Multiple cross-zone resources share a single NAT gateway</para>
                /// </summary>
                [NameInMap("Abnormality")]
                [Validation(Required=false)]
                public string Abnormality { get; set; }

                /// <summary>
                /// <para>The metadata of the resources corresponding to the abnormal item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;Columns&quot;:[{&quot;ColumnType&quot;:&quot;id&quot;,&quot;ColumnTitle&quot;:&quot;Resource ID&quot;,&quot;ColumnValue&quot;:&quot;ResourceId&quot;},{&quot;ColumnType&quot;:&quot;az&quot;,&quot;ColumnTitle&quot;:&quot;NAT deployment zone&quot;,&quot;ColumnValue&quot;:&quot;NatAZ&quot;},{&quot;ColumnType&quot;:&quot;array.az&quot;,&quot;ColumnTitle&quot;:&quot;Resource deployment zone&quot;,&quot;ColumnValue&quot;:&quot;ForwardsAZs&quot;},{&quot;ColumnType&quot;:&quot;region&quot;,&quot;ColumnTitle&quot;:&quot;Region&quot;,&quot;ColumnValue&quot;:&quot;RegionNo&quot;}]}</para>
                /// </summary>
                [NameInMap("Metadata")]
                [Validation(Required=false)]
                public string Metadata { get; set; }

                /// <summary>
                /// <para>The cause of the abnormality.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Multiple cross-zone resources share a single NAT gateway</para>
                /// </summary>
                [NameInMap("Reason")]
                [Validation(Required=false)]
                public string Reason { get; set; }

                /// <summary>
                /// <para>The code of the cause.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vbr_bgp_status_fail_reason</para>
                /// </summary>
                [NameInMap("ReasonCode")]
                [Validation(Required=false)]
                public string ReasonCode { get; set; }

                /// <summary>
                /// <para>The code of the recommendation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>nat_snat_cross_az_warn</para>
                /// </summary>
                [NameInMap("RecommendationCode")]
                [Validation(Required=false)]
                public string RecommendationCode { get; set; }

                /// <summary>
                /// <para>The risk level. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>HighRisk</b>: High risk.</description></item>
                /// <item><description><b>MediumRisk</b>: Medium risk.</description></item>
                /// <item><description><b>LowRisk</b>: Low risk.</description></item>
                /// <item><description><b>NoRisk</b>: No risk.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>LowRisk</para>
                /// </summary>
                [NameInMap("RiskLevel")]
                [Validation(Required=false)]
                public string RiskLevel { get; set; }

                /// <summary>
                /// <para>The optimization suggestions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Deploy a NAT gateway in each zone where your resources reside and configure your SNAT and DNAT rules to ensure that resources use the NAT gateway in the same zone. This ensures that resources in other zones can maintain network communication even if a zone fails</para>
                /// </summary>
                [NameInMap("Suggestion")]
                [Validation(Required=false)]
                public string Suggestion { get; set; }

                /// <summary>
                /// <para>The code of the suggestion.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vbr_bgp_status_fail_suggestion</para>
                /// </summary>
                [NameInMap("SuggestionCode")]
                [Validation(Required=false)]
                public string SuggestionCode { get; set; }

            }

            /// <summary>
            /// <para>The resource type associated with the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>NAT</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

        }

        /// <summary>
        /// <para>The ID of the inspection report.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nir-ffd1af****196d0</para>
        /// </summary>
        [NameInMap("InspectionReportId")]
        [Validation(Required=false)]
        public string InspectionReportId { get; set; }

        /// <summary>
        /// <para>The page size. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next query. If NextToken is empty, no subsequent queries are available. If NextToken is returned, the value is the token used to start the next query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hKrS+MVXkuOgztXnvdml194Cz/lMNdmr+DEh0th6dVlNEo/F148UPCh2itDku7Qj</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D5E98683-355B-5867-8D3D-A24755F6895B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of returned entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}

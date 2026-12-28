// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DescribeProductMetaResponseBody : TeaModel {
        /// <summary>
        /// <para>The actual maximum number of products per page used in this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. If more results are available, you can pass this value as is to the nextToken parameter in the next request. Asterisks in the example indicate masked characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0a1b************************************************************************c2d3</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The list of Alibaba Cloud service metadata on the current page. Each entry aggregates metrics, system events, and inspection metadata by product code.</para>
        /// </summary>
        [NameInMap("productCodes")]
        [Validation(Required=false)]
        public List<DescribeProductMetaResponseBodyProductCodes> ProductCodes { get; set; }
        public class DescribeProductMetaResponseBodyProductCodes : TeaModel {
            /// <summary>
            /// <para>The system event metadata of the Alibaba Cloud service.</para>
            /// </summary>
            [NameInMap("eventMeta")]
            [Validation(Required=false)]
            public DescribeProductMetaResponseBodyProductCodesEventMeta EventMeta { get; set; }
            public class DescribeProductMetaResponseBodyProductCodesEventMeta : TeaModel {
                /// <summary>
                /// <para>The list of system event products under the Alibaba Cloud service.</para>
                /// </summary>
                [NameInMap("products")]
                [Validation(Required=false)]
                public List<DescribeProductMetaResponseBodyProductCodesEventMetaProducts> Products { get; set; }
                public class DescribeProductMetaResponseBodyProductCodesEventMetaProducts : TeaModel {
                    /// <summary>
                    /// <para>The description of the system event product. The language is specified by aliyunLang.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Elastic Compute Service (ECS)</para>
                    /// </summary>
                    [NameInMap("description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The product identifier on the system event side.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ECS</para>
                    /// </summary>
                    [NameInMap("product")]
                    [Validation(Required=false)]
                    public string Product { get; set; }

                }

            }

            /// <summary>
            /// <para>The inspection metadata of the Alibaba Cloud service.</para>
            /// </summary>
            [NameInMap("inspectionMeta")]
            [Validation(Required=false)]
            public DescribeProductMetaResponseBodyProductCodesInspectionMeta InspectionMeta { get; set; }
            public class DescribeProductMetaResponseBodyProductCodesInspectionMeta : TeaModel {
                /// <summary>
                /// <para>The list of inspection namespace entries under the Alibaba Cloud service.</para>
                /// </summary>
                [NameInMap("namespaces")]
                [Validation(Required=false)]
                public List<DescribeProductMetaResponseBodyProductCodesInspectionMetaNamespaces> Namespaces { get; set; }
                public class DescribeProductMetaResponseBodyProductCodesInspectionMetaNamespaces : TeaModel {
                    /// <summary>
                    /// <para>The inspection category code corresponding to the inspection namespace entry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ecs</para>
                    /// </summary>
                    [NameInMap("category")]
                    [Validation(Required=false)]
                    public string Category { get; set; }

                    /// <summary>
                    /// <para>The display name of the inspection namespace entry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Elastic Compute Service (ECS)</para>
                    /// </summary>
                    [NameInMap("displayName")]
                    [Validation(Required=false)]
                    public string DisplayName { get; set; }

                    /// <summary>
                    /// <para>The list of entity type identifiers associated with the inspection entry.</para>
                    /// </summary>
                    [NameInMap("entityTypes")]
                    [Validation(Required=false)]
                    public List<string> EntityTypes { get; set; }

                    /// <summary>
                    /// <para>The namespace identifier of the inspection entry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>acs_ecs_dashboard</para>
                    /// </summary>
                    [NameInMap("namespace")]
                    [Validation(Required=false)]
                    public string Namespace { get; set; }

                    /// <summary>
                    /// <para>The code of the Alibaba Cloud service to which the inspection namespace belongs. For example, for Elastic Compute Service (ECS), ecs is an indicative value when this field is present. The current implementation may omit this field. Read the product code from the outer productCodes[].productCode instead.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ecs</para>
                    /// </summary>
                    [NameInMap("productCode")]
                    [Validation(Required=false)]
                    public string ProductCode { get; set; }

                }

            }

            /// <summary>
            /// <para>The metric metadata of the Alibaba Cloud service, organized by metric namespace.</para>
            /// </summary>
            [NameInMap("metricMeta")]
            [Validation(Required=false)]
            public DescribeProductMetaResponseBodyProductCodesMetricMeta MetricMeta { get; set; }
            public class DescribeProductMetaResponseBodyProductCodesMetricMeta : TeaModel {
                /// <summary>
                /// <para>The list of metric namespaces for the Alibaba Cloud service.</para>
                /// </summary>
                [NameInMap("namespaces")]
                [Validation(Required=false)]
                public List<DescribeProductMetaResponseBodyProductCodesMetricMetaNamespaces> Namespaces { get; set; }
                public class DescribeProductMetaResponseBodyProductCodesMetricMetaNamespaces : TeaModel {
                    /// <summary>
                    /// <para>The list of product specification categories under the metric namespace.</para>
                    /// </summary>
                    [NameInMap("categories")]
                    [Validation(Required=false)]
                    public List<DescribeProductMetaResponseBodyProductCodesMetricMetaNamespacesCategories> Categories { get; set; }
                    public class DescribeProductMetaResponseBodyProductCodesMetricMetaNamespacesCategories : TeaModel {
                        /// <summary>
                        /// <para>The product specification category code under the metric namespace.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ecs</para>
                        /// </summary>
                        [NameInMap("category")]
                        [Validation(Required=false)]
                        public string Category { get; set; }

                        /// <summary>
                        /// <para>The description of the product specification category. The language is specified by aliyunLang.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Elastic Compute Service (ECS)</para>
                        /// </summary>
                        [NameInMap("description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        /// <summary>
                        /// <para>The list of entity type identifiers associated with the metric category.</para>
                        /// </summary>
                        [NameInMap("entityTypes")]
                        [Validation(Required=false)]
                        public List<string> EntityTypes { get; set; }

                    }

                    /// <summary>
                    /// <para>The description of the metric namespace. The language is specified by aliyunLang.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Elastic Compute Service (ECS)</para>
                    /// </summary>
                    [NameInMap("description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The identifier of the metric namespace for the Alibaba Cloud service.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>acs_ecs_dashboard</para>
                    /// </summary>
                    [NameInMap("namespace")]
                    [Validation(Required=false)]
                    public string Namespace { get; set; }

                }

            }

            /// <summary>
            /// <para>The product code of the Alibaba Cloud service for which metrics, system events, and inspection metadata are aggregated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs</para>
            /// </summary>
            [NameInMap("productCode")]
            [Validation(Required=false)]
            public string ProductCode { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>3A6C9D71-4E20-5A83-8C42-0B792D6EF314</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of Alibaba Cloud services that meet the filter conditions, counted by product.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}

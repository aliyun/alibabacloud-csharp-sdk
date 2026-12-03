// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeContainerFieldStatisticsResponseBody : TeaModel {
        /// <summary>
        /// <para>The container statistics information.</para>
        /// </summary>
        [NameInMap("ContainerGroupedFields")]
        [Validation(Required=false)]
        public DescribeContainerFieldStatisticsResponseBodyContainerGroupedFields ContainerGroupedFields { get; set; }
        public class DescribeContainerFieldStatisticsResponseBodyContainerGroupedFields : TeaModel {
            /// <summary>
            /// <para>The number of applications.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("AppCount")]
            [Validation(Required=false)]
            public int? AppCount { get; set; }

            /// <summary>
            /// <para>The number of clusters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ClusterCount")]
            [Validation(Required=false)]
            public int? ClusterCount { get; set; }

            /// <summary>
            /// <para>The number of containers.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ContainerCount")]
            [Validation(Required=false)]
            public int? ContainerCount { get; set; }

            /// <summary>
            /// <para>The number of images.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("ImageCount")]
            [Validation(Required=false)]
            public int? ImageCount { get; set; }

            /// <summary>
            /// <para>The new installation policy version allowed by the server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cloud-k8s-install-v2</para>
            /// </summary>
            [NameInMap("InstallPolicyVersion")]
            [Validation(Required=false)]
            public string InstallPolicyVersion { get; set; }

            /// <summary>
            /// <para>The number of instances.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("InstanceCount")]
            [Validation(Required=false)]
            public int? InstanceCount { get; set; }

            /// <summary>
            /// <para>The number of namespaces.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("NamespaceCount")]
            [Validation(Required=false)]
            public int? NamespaceCount { get; set; }

            /// <summary>
            /// <para>The number of pods.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PodCount")]
            [Validation(Required=false)]
            public int? PodCount { get; set; }

            /// <summary>
            /// <para>The number of at-risk applications.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RiskAppCount")]
            [Validation(Required=false)]
            public int? RiskAppCount { get; set; }

            /// <summary>
            /// <para>The number of at-risk clusters calculated based on the existing statistical criteria. Only clusters with a riskLevel of 0 are excluded, and clusters with an empty riskLevel are included. This count does not indicate that clusters with unknown risks have completed risk assessment.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RiskClusterCount")]
            [Validation(Required=false)]
            public int? RiskClusterCount { get; set; }

            /// <summary>
            /// <para>The number of at-risk containers.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RiskContainerCount")]
            [Validation(Required=false)]
            public int? RiskContainerCount { get; set; }

            /// <summary>
            /// <para>The number of at-risk images.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RiskImageCount")]
            [Validation(Required=false)]
            public int? RiskImageCount { get; set; }

            /// <summary>
            /// <para>The number of at-risk instances.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("RiskInstanceCount")]
            [Validation(Required=false)]
            public int? RiskInstanceCount { get; set; }

            /// <summary>
            /// <para>The number of at-risk pods.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("RiskPodCount")]
            [Validation(Required=false)]
            public int? RiskPodCount { get; set; }

            /// <summary>
            /// <para>Specifies whether the backend structure and unified directory capabilities are ready. If the value is false, the frontend uses the original entry point.</para>
            /// </summary>
            [NameInMap("UnifiedListSupported")]
            [Validation(Required=false)]
            public bool? UnifiedListSupported { get; set; }

            /// <summary>
            /// <para>The vendor cluster statistics aggregated by the same filter domain, which are not extrapolated from the current page.</para>
            /// </summary>
            [NameInMap("VendorSummaries")]
            [Validation(Required=false)]
            public List<DescribeContainerFieldStatisticsResponseBodyContainerGroupedFieldsVendorSummaries> VendorSummaries { get; set; }
            public class DescribeContainerFieldStatisticsResponseBodyContainerGroupedFieldsVendorSummaries : TeaModel {
                /// <summary>
                /// <para>The total number of eligible clusters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("ClusterCount")]
                [Validation(Required=false)]
                public int? ClusterCount { get; set; }

                /// <summary>
                /// <para>The number of clusters where no client is explicitly detected. Clusters with unknown status are not included.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PendingInstallCount")]
                [Validation(Required=false)]
                public int? PendingInstallCount { get; set; }

                /// <summary>
                /// <para>The cloud vendor ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7</para>
                /// </summary>
                [NameInMap("Vendor")]
                [Validation(Required=false)]
                public int? Vendor { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F8B6F758-BCD4-597A-8A2C-DA5A552C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

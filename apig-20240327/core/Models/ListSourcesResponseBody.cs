// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ListSourcesResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListSourcesResponseBodyData Data { get; set; }
        public class ListSourcesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of sources.</para>
            /// </summary>
            [NameInMap("items")]
            [Validation(Required=false)]
            public List<ListSourcesResponseBodyDataItems> Items { get; set; }
            public class ListSourcesResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>The reason for the association status</para>
                /// 
                /// <b>Example:</b>
                /// <para>Association completed</para>
                /// </summary>
                [NameInMap("associationReason")]
                [Validation(Required=false)]
                public string AssociationReason { get; set; }

                /// <summary>
                /// <para>The association status of the source</para>
                /// 
                /// <b>Example:</b>
                /// <para>ASSOCIATED</para>
                /// </summary>
                [NameInMap("associationStatus")]
                [Validation(Required=false)]
                public string AssociationStatus { get; set; }

                /// <summary>
                /// <para>The creation timestamp. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1719386834548</para>
                /// </summary>
                [NameInMap("createTimestamp")]
                [Validation(Required=false)]
                public long? CreateTimestamp { get; set; }

                /// <summary>
                /// <para>Specifies whether a force delete preview is supported for the ACK source.</para>
                /// </summary>
                [NameInMap("forceDeleteSupported")]
                [Validation(Required=false)]
                public bool? ForceDeleteSupported { get; set; }

                /// <summary>
                /// <para>The Container Service source information.</para>
                /// </summary>
                [NameInMap("k8sSourceInfo")]
                [Validation(Required=false)]
                public ListSourcesResponseBodyDataItemsK8sSourceInfo K8sSourceInfo { get; set; }
                public class ListSourcesResponseBodyDataItemsK8sSourceInfo : TeaModel {
                    /// <summary>
                    /// <para>The ID of the Container Service cluster.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>c09212180612a42adbed6a940d01d***</para>
                    /// </summary>
                    [NameInMap("clusterId")]
                    [Validation(Required=false)]
                    public string ClusterId { get; set; }

                }

                /// <summary>
                /// <para>The MSE Nacos source information.</para>
                /// </summary>
                [NameInMap("nacosSourceInfo")]
                [Validation(Required=false)]
                public ListSourcesResponseBodyDataItemsNacosSourceInfo NacosSourceInfo { get; set; }
                public class ListSourcesResponseBodyDataItemsNacosSourceInfo : TeaModel {
                    /// <summary>
                    /// <para>The access address of the Nacos instance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mse-3353***-nacos-ans.mse.aliyuncs.com:8848</para>
                    /// </summary>
                    [NameInMap("address")]
                    [Validation(Required=false)]
                    public string Address { get; set; }

                    /// <summary>
                    /// <para>The ID of the Nacos registry cluster.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mse-3353***</para>
                    /// </summary>
                    [NameInMap("clusterId")]
                    [Validation(Required=false)]
                    public string ClusterId { get; set; }

                    /// <summary>
                    /// <para>The Nacos instance ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mse_prepaid_public_cn-wuf***</para>
                    /// </summary>
                    [NameInMap("instanceId")]
                    [Validation(Required=false)]
                    public string InstanceId { get; set; }

                }

                /// <summary>
                /// <para>The name of the source. If the source type is Container Service, the name is the name of the Container Service cluster. If the source is MSE Nacos, the name is the name of the Nacos instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>itemcenter-dev-cluster</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The ID of the resource group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rg-xxxx</para>
                /// </summary>
                [NameInMap("resourceGroupId")]
                [Validation(Required=false)]
                public string ResourceGroupId { get; set; }

                /// <summary>
                /// <para>The source ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>src-crdddallhtgtria***</para>
                /// </summary>
                [NameInMap("sourceId")]
                [Validation(Required=false)]
                public string SourceId { get; set; }

                /// <summary>
                /// <para>The update timestamp. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1719386834548</para>
                /// </summary>
                [NameInMap("updateTimestamp")]
                [Validation(Required=false)]
                public long? UpdateTimestamp { get; set; }

            }

            /// <summary>
            /// <para>The page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public int? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("totalSize")]
            [Validation(Required=false)]
            public int? TotalSize { get; set; }

        }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8FA9BB94-915B-5299-A694-49FCC7F5DD00</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

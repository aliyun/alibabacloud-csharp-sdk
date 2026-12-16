// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListDataSourcesResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PagingInfo")]
        [Validation(Required=false)]
        public ListDataSourcesResponseBodyPagingInfo PagingInfo { get; set; }
        public class ListDataSourcesResponseBodyPagingInfo : TeaModel {
            /// <summary>
            /// <para>The data sources. Each element is a data source group that contains the information about the data source in the development environment (if available) and the production environment.</para>
            /// </summary>
            [NameInMap("DataSources")]
            [Validation(Required=false)]
            public List<ListDataSourcesResponseBodyPagingInfoDataSources> DataSources { get; set; }
            public class ListDataSourcesResponseBodyPagingInfoDataSources : TeaModel {
                /// <summary>
                /// <para>The data sources in each environment under the data source group. When you call the API operation to query details, update, or delete a data source, use the <c>Id</c> of the entry in the corresponding environment.</para>
                /// </summary>
                [NameInMap("DataSource")]
                [Validation(Required=false)]
                public List<ListDataSourcesResponseBodyPagingInfoDataSourcesDataSource> DataSource { get; set; }
                public class ListDataSourcesResponseBodyPagingInfoDataSourcesDataSource : TeaModel {
                    /// <summary>
                    /// <para>The detailed connection configuration of the data source, including the endpoint, access identity, and environment context. The environment type (envType) is a member property of this object. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>Dev: development environment.</description></item>
                    /// <item><description>Prod: production environment.</description></item>
                    /// </list>
                    /// <para>Data sources of different types have different property specifications in different configuration patterns (ConnectionPropertiesMode). For more information, see <a href="https://help.aliyun.com/document_detail/2852465.html">ConnectionProperties</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{
                    ///   &quot;envType&quot;: &quot;Dev&quot;,
                    ///   &quot;regionId&quot;: &quot;cn-beijing&quot;,
                    ///   &quot;instanceId&quot;: &quot;hgprecn-cn-x0r3oun4k001&quot;,
                    ///   &quot;database&quot;: &quot;testdb&quot;,
                    ///   &quot;securityProtocol&quot;: &quot;authTypeNone&quot;,
                    ///   &quot;authType&quot;: &quot;Executor&quot;
                    /// }</para>
                    /// </summary>
                    [NameInMap("ConnectionProperties")]
                    [Validation(Required=false)]
                    public object ConnectionProperties { get; set; }

                    /// <summary>
                    /// <para>The category in which the data source is added. Different types have different subtypes, which correspond to different parameter constraints. Examples:</para>
                    /// <list type="bullet">
                    /// <item><description>InstanceMode: instance mode.</description></item>
                    /// <item><description>UrlMode: connection string mode.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>InstanceMode</para>
                    /// </summary>
                    [NameInMap("ConnectionPropertiesMode")]
                    [Validation(Required=false)]
                    public string ConnectionPropertiesMode { get; set; }

                    /// <summary>
                    /// <para>The time when the data source was created. The value is a UNIX timestamp in milliseconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1648711113000</para>
                    /// </summary>
                    [NameInMap("CreateTime")]
                    [Validation(Required=false)]
                    public long? CreateTime { get; set; }

                    /// <summary>
                    /// <para>The ID of the user who created the data source.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1624387842781448</para>
                    /// </summary>
                    [NameInMap("CreateUser")]
                    [Validation(Required=false)]
                    public string CreateUser { get; set; }

                    /// <summary>
                    /// <para>The description of the data source.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>test</para>
                    /// </summary>
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The ID of the data source, which is the unique identifier of the data source.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>16035</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>The time when the data source was last modified. The value is a UNIX timestamp in milliseconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1648711113000</para>
                    /// </summary>
                    [NameInMap("ModifyTime")]
                    [Validation(Required=false)]
                    public long? ModifyTime { get; set; }

                    /// <summary>
                    /// <para>The ID of the user who last modified the data source.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1624387842781448</para>
                    /// </summary>
                    [NameInMap("ModifyUser")]
                    [Validation(Required=false)]
                    public string ModifyUser { get; set; }

                    /// <summary>
                    /// <para>The unique business key of the data source. For example, the format for Hologres is <c>${tenantOwnerId}:${regionId}:${type}:${instanceId}:${database}</c>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1107550004253538:cn-beijing:holo:hgprecn-cn-x0r3oun4k001:testdb</para>
                    /// </summary>
                    [NameInMap("QualifiedName")]
                    [Validation(Required=false)]
                    public string QualifiedName { get; set; }

                }

                /// <summary>
                /// <para>The name of the data source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The type of the data source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hologres</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>131</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The request ID. You can use the ID to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7BE1433F-6D55-5D86-9344-CA6F7DD19B13</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

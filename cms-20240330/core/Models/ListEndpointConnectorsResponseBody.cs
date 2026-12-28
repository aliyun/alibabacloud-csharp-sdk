// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListEndpointConnectorsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of endpoint connectors returned in the current query.</para>
        /// </summary>
        [NameInMap("endpointConnectors")]
        [Validation(Required=false)]
        public List<ListEndpointConnectorsResponseBodyEndpointConnectors> EndpointConnectors { get; set; }
        public class ListEndpointConnectorsResponseBodyEndpointConnectors : TeaModel {
            /// <summary>
            /// <para>The display alias of the endpoint connector.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Demo model</para>
            /// </summary>
            [NameInMap("alias")]
            [Validation(Required=false)]
            public string Alias { get; set; }

            /// <summary>
            /// <para>The ID of the endpoint connector.</para>
            /// 
            /// <b>Example:</b>
            /// <para>connector-demo-001</para>
            /// </summary>
            [NameInMap("connectorId")]
            [Validation(Required=false)]
            public string ConnectorId { get; set; }

            /// <summary>
            /// <para>The time when the endpoint connector was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1782816000</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public int? CreatedAt { get; set; }

            /// <summary>
            /// <para>The configuration description of the endpoint connector.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Model service connector for demonstration</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The service endpoint URL configured for the endpoint connector.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://model.example.com">https://model.example.com</a></para>
            /// </summary>
            [NameInMap("endpoint")]
            [Validation(Required=false)]
            public string Endpoint { get; set; }

            /// <summary>
            /// <para>The configuration name of the endpoint connector. The name is unique within the same workspace and connector type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-model</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The extended configuration specific to the connector type. Each key represents a configuration item, and the value is a string. The actual properties depend on the connector configuration. The example shows the key-value structure of custom properties.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;model&quot;:&quot;demo-model&quot;}</para>
            /// </summary>
            [NameInMap("properties")]
            [Validation(Required=false)]
            public Dictionary<string, string> Properties { get; set; }

            /// <summary>
            /// <para>The connector type. Valid values: <c>model_service</c> (model service) and <c>agent_app</c> (agent application).</para>
            /// 
            /// <b>Example:</b>
            /// <para>model_service</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The time when the endpoint connector was updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1782816600</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public int? UpdatedAt { get; set; }

            /// <summary>
            /// <para>The name of the workspace to which the endpoint connector belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-workspace</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of items returned per page during paging in the current paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token used to retrieve the next page of results. The value is a string. To retrieve the next page, pass the nextToken returned in the current response to the next request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c2FtcGxlLXBhZ2UtMw==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>7D21C4A9-6BE3-4E50-92D8-157AC6B034FE</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of endpoint connectors that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}

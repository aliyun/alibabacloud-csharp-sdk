// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListEndpointConnectorsRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of endpoint connectors to return per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The configuration name used to filter endpoint connectors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-model</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The pagination token used to retrieve the next page of results. The value is a string. To retrieve the next page, pass the nextToken returned in the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>VGhpcy1pcy1hLXNhbXBsZQ==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The connector type used for filtering. Valid values: <c>model_service</c> (model service) and <c>agent_app</c> (agent application).</para>
        /// 
        /// <b>Example:</b>
        /// <para>model_service</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The name of the workspace where the endpoint connectors are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-workspace</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}

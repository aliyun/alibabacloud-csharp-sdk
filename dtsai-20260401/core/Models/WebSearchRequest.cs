// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DtsAI20260401.Models
{
    public class WebSearchRequest : TeaModel {
        /// <summary>
        /// <para>The name of the agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>codex</para>
        /// </summary>
        [NameInMap("AgentName")]
        [Validation(Required=false)]
        public string AgentName { get; set; }

        /// <summary>
        /// <para>The maximum number of results to return. Default value: 10. Valid values: 1 to 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The search query statement.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Spring Boot</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>Reserved for the system. You do not need to specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Reserved")]
        [Validation(Required=false)]
        public Dictionary<string, object> Reserved { get; set; }

        /// <summary>
        /// <para>The search engine to use. A value of baidu specifies Baidu Search. If this parameter is omitted, the current default search policy of the service is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>baidu</para>
        /// </summary>
        [NameInMap("SearchEngine")]
        [Validation(Required=false)]
        public string SearchEngine { get; set; }

        /// <summary>
        /// <para>A comma-separated list of domain names. The list can contain up to 100 domain names and be up to 20,480 characters in length. Subdomains are included by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>spring.io,docs.spring.io</para>
        /// </summary>
        [NameInMap("UrlScopeDomains")]
        [Validation(Required=false)]
        public string UrlScopeDomains { get; set; }

        /// <summary>
        /// <para>The domain name scope mode. Valid values: allowOnly and deny. This parameter must be specified or omitted together with UrlScopeDomains.</para>
        /// 
        /// <b>Example:</b>
        /// <para>allowOnly</para>
        /// </summary>
        [NameInMap("UrlScopeMode")]
        [Validation(Required=false)]
        public string UrlScopeMode { get; set; }

    }

}

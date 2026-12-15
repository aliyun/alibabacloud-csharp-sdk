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
        /// <para>Specifies whether to return the original URLs of the search results on the search page. Default value: false. Currently, only Baidu search is supported. When set to true, the original URLs are returned in OriginalUrl if provided by the search engine.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeOriginalUrl")]
        [Validation(Required=false)]
        public bool? IncludeOriginalUrl { get; set; }

        /// <summary>
        /// <para>Specifies whether to return screenshots of the search engine result pages. Default value: false. When set to true, you must use an engine that is available in the current region and supports screenshots. If the search is successful, the screenshots are returned in SearchPageScreenshots.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeScreenshot")]
        [Validation(Required=false)]
        public bool? IncludeScreenshot { get; set; }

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
        /// <para>The region ID. Supported regions include China North 2 (Beijing, <c>cn-beijing</c>) and Hong Kong (China) (<c>cn-hongkong</c>).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>This parameter is reserved. You do not need to specify it.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Reserved")]
        [Validation(Required=false)]
        public Dictionary<string, object> Reserved { get; set; }

        /// <summary>
        /// <para>Specifies the search engine. Valid values vary by region. If this parameter is omitted, the default search policy of the current region is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>baidu</para>
        /// </summary>
        [NameInMap("SearchEngine")]
        [Validation(Required=false)]
        public string SearchEngine { get; set; }

        /// <summary>
        /// <para>A comma-separated list of domain names. The list can contain up to 100 domain names and up to 20,480 characters in total. Subdomains are included by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>spring.io,docs.spring.io</para>
        /// </summary>
        [NameInMap("UrlScopeDomains")]
        [Validation(Required=false)]
        public string UrlScopeDomains { get; set; }

        /// <summary>
        /// <para>The domain name scope mode. Valid values: allowOnly and deny. This parameter and UrlScopeDomains must be both omitted or both specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>allowOnly</para>
        /// </summary>
        [NameInMap("UrlScopeMode")]
        [Validation(Required=false)]
        public string UrlScopeMode { get; set; }

    }

}
